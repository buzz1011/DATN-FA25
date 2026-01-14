using UnityEngine;
using System.Collections.Generic; // Cần dòng này để dùng List

public class DestroyOnContact : MonoBehaviour
{
    [Header("Cấu hình Va Chạm")]
    [Tooltip("Danh sách các Tag sẽ khiến object này bị hủy khi chạm vào")]
    public List<string> targetTags; 

    [Header("Hiệu ứng (Tùy chọn)")]
    [Tooltip("Prefab hiệu ứng nổ/bụi khi biến mất (nếu có)")]
    public GameObject destroyVfx;
    
    [Tooltip("Có phá hủy chính object này không? (Thường là có)")]
    public bool destroySelf = true;

    // --- XỬ LÝ TRIGGER ---
    private void OnTriggerEnter2D(Collider2D other)
    {
        CheckTagsAndDestroy(other.gameObject);
    }

    // --- XỬ LÝ COLLISION ---
    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckTagsAndDestroy(collision.gameObject);
    }

    // --- HÀM KIỂM TRA CHUNG ---
    void CheckTagsAndDestroy(GameObject obj)
    {
        // Duyệt qua danh sách tag bạn đã điền trong Inspector
        foreach (string tagToCheck in targetTags)
        {
            // So sánh tag của vật va chạm với tag trong danh sách
            if (obj.CompareTag(tagToCheck))
            {
                TriggerDestruction();
                return; // Thoát luôn sau khi tìm thấy tag đúng
            }
        }
    }

    void TriggerDestruction()
    {
        // 1. Tạo hiệu ứng (nếu có)
        if (destroyVfx != null)
        {
            Instantiate(destroyVfx, transform.position, Quaternion.identity);
        }

        // 2. Tự hủy
        if (destroySelf)
        {
            Destroy(gameObject);
        }
    }
}