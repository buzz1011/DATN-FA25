using UnityEngine;
using System.Collections;

public class BombZone : MonoBehaviour
{
    [Header("Cài đặt Bom")]
    public GameObject bombPrefab;    // Kéo Prefab quả bom vào đây
    public float dropInterval = 2f;  // Thời gian rơi (2s/lần)

    [Header("Cài đặt Phạm vi")]
    [Tooltip("Điểm ở trên trời nơi bom bắt đầu rơi")]
    public Transform skySpawnPoint;  
    
    [Tooltip("Điểm trung tâm dưới đất để tính phạm vi rơi")]
    public Transform groundTargetPoint; 
    
    [Tooltip("Phạm vi rơi ngẫu nhiên (10m)")]
    public float spawnRadius = 10f;  

    private Coroutine bombingCoroutine;

    // Khi Player đi vào vùng kích hoạt
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (bombingCoroutine == null)
            {
                bombingCoroutine = StartCoroutine(SpawnBombs());
            }
        }
    }

    // Khi Player đi ra khỏi vùng
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (bombingCoroutine != null)
            {
                StopCoroutine(bombingCoroutine);
                bombingCoroutine = null;
            }
        }
    }

    IEnumerator SpawnBombs()
    {
        while (true)
        {
            // 1. Tính toán vị trí rơi
            // Lấy X ngẫu nhiên trong phạm vi 10m quanh điểm mốc dưới đất
            float randomX = groundTargetPoint.position.x + Random.Range(-spawnRadius, spawnRadius);
            
            // Y thì lấy theo độ cao của điểm trên trời
            Vector2 spawnPos = new Vector2(randomX, skySpawnPoint.position.y);

            // 2. Tạo bom
            if (bombPrefab != null)
            {
                Instantiate(bombPrefab, spawnPos, Quaternion.identity);
            }

            // 3. Chờ 2s
            yield return new WaitForSeconds(dropInterval);
        }
    }

    // Vẽ Gizmos để dễ nhìn vùng bom rơi
    void OnDrawGizmos()
    {
        if (groundTargetPoint != null && skySpawnPoint != null)
        {
            // Vẽ phạm vi trên mặt đất (Màu đỏ)
            Gizmos.color = new Color(1, 0, 0, 0.5f);
            Gizmos.DrawCube(groundTargetPoint.position, new Vector3(spawnRadius * 2, 0.5f, 0));

            // Vẽ đường độ cao rơi (Màu vàng)
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(new Vector2(groundTargetPoint.position.x, skySpawnPoint.position.y), 
                            new Vector2(groundTargetPoint.position.x, groundTargetPoint.position.y));
            
            // Vẽ điểm xuất phát trên trời
            Gizmos.DrawWireSphere(skySpawnPoint.position, 0.5f);
        }
        
        // Vẽ vùng Trigger của BoxCollider (Màu xanh lá)
        Gizmos.color = Color.green;
        var col = GetComponent<BoxCollider2D>();
        if (col != null)
        {
            Gizmos.DrawWireCube(transform.position + (Vector3)col.offset, col.size);
        }
    }
}