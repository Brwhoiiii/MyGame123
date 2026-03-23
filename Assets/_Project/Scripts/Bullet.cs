using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 20f;
    public float damage = 5f;
    public float lifeTime = 3f;
    public float knockbackForce = 5f;
    public GunController owner;

    void Start()
    {
        Destroy(gameObject, lifeTime);
        GetComponent<Rigidbody>().velocity = transform.right * speed;
    }

    private void OnTriggerEnter(Collider other)
    {
        // 1. 检查是否击中怪物
        if (other.CompareTag("Enemy"))
        {
            EnemyStats enemy = other.GetComponent<EnemyStats>();
            if (enemy != null)
            {
                if (owner != null) owner.OnBulletHit();
                Vector3 knockbackDir = transform.right * knockbackForce;
                enemy.TakeDamage(damage, knockbackDir);
            }
            Destroy(gameObject); // 击中后销毁
        }

        // 2. 击中墙壁
        if (other.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}