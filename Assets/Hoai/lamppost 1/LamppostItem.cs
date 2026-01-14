using UnityEngine;

public class LamppostItem : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (LamppostManager.Instance != null)
            {
                LamppostManager.Instance.PickUpStone();
                
                // Thêm âm thanh nhặt nếu thích
                Destroy(gameObject); // Xóa viên đá trên đất
            }
        }
    }
}