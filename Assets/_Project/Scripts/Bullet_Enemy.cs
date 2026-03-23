using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet_Enemy : MonoBehaviour
{
    public float speed = 20f;
    public float damage = 5f;
    public float lifeTime = 3f;
    public float knockbackForce = 5f;

    void Start()
    {
        Destroy(gameObject, lifeTime);
        GetComponent<Rigidbody>().velocity = transform.right * speed;
    }

    private void OnTriggerEnter(Collider other)
    {
        // 1. 检查是否击中玩家
        if (other.CompareTag("Player"))
        {
            PlayerStats player = other.GetComponent<PlayerStats>();
            if (player != null)
            {
                Vector3 knockbackDir = transform.right * knockbackForce;
                player.TakeDamage(damage);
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
