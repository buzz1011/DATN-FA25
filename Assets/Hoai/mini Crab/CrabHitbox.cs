using UnityEngine;

public class CrabHitbox : MonoBehaviour
{
    public int damage = 1; // Sát thương của cú đấm

    // // Dùng OnTriggerEnter2D là chuẩn nhất cho Hitbox vũ khí
    // private void OnTriggerEnter2D(Collider2D other)
    // {
    //     if (other.CompareTag("Player"))
    //     {
    //         var playerHealth = other.GetComponent<PlayerHealth>();
    //         // Hoặc tìm ở cha nếu collider nằm ở con của Player
    //         if (playerHealth == null) playerHealth = other.GetComponentInParent<PlayerHealth>();

    //         if (playerHealth != null)
    //         {
    //             playerHealth.TakeDamage(damage);
    //             Debug.Log("Đấm trúng Player!");
                
    //             // Tùy chọn: Tắt collider ngay sau khi trúng để không trừ máu 2 lần trong 1 cú đấm
    //             // GetComponent<Collider2D>().enabled = false; 
    //         }
    //     }
    // }
    //check va chạm khi tắt isTrigger
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            var playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            // Hoặc tìm ở cha nếu collider nằm ở con của Player
            if (playerHealth == null) playerHealth = collision.gameObject.GetComponentInParent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
                Debug.Log("Đấm trúng Player!");
                
                // Tùy chọn: Tắt collider ngay sau khi trúng để không trừ máu 2 lần trong 1 cú đấm
                // GetComponent<Collider2D>().enabled = false; 
            }
        }
    }
}