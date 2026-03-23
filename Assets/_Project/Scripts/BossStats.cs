using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossStats : EnemyStats
{
    public override void Die()
    {
        // 特效
        Debug.Log("精英怪被击败！");

        // 触发天赋选择系统
        // 查找场景中的 TalentUI 脚本并显示
        TalentUI ui = FindObjectOfType<TalentUI>();
        if (ui != null)
        {
            // 延迟一秒弹出，给玩家一点缓冲和捡掉落物的时间
            ui.Invoke("ShowSelection", 1.5f);
        }
        Room parentRoom = GetComponentInParent<Room>();

        if (parentRoom != null)
        {
            parentRoom.OpenExit();
        }
        else
        {
            Debug.LogWarning("未找到父级房间，尝试全局搜索...");
        }
        //执行基础死亡逻辑（掉落、销毁）
        base.Die();
    }
}