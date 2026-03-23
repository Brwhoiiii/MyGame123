using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bat : MonoBehaviour
{
    public enum EnemyState { Patrolling, ChargingUp, Dashing, Cooldown }
    public EnemyState currentState = EnemyState.Patrolling;

    [Header("移动与巡逻")]
    public float moveSpeed = 2f;
    public float wallDetectDistance = 0.5f;
    public LayerMask wallLayer;
    private bool movingRight = true;

    [Header("检测与冲刺")]
    public float detectionRange = 7f;
    public float dashSpeed = 15f;
    public float chargeTime = 1f;      // 蓄力时间
    public float maxDashDistance = 10f; // 最大冲刺距离
    public float cooldownTime = 1.5f;
    public LayerMask playerLayer;

    [Header("引用")]
    public Transform visualsChild;
    public Transform wallCheckPoint;

    private Rigidbody rb;
    private Transform player;
    private Vector3 dashDirection;
    private Vector3 dashStartPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        // 初始状态
        currentState = EnemyState.Patrolling;
    }

    void FixedUpdate()
    {
        switch (currentState)
        {
            case EnemyState.Patrolling:
                HandlePatrol();
                CheckForPlayer();
                break;
            case EnemyState.Dashing:
                HandleDash();
                break;
        }
    }

    //巡逻逻辑
    void HandlePatrol()
    {
        rb.velocity = new Vector3(movingRight ? moveSpeed : -moveSpeed, 0, 0);

        // 墙壁检测
        bool hitWall = Physics.Raycast(wallCheckPoint.position, movingRight ? Vector3.right : Vector3.left, wallDetectDistance, wallLayer);
        if (hitWall)
        {
            Flip();
        }
    }

    void Flip()
    {
        movingRight = !movingRight;
        float yRotation = movingRight ? 0f : 180f;
        transform.rotation = Quaternion.Euler(0, yRotation, 0);
    }

    //玩家检测
    void CheckForPlayer()
    {
        if (player == null) return;

        float distToPlayer = Vector3.Distance(transform.position, player.position);
        if (distToPlayer <= detectionRange)
        {
            // 视线检查：确保中间没有墙
            Vector3 dirToPlayer = (player.position - transform.position).normalized;
            if (!Physics.Raycast(transform.position, dirToPlayer, distToPlayer, wallLayer))
            {
                StartCoroutine(PrepareCharge());
            }
        }
    }

    // 蓄力阶段
    IEnumerator PrepareCharge()
    {
        currentState = EnemyState.ChargingUp;
        rb.velocity = Vector2.zero;

        // 锁定冲刺方向
        dashDirection = (player.position - transform.position).normalized;

        // 视觉反馈：蓄力时微微抖动或变色
        float t = 0;
        Vector3 originalPos = visualsChild.localPosition;
        while (t < chargeTime)
        {
            visualsChild.localPosition = originalPos + Random.insideUnitSphere * 0.1f;
            t += Time.deltaTime;
            yield return null;
        }
        visualsChild.localPosition = originalPos;

        // 开始冲刺
        dashStartPosition = transform.position;
        currentState = EnemyState.Dashing;
    }

    //冲刺逻辑
    void HandleDash()
    {
        rb.velocity = dashDirection * dashSpeed;

        // 检查冲刺终止条件：
        // A. 撞墙
        if (Physics.Raycast(transform.position, dashDirection, 0.6f, wallLayer))
        {
            StopDash();
        }
        // B. 超过最大距离
        if (Vector3.Distance(dashStartPosition, transform.position) >= maxDashDistance)
        {
            StopDash();
        }
    }

    // 撞击玩家处理 (由 OnCollisionEnter 触发)
    private void OnCollisionEnter(Collision collision)
    {
        if (currentState == EnemyState.Dashing)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                collision.gameObject.GetComponent<PlayerStats>()?.TakeDamage(1);
                StopDash();
            }
        }
    }

    void StopDash()
    {
        rb.velocity = Vector2.zero;
        StartCoroutine(CooldownRoutine());
    }

    IEnumerator CooldownRoutine()
    {
        currentState = EnemyState.Cooldown;
        yield return new WaitForSeconds(cooldownTime);
        currentState = EnemyState.Patrolling;
    }

    // 辅助调试
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        if (wallCheckPoint)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(wallCheckPoint.position, (movingRight ? Vector3.right : Vector3.left) * wallDetectDistance);
        }
    }
}
