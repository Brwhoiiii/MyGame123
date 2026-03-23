using UnityEngine;
using System.Collections.Generic;

public class MapGenerator : MonoBehaviour
{
    [Header("房间模板库")]
    public List<GameObject> normalRooms;
    public List<GameObject> eliteRooms;
    public List<GameObject> rewardRooms;

    [Header("生成设置")]
    public Transform playerTransform;
    public int initialRooms = 5;      // 初始生成的房间数量
    public float spawnThreshold = 30f; // 玩家距离最后一个出口多远时生成新房

    private Vector3 nextSpawnPoint = Vector3.zero;
    private List<GameObject> activeRooms = new List<GameObject>();
    public int roomsGeneratedCount = 0;
    void Start()
    {
        // 初始生成
        for (int i = 0; i < initialRooms; i++)
        {
            GenerateRoom();
        }
    }

    void Update()
    {
        // 核心逻辑：检查玩家是否接近当前最底部的房间
        if (Vector3.Distance(playerTransform.position, nextSpawnPoint) < spawnThreshold)
        {
            GenerateRoom();
        }

        // 清理上方太远的房间以优化性能
        CleanupOldRooms();
    }

    void GenerateRoom()
    {
        if (roomsGeneratedCount >= 10)
        {
            // 【修正1】确保从 eliteRooms 列表里抽，而不是 normalRooms
            GameObject BossroomPrefab = eliteRooms[Random.Range(0, eliteRooms.Count)];
            GameObject newBossRoomObj = Instantiate(BossroomPrefab);
            Room bossRoomScript = newBossRoomObj.GetComponent<Room>();

            Vector3 currentBossRoomScale = newBossRoomObj.transform.localScale;
            Vector3 scaledEntryOffset = Vector3.Scale(bossRoomScript.entryPoint.localPosition, currentBossRoomScale);

            newBossRoomObj.transform.position = nextSpawnPoint - scaledEntryOffset;

            if (bossRoomScript != null)
            {
                bossRoomScript.InitializeRoom(3); 
            }

            nextSpawnPoint = bossRoomScript.exitPoint.position;
            activeRooms.Add(newBossRoomObj);

            Debug.Log("Boss房间已生成");

            roomsGeneratedCount = 0;
            return;
        }

        GameObject roomPrefab = normalRooms[Random.Range(0, normalRooms.Count)];
        GameObject newRoomObj = Instantiate(roomPrefab);
        Room roomScript = newRoomObj.GetComponent<Room>();
        Vector3 currentScale = newRoomObj.transform.localScale;

        if (activeRooms.Count == 0)
        {
            newRoomObj.transform.position = Vector3.zero;
        }
        else
        {
            Vector3 scaledEntryOffset = Vector3.Scale(roomScript.entryPoint.localPosition, currentScale);
            newRoomObj.transform.position = nextSpawnPoint - scaledEntryOffset;
        }

        if (roomScript != null)
        {
            roomScript.InitializeRoom(1);
        }

        nextSpawnPoint = roomScript.exitPoint.position;
        activeRooms.Add(newRoomObj);
        roomsGeneratedCount++;
    }

    void CleanupOldRooms()
    {
        if (activeRooms.Count > 10)
        {
            if (playerTransform.position.y < activeRooms[5].transform.position.y - 20f)
            {
                Destroy(activeRooms[0]);
                activeRooms.RemoveAt(0);
            }
        }
    }
}