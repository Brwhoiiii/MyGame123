using UnityEngine;

public class DamageDealer : MonoBehaviour
{
    public float damageAmount = 1f;
    public GameObject self;

    // 当玩家撞到这个怪物时
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<PlayerStats>().TakeDamage(damageAmount);
        }
    }
}