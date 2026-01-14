using UnityEngine;
using System.Collections;

public class MeteorSpawner : MonoBehaviour
{
    [Header("Meteor Settings")]
    public GameObject meteorPrefab;      // Prefab của thiên thạch
    public int meteorCount = 10;         // Số thiên thạch rơi ra mỗi lần
    public float spawnHeight = 10f;      // Chiều cao spawn từ trên trời
    public float spawnRangeX = 8f;       // Phạm vi spawn theo trục X
    public float spawnRangeZ = 8f;       // Phạm vi spawn theo trục Z
    public float spawnInterval = 0.2f;   // Khoảng cách giữa các meteor

    [Header("Spawn Area Center (Optional)")]
    public Transform spawnCenter;        // Vị trí trung tâm của khu vực rơi, nếu null thì spawn quanh (0,0)

    // ================================
    // Hàm được gọi từ Animation Event
    // ================================
    public void SpawnMeteors()
    {
        StartCoroutine(SpawnMeteorCoroutine());
    }

    IEnumerator SpawnMeteorCoroutine()
    {
        for (int i = 0; i < meteorCount; i++)
        {
            // Xác định vị trí spawn ngẫu nhiên
            Vector3 center = spawnCenter != null ? spawnCenter.position : Vector3.zero;

            Vector3 spawnPos = new Vector3(
                center.x + Random.Range(-spawnRangeX, spawnRangeX),
                center.y + spawnHeight,
                center.z + Random.Range(-spawnRangeZ, spawnRangeZ)
            );

            Instantiate(meteorPrefab, spawnPos, Quaternion.identity);

            yield return new WaitForSeconds(spawnInterval);
        }
    }
}
