using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public static CameraFollow Instance;
    public Transform target;        // 玩家变换组件
    public float smoothSpeed = 0.125f; // 平滑跟随速度
    public Vector3 offset = new Vector3(0, 0, -10); // 摄像机相对于玩家的偏移
    private Vector3 shakeOffset; // 震动产生的偏移量
    void Awake() { Instance = this; }
    void LateUpdate()
    {
        if (target == null) return;

        // 锁定 X 轴（不横向移动），只跟随 Y 轴（上下移动）
        float targetY = target.position.y + offset.y;
        Vector3 desiredPosition = new Vector3(offset.x, targetY, offset.z);

        // 平滑插值
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;
    }
    public void Shake(float duration, float magnitude)
    {
        StopAllCoroutines(); 
        StartCoroutine(DoShake(duration, magnitude));
    }
    private System.Collections.IEnumerator DoShake(float duration, float magnitude)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            shakeOffset = new Vector3(x, y, 0);
            elapsed += Time.deltaTime;
            yield return null;
        }
        shakeOffset = Vector3.zero;
    }
}