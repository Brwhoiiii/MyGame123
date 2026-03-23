using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.UI.GridLayoutGroup;

public class ThrowalbeGun : MonoBehaviour
{
    public float damage = 5f;
    public float knockbackForce = 5f;
    private void OnTriggerEnter(Collider other)
    {
        // 1. 检查是否击中怪物
        if (other.CompareTag("Enemy"))
        {
            EnemyStats enemy = other.GetComponent<EnemyStats>();
            if (enemy != null)
            {
                Vector3 knockbackDir = transform.right * knockbackForce;
                enemy.TakeDamage(damage, knockbackDir);
            }
            Destroy(gameObject); // 击中后销毁
        }
    }
}
