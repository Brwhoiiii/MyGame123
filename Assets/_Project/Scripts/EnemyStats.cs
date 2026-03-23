using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    public float maxHealth = 10f;
    public float currentHealth;

    public GameObject deathEffect;     // 死亡特效
    public GameObject[] lootPrefabs;   // 掉落物（枪械或道具）
    [Range(0, 1)] public float dropRate = 0.2f;

    void Start()
    {
        currentHealth = maxHealth;
    }
    void LateUpdate()
    {
        transform.position = new Vector3(transform.position.x, transform.position.y, 0f);
    }

    public void TakeDamage(float damage, Vector3 knockback)
    {
        currentHealth -= damage;

        // 简单的受击反馈：受击变色或击退
        StopAllCoroutines();
        if (GetComponent<HitFlash>()) GetComponent<HitFlash>().Flash();
        CameraFollow.Instance.Shake(0.15f, 0.3f);
        //StartCoroutine(HitFeedback());

        // 施加物理击退
        if (GetComponent<Rigidbody>())
        {
            GetComponent<Rigidbody>().AddForce(knockback, ForceMode.Impulse);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    System.Collections.IEnumerator HitFeedback()//击中反馈
    {
        var renderer = GetComponentInChildren<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            renderer.material.color = Color.white;
        }
    }

    public virtual void Die()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddKill();
        }
        PlayerStats player = FindObjectOfType<PlayerStats>();
        if (player != null)
        {
            player.OnEnemyKilled();
        }
        //播放/实例化死亡特效（如果有）
        if (deathEffect != null)
        {
            Instantiate(deathEffect, transform.position, Quaternion.identity);
        }

        //掉落物品
        if (lootPrefabs != null && lootPrefabs.Length > 0)
        {
            foreach (var prefab in lootPrefabs)
            {
                if (prefab == null) continue;
                if (Random.value <= dropRate)
                {
                    Instantiate(prefab, transform.position, Quaternion.identity);
                }
            }
        }

        //销毁对象
        Destroy(gameObject);
    }
}