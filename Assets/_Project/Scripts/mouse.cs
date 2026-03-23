using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class mouse : MonoBehaviour
{
    [Header("移动设置")]
    public float moveSpeed = 2f;
    private bool movingRight = true;

    [Header("检测设置")]
    public Transform groundCheckPoint; // 在怪物前方的一个空物体位置
    public float detectionDistance = 0.5f; // 检测射线的长度
    public LayerMask groundLayer;      // 只有属于这个层级的物体才被认为是平台

    [Header("模型")]
    public Transform visualsChild;
    private Vector3 originalScale;
    private Rigidbody rb;


    void Awake()
    {
  

        rb = GetComponent<Rigidbody>();

      
        

        // 初始化朝向
        UpdateOrientation();
    }

    void FixedUpdate()
    {
      

        //核心移动逻辑：始终沿着物体的“右侧”（红色轴）移动
        Vector3 moveVelocity = transform.right * moveSpeed;
        rb.velocity = new Vector3(moveVelocity.x, rb.velocity.y, moveVelocity.z);

        //边缘检测
        bool isGroundAhead = Physics.Raycast(groundCheckPoint.position, Vector3.down, detectionDistance, groundLayer);

        //调试红线：确保你在 Scene 窗口能看到它
        Debug.DrawRay(groundCheckPoint.position, Vector3.down * detectionDistance, isGroundAhead ? Color.green : Color.red);

        //如果前面没路了，翻转方向
        if (!isGroundAhead)
        {
            Flip();
        }
    }

    void Flip()
    {
        movingRight = !movingRight;
        UpdateOrientation();
    }

    void UpdateOrientation()
    {
        float yRotation = movingRight ? 0f : 180f;
        transform.rotation = Quaternion.Euler(0, yRotation, 0);
    }

   
}
