using UnityEngine;

public class DestructibleObject : MonoBehaviour
{
    public float health = 1f;
    public GameObject breakEffect; // 破碎特效
    public GameObject[] lootPool;  // 掉落物池

    public void TakeDamage(float damage)
    {
        health -= damage;
        if (health <= 0) Break();
    }

    void Break()
    {
        // 1. 生成特效
        if (breakEffect) Instantiate(breakEffect, transform.position, Quaternion.identity);

        // 2. 随机掉落（比如 20% 概率掉落枪械）
        if (Random.value < 0.2f && lootPool.Length > 0)
        {
            Instantiate(lootPool[Random.Range(0, lootPool.Length)], transform.position, Quaternion.identity);
        }

        // 3. 销毁木箱
        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        // 被玩家子弹击中
        if (other.CompareTag("Bullet"))
        {
            TakeDamage(1);
            // 注意：子弹脚本里也要处理碰撞木箱后销毁
        }
    }
}