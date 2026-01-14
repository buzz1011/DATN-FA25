using UnityEngine;

public class GatePuzzleItem : MonoBehaviour
{
    [Header("Hiệu ứng")]
    public GameObject pickupVFX; // Hiệu ứng nổ khi nhặt (nếu có)

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            AudioManager.Instance.PlaySFX("ItemPickup");
            // 1. Gọi Manager để cộng số
            if (GateFragmentManager.Instance != null)
            {
                GateFragmentManager.Instance.AddFragment();
            }
            else
            {
                Debug.LogWarning("Không tìm thấy GateFragmentManager! Hãy chắc chắn bạn đã tạo GameObject GameManager và gắn script GateFragmentManager.");
            }

            // 2. Tạo hiệu ứng (tùy chọn)
            if (pickupVFX != null)
            {
                Instantiate(pickupVFX, transform.position, Quaternion.identity);
            }
                 //  Hiển thị quest khi vào gameplay
        if (QuestManager.Instance != null)
            QuestManager.Instance.SetQuest("New quest!", "Tìm đủ 3 mảnh chia khoá.");
            // 3. Biến mất
            Destroy(gameObject);
        }
    }
}