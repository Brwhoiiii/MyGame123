using UnityEngine;
using UnityEngine.AI; // 如果使用导航系统

public class BaseEnemyAI : MonoBehaviour
{
    public enum EnemyState { Idle, Patrol, Chase, Attack }
    public EnemyState currentState = EnemyState.Patrol;

    [Header("感知设置")]
    public float viewRange = 10f;      // 视野范围
    public float attackRange = 2f;    // 攻击范围
    public Transform target;           // 玩家引用

    [Header("巡逻设置")]
    public Transform[] patrolPoints;   // 巡逻点
    protected int currentPointIndex;
    public float moveSpeed = 3f;

    protected Rigidbody rb;

    protected virtual void Start()
    {
        rb = GetComponent<Rigidbody>();
        target = GameObject.FindGameObjectWithTag("Player").transform;
    }

    protected virtual void Update()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, target.position);

        // 状态转换逻辑
        switch (currentState)
        {
            case EnemyState.Patrol:
                if (distanceToPlayer < viewRange) currentState = EnemyState.Chase;
                DoPatrol();
                break;
            case EnemyState.Chase:
                if (distanceToPlayer < attackRange) currentState = EnemyState.Attack;
                if (distanceToPlayer > viewRange * 1.5f) currentState = EnemyState.Patrol;
                DoChase();
                break;
            case EnemyState.Attack:
                if (distanceToPlayer > attackRange) currentState = EnemyState.Chase;
                DoAttack();
                break;
        }
    }

    protected virtual void DoPatrol()
    {
        if (patrolPoints.Length == 0) return;

        Vector3 goal = patrolPoints[currentPointIndex].position;
        MoveTowards(goal);

        if (Vector3.Distance(transform.position, goal) < 0.5f)
        {
            currentPointIndex = (currentPointIndex + 1) % patrolPoints.Length;
        }
    }

    protected virtual void DoChase()
    {
        MoveTowards(target.position);
    }

    protected virtual void DoAttack()
    {
        // 基础攻击逻辑：撞击或射击
    }

    protected void MoveTowards(Vector3 position)
    {
        Vector3 direction = (position - transform.position).normalized;
        direction.z = 0; // 锁定在2D平面
        rb.MovePosition(transform.position + direction * moveSpeed * Time.deltaTime);
    }
}