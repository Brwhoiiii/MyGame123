using UnityEngine;
using System.Collections;

public class BossBehavior : MonoBehaviour
{
    [Header("基础攻击设置")]
    public float attackInterval = 3f;
    public GameObject bulletPrefab;
    public Transform firePoint;
    [Header("激光设置")]
    public LineRenderer laserLine;       //LineRenderer 组件
    public float laserWarningTime = 1.5f; // 预警时长
    public float laserFireTime = 1.0f;    // 持续开火时长
    public float laserDamage = 1f;       // 每秒伤害（配合玩家无敌时间）
    public LayerMask hitLayers;          // 激光会撞击的层级（如 Player, Ground）

    public float rotationSpeed = 2f;      // Boss 转头的速度（越小越容易躲）
    public float lockTimeBeforeFire = 0.5f; // 开火前锁定不动的时间
    [Header("跳跃设置")]
    public float jumpForceUp = 10f;      // 向上跳的力量
    public float jumpForceForward = 5f;  // 向玩家冲的力量
    public float gravityScale = 2f;      // 增加 Boss 的重力感，让它砸得更快

    private Transform player;
    private EnemyStats stats;
    private bool isDead = false;
    private bool isAttacking = false;
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = true; // 确保 Boss 受重力影响
    }

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        stats = GetComponent<EnemyStats>();
        StartCoroutine(AttackRoutine());
        if (BossHealthUI.Instance != null)
        {
            EnemyStats myStats = GetComponent<EnemyStats>();
            BossHealthUI.Instance.ShowBossBar(myStats, "无敌萨摩耶");
        }
    }

    IEnumerator AttackRoutine()
    {
        while (!isDead)
        {
            yield return new WaitForSeconds(attackInterval);

            if (!isAttacking && player != null)
            {
                // 随机选择攻击模式
                int mode = Random.Range(0, 2);
                if (mode == 0) StartCoroutine(RadialShotRoutine());
                else StartCoroutine(LaserAttackRoutine());
            }
        }
    }

    // 弹幕攻击：向四周发射一圈子弹
    IEnumerator RadialShotRoutine()
    {
        isAttacking = true;

        //蓄力阶段（原地缩放一下，给玩家视觉预警）
        Vector3 originalScale = transform.localScale;
        transform.localScale = new Vector3(originalScale.x * 1.2f, originalScale.y * 0.8f, originalScale.z);
        yield return new WaitForSeconds(0.5f);
        transform.localScale = originalScale;

        //计算跳跃方向
        if (player != null)
        {
            float direction = (player.position.x > transform.position.x) ? 1f : -1f;
            // 给一个斜向上的力
            rb.velocity = new Vector3(direction * jumpForceForward, jumpForceUp, 0);
        }

        //空中乱射阶段
        int waves = 3; // 连射 3 波弹幕
        for (int w = 0; w < waves; w++)
        {
            int bulletCount = 8;
            for (int i = 0; i < bulletCount; i++)
            {
                float angle = i * (360f / bulletCount) + (w * 15f); // 每波偏移一点角度
                Instantiate(bulletPrefab, firePoint.position, Quaternion.Euler(0, 0, angle));
            }
            yield return new WaitForSeconds(0.5f); // 每波间隔
        }

        //等待落地
        yield return new WaitUntil(() => Mathf.Abs(rb.velocity.y) < 0.1f);
        yield return new WaitForSeconds(0.5f); // 落地僵直
        isAttacking = false;
    }

    // 激光攻击：通过视觉提示后射出一条直线
    IEnumerator LaserAttackRoutine()
    {
        isAttacking = true;
        laserLine.enabled = true;

        //瞄准预警
        float timer = 0;
        laserLine.startWidth = 0.05f;
        laserLine.endWidth = 0.05f;
        SetLaserColor(Color.red);

        Vector3 currentAimDir = (player.position - firePoint.position).normalized;

        while (timer < laserWarningTime - lockTimeBeforeFire)
        {
            // 计算目标方向
            Vector3 targetDir = (player.position - firePoint.position).normalized;
            // 使用 Slerp 让转向变得丝滑
            currentAimDir = Vector3.Slerp(currentAimDir, targetDir, Time.deltaTime * rotationSpeed);

            UpdateLaserPositions(currentAimDir);
            timer += Time.deltaTime;
            yield return null;
        }

        //锁定警告
        SetLaserColor(Color.yellow); // 变黄提醒
                                     // 此时不再更新 currentAimDir，给玩家逃命时间
        float lockTimer = 0;
        while (lockTimer < lockTimeBeforeFire)
        {
            UpdateLaserPositions(currentAimDir);
            lockTimer += Time.deltaTime;
            yield return null;
        }

        //开火
        SetLaserColor(Color.white); // 闪烁一下
        yield return new WaitForSeconds(0.1f);

        laserLine.startWidth = 0.5f; 
        laserLine.endWidth = 0.5f;
        SetLaserColor(Color.red);

        float fireTimer = 0;
        while (fireTimer < laserFireTime)
        {
            UpdateLaserPositions(currentAimDir);
            HandleLaserDamage(currentAimDir);
            fireTimer += Time.deltaTime;
            yield return null;
        }

        laserLine.enabled = false;
        isAttacking = false;
    }

    void UpdateLaserPositions(Vector3 dir)
    {
        laserLine.SetPosition(0, firePoint.position);

        // 射线检测激光终点（撞到墙或玩家就停止）
        RaycastHit hit;
        if (Physics.Raycast(firePoint.position, dir, out hit, 50f, hitLayers))
        {
            laserLine.SetPosition(1, hit.point);
        }
        else
        {
            laserLine.SetPosition(1, firePoint.position + dir * 50f);
        }
    }

    void HandleLaserDamage(Vector3 dir)
    {
        // 使用 SphereCast 增加判定宽度，确保视觉和物理匹配
        RaycastHit hit;
        if (Physics.SphereCast(firePoint.position, 0.3f, dir, out hit, 50f))
        {
            if (hit.collider.CompareTag("Player"))
            {
                // 调用玩家的受伤逻辑
                PlayerStats pStats = hit.collider.GetComponent<PlayerStats>();
                if (pStats != null) pStats.TakeDamage(laserDamage);
            }
        }
    }

    void SetLaserColor(Color color)
    {
        laserLine.startColor = color;
        laserLine.endColor = color;
    }
}