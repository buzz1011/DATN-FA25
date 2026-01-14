

using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class DamageDealer : MonoBehaviour
{
    [Header("Damage Settings")]
    public int damage = 1;          // Mức sát thương mỗi lần va chạm
    public bool destroyOnHit = true; // Tự hủy hitbox sau khi gây damage (đạn, tia laser…)

    private void OnTriggerEnter2D(Collider2D col)
    {
        // Kiểm tra xem object bị hit có HealthSystem hay không
        PlayerHealth targetHealth = col.GetComponent<PlayerHealth>();

        // Kiểm tra đúng đối tượng mục tiêu dự định (tag "Enemy")
        // Có thể mở rộng để tấn công Player, Boss hoặc Object cụ thể
        if (targetHealth != null && col.CompareTag("Player"))
        {
            // Truyền damage và "gameObject" này làm thông tin attacker
            targetHealth.TakeDamage(damage);

            // // Nếu object tấn công chỉ dùng được 1 lần → tự hủy
            // if (destroyOnHit)
            // {
            //     Destroy(gameObject);
            // }
        }
    }
}
