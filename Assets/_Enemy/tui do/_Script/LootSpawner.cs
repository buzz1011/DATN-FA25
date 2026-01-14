using UnityEngine;

public class LootSpawner : MonoBehaviour
{
    [Header("Cài đặt rơi đồ")]
    public GameObject itemPrefab; // Kéo Prefab cục tiền vào đây
    public int minAmount = 3;     // Rớt tối thiểu bao nhiêu cục
    public int maxAmount = 6;     // Rớt tối đa bao nhiêu cục

    [Header("Vị trí rơi (Tùy chọn)")]
    [Tooltip("Kéo một Empty GameObject vào đây để định vị trí rơi. Nếu để trống, nó sẽ rơi ngay tại tâm của quái.")]
    public Transform dropPoint; 

    // Gọi hàm này khi quái chết
    public void DropLoot()
    {
        // Kiểm tra an toàn: Nếu chưa gắn Prefab thì báo lỗi và dừng lại
        if (itemPrefab == null)
        {
            Debug.LogWarning($"Object '{gameObject.name}' có LootSpawner nhưng chưa gắn 'itemPrefab'!");
            return;
        }

        int amount = Random.Range(minAmount, maxAmount + 1);

        for (int i = 0; i < amount; i++)
        {
            // --- XỬ LÝ VỊ TRÍ ---
            // Dùng toán tử 3 ngôi: Nếu dropPoint khác null thì lấy vị trí của nó, ngược lại thì dùng transform.position
            Vector3 finalPosition = (dropPoint != null) ? dropPoint.position : transform.position;

            // Spawn ngay tại vị trí đã tính toán
            Instantiate(itemPrefab, finalPosition, Quaternion.identity);
        }
    }
}