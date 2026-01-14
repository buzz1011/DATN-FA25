using UnityEngine;
using System.Collections;
using System.Collections.Generic; // Cần thư viện này để dùng List

public class RockSkill : MonoBehaviour
{
    [Header("Rock Settings")]
    public GameObject rockPrefab;    // Prefab viên đá
    
    [Header("Spawn Points")]
    public List<Transform> spawnPoints; // Kéo các điểm rơi vào đây

    [Header("Skill Config")]
    // Đã xóa minRocks/maxRocks vì bây giờ số lượng phụ thuộc vào spawnPoints
    public float spawnDelay = 0.3f;  // Độ trễ tối đa giữa các viên
    private bool isCasting = false;

    // Hàm này được Animation Event gọi
    public void CastRockSkill()
    {
        if (isCasting) return; // Tránh gọi nhiều lần cùng lúc
        StartCoroutine(SpawnRocksRoutine());
    }

    IEnumerator SpawnRocksRoutine()
    {
        isCasting = true;
        // Kiểm tra an toàn
        if (rockPrefab == null || spawnPoints == null || spawnPoints.Count == 0)
        {
            Debug.LogWarning("Lỗi RockSkill: Chưa gán Prefab hoặc Danh sách điểm rơi đang trống!");
            yield break;
        }

        // 1. Tạo một danh sách tạm thời (Copy từ danh sách gốc)
        // Mục đích: Để ta có thể "gạch tên" những điểm đã rơi đá rồi, tránh rơi trùng lặp
        List<Transform> availablePoints = new List<Transform>(spawnPoints);

        // 2. Vòng lặp chạy cho đến khi danh sách tạm thời hết sạch điểm
        while (availablePoints.Count > 0)
        {
            // A. Chọn ngẫu nhiên 1 điểm trong số các điểm còn lại
            int randomIndex = Random.Range(0, availablePoints.Count);
            Transform targetPoint = availablePoints[randomIndex];

            // B. Tạo viên đá tại điểm đó
            if (targetPoint != null)
            {
                Instantiate(rockPrefab, targetPoint.position, Quaternion.identity);
            }

            // C. QUAN TRỌNG: Xóa điểm này khỏi danh sách tạm
            // Để vòng lặp sau không chọn trúng điểm này nữa -> Đảm bảo rơi duy nhất 1 lần
            availablePoints.RemoveAt(randomIndex);

            // D. Chờ một chút (Random) để tạo độ lệch thời gian
            yield return new WaitForSeconds(Random.Range(0.1f, spawnDelay));
        }
    }
    
    // Vẽ vị trí các điểm rơi trong Scene để dễ nhìn
    void OnDrawGizmos()
    {
        if (spawnPoints == null) return;

        Gizmos.color = Color.yellow;
        foreach (Transform point in spawnPoints)
        {
            if (point != null)
            {
                Gizmos.DrawWireSphere(point.position, 0.5f);
                Gizmos.DrawIcon(point.position, "sv_icon_dot10_pix16_gizmo", true);
            }
        }
    }
}