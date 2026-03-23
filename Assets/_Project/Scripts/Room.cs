using System.Collections.Generic;
using UnityEngine;

public class Room : MonoBehaviour
{
    public float roomHeight = 20f; // 房间的总高度
    public Transform exitPoint;   // 房间底部的出口点（用于连接下一个房间）
    public Transform entryPoint;

    [System.Serializable]
    public struct EnemySpawnData
    {
        public Transform spawnPoint;    // 生成的位置
        public GameObject enemyPrefab;  // 指定要生成的敌人预制体
    }

    [Header("敌人配置")]
    public List<EnemySpawnData> enemySpawns;
    [Header("Boss 房专用")]
    public GameObject exitGate;

    //当房间生成时，随机在生成点产生内容
    public void InitializeRoom(int difficultyLevel)
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.IncreaseDepth();
        }
        if (difficultyLevel == 3 && exitGate != null)
        {
            exitGate.SetActive(true);
        }
        SpawnEnemies();
    }
    public Vector3 GetEntryOffset()
    {
        // 返回入口点相对于房间 Transform 根节点的本地坐标
        return entryPoint.localPosition;
    }
    public void OpenExit()
    {
        if (exitGate != null)
        {
            Debug.Log("Boss 已死，出口开启！");
            exitGate.SetActive(false);
            if (CameraFollow.Instance != null)
                CameraFollow.Instance.Shake(0.3f, 0.5f);
        }
    }
    void SpawnEnemies()
    {
        foreach (var data in enemySpawns)
        {
            if (data.spawnPoint != null && data.enemyPrefab != null)
            {
                if (Random.value < 0.5f) // 50% 概率生成敌人
                {
                    // 在指定位置生成指定敌人
                    GameObject enemy = Instantiate(data.enemyPrefab, data.spawnPoint.position, Quaternion.identity);

                    // 将生成的敌人设为房间的子物体，方便房间销毁时一起回收
                    enemy.transform.SetParent(this.transform);
                }
            }
        }
    }
}