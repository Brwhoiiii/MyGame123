using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCollisionHandler : MonoBehaviour
{
    [Header("撞击天赋设置")]
    public float requiredSpeedForImpact = 12f; // 触发撞击所需的最小速率
    public float impactDamage = 5f;          // 撞击对敌人造成的伤害

    private Rigidbody rb;
    private PlayerStats stats;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        stats = GetComponent<PlayerStats>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        var tm = GetComponent<TalentManager>();
        if (tm.hasImpactSpeed)
        {
            // 获取碰撞瞬间的相对速率
            float impactVelocity = rb.velocity.magnitude;

            if (impactVelocity >= requiredSpeedForImpact)
            {
                if (collision.gameObject.CompareTag("Enemy"))
                {
                    // 1. 对敌人造成伤害
                    EnemyStats enemy = collision.gameObject.GetComponent<EnemyStats>();
                    if (enemy != null)
                    {
                        Vector3 knockbackDir = transform.right * 10f;
                        enemy.TakeDamage(impactDamage, knockbackDir);
                        Debug.Log("高速撞击！造成伤害：" + impactDamage);

                        // 2. 产生撞击特效（可选）
                        // Instantiate(impactEffect, collision.contacts[0].point, Quaternion.identity);

                        // 3. 关键：让玩家不受伤
                        // 我们需要阻止敌人的脚本在那一帧调用 TakeDamage
                        // 技巧：可以暂时开启一个极短的无敌状态
                        StartCoroutine(TemporaryInvincibility(0.1f));
                        return; // 跳过常规伤害逻辑
                    }
                }
            }
        }
    }

    IEnumerator TemporaryInvincibility(float duration)
    {
        stats.isInvincible = true;
        Debug.Log("触发冲锋");
        yield return new WaitForSeconds(duration);
        stats.isInvincible = false;
    }
}
