using UnityEngine;
using UnityEngine.Events;

public class SlimeBigHealth : MonoBehaviour
{
    [Tooltip("Lượng máu tối đa")]
    [SerializeField] private int maxHealth = 100;

    [Tooltip("Script AI của enemy để thông báo sự kiện")]
    [SerializeField] private StationaryEnemyAI enemyAI;

    [SerializeField] private int currentHealth;
    private bool isDead = false;

    // Event này có thể dùng để kích hoạt các hiệu ứng khác khi bị đánh trúng (ví dụ: nháy đỏ)
    public UnityEvent OnHit;

    void Start()
    {
        currentHealth = maxHealth;
        
        // Tự động tìm script AI nếu chưa gán
        if (enemyAI == null)
        {
            enemyAI = GetComponent<StationaryEnemyAI>();
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return; // Không nhận thêm sát thương nếu đã chết

        currentHealth -= damage;
        OnHit.Invoke(); // Kích hoạt event bị đánh

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
        else
        {
            // Chỉ thông báo cho AI là bị "Hit" nếu chưa chết
            // Đây cũng là nơi kích hoạt AI lần đầu!
            enemyAI.HandleHit();
        }
        Debug.Log(gameObject.name + " nhận " + damage + " sát thương. Máu còn: " + currentHealth);
    }

    private void Die()
    {
        isDead = true;
        Debug.Log(gameObject.name + " đã chết.");
        
        // Thông báo cho script AI để nó xử lý hiệu ứng chết và spawn quái
        enemyAI.HandleDeath();
    }
}
