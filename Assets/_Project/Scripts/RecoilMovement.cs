using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(Rigidbody))]

public class RecoilMovement : MonoBehaviour
{
    [Header("移动与物理")]
    public float recoilStrength = 12f;   // 后坐力强度
    public float maxFallSpeed = 20f;    // 最大下落速度限制
    public float linearDrag = 1f;       // 空中阻力（数值越高，移动越精准但手感越重）

   // [Header("射击相关")]
   // public Transform gunPivot;          // 枪的旋转中心（建议设为玩家子物体）
   // public GameObject bulletPrefab;     // 子弹预制体
    //public Transform firePoint;         // 枪口位置
    //public float fireRate = 0.2f;       // 射击间隔

    private Rigidbody rb;
    private float nextFireTime;
    private Camera mainCam;
    [Header("突进设置")]
    public float dashForce = 25f;
    public float dashCooldown = 2f;
    private float lastDashTime;
    private float limitBypassTimer = 0f;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        mainCam = Camera.main;

        // 物理配置：锁定 Z 轴位移和所有旋转，防止角色飞出平面或乱滚
        rb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
        rb.drag = linearDrag;
    }

    void Update()
    {
        var tm = GetComponent<TalentManager>();
        if (tm != null && tm.hasDash)
        {
            if (Input.GetMouseButtonDown(1) && Time.time >= lastDashTime + dashCooldown)
            {
                ExecuteDash();
            }
        }
    }
    void ExecuteDash()
    {
        // 获取当前鼠标指向的反方向
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = -Camera.main.transform.position.z;
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
        Vector3 dashDir = -(transform.position - worldPos).normalized;
        dashDir.z = 0;

        // 瞬间施加强力
        rb.velocity = Vector3.zero; // 先清空当前速度，让突进更精准
        rb.AddForce(dashDir * dashForce, ForceMode.Impulse);

        lastDashTime = Time.time;

        // 这里可以触发一个很帅的残影特效或屏幕抖动
        CameraFollow.Instance.Shake(0.2f, 0.5f);
    }
    void LateUpdate()
    {
        transform.position = new Vector3(transform.position.x, transform.position.y, 0f);
    }

    void FixedUpdate()
    {
        if (limitBypassTimer > 0)
        {
            limitBypassTimer -= Time.fixedDeltaTime;
            // 在爆发时间内，不做硬性速度裁剪，或者将限速值调高（如 2 倍）
        }
        else
        {
            // 只有在自然状态下，才限制最大下落速度
            if (rb.velocity.y < -maxFallSpeed)
            {
                rb.velocity = new Vector3(rb.velocity.x, -maxFallSpeed, rb.velocity.z);
            }
        }
    }
    public void ApplyRecoil(Vector3 shootDirection, float force)
    {
        // 核心：施加反向力

        rb.AddForce(-shootDirection * force, ForceMode.Impulse);
        limitBypassTimer = 0.2f;
        // 垂直速度限制逻辑
        if (rb.velocity.y > 10f)
            rb.velocity = new Vector3(rb.velocity.x, 10f, rb.velocity.z);
    }
}
