using UnityEngine;

public class LootItem : MonoBehaviour
{
    public GunData gunToGive;      // 这把掉落物代表哪支枪
    public float rotateSpeed = 50f;
    public float bobSpeed = 2f;    // 悬浮上下晃动的频率
    public float bobAmount = 0.2f; // 悬浮上下晃动的幅度

    private Vector3 startPos;
    private Rigidbody rb;

    void Start()
    {
        startPos = transform.position;
        rb = GetComponent<Rigidbody>();

        // 1. 初始弹出：给它一个向上的随机力，像喷泉一样
        if (rb != null)
        {
            Vector3 force = new Vector3(Random.Range(-2f, 2f), 5f, 0f);
            rb.AddForce(force, ForceMode.Impulse);
        }

        // 2秒后关闭物理，开启悬浮（可选，为了让它浮在空中好捡）
        Invoke("EnableFloating", 1.5f);
    }

    void Update()
    {
        // 视觉效果：旋转
        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);

        // 视觉效果：上下浮动 (仅在 EnableFloating 后更自然)
        if (rb != null && rb.isKinematic)
        {
            float newY = startPos.y + Mathf.Sin(Time.time * bobSpeed) * bobAmount;
            transform.position = new Vector3(transform.position.x, newY, transform.position.z);
        }
    }

    private void EnableFloating()
    {
        if (rb == null) return;
        rb.isKinematic = true; // 关闭物理模拟
        startPos = transform.position; // 记录悬浮基准点
    }

    // 拾取判定
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // 给玩家换枪
            other.GetComponent<GunController>().EquipGun(gunToGive);

            // 触发拾取特效 (比如亮光或音效)
            Debug.Log($"拾取了: {gunToGive.gunName}");

            Destroy(gameObject);
        }
    }
}