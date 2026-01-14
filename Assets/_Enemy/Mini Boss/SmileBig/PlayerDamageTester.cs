using UnityEngine;

// Gắn script này lên Player
[RequireComponent(typeof(Rigidbody2D))] // Đảm bảo Player có Rigidbody2D
[RequireComponent(typeof(Collider2D))]  // Đảm bảo Player có Collider2D
public class PlayerDamageTester : MonoBehaviour
{
    [Tooltip("Lượng sát thương Player gây ra khi va chạm")]
    [SerializeField] private int collisionDamage = 25;
    
    // Đảm bảo Player có Tag là "Player"
    private void Start()
    {
        if (!gameObject.CompareTag("Player"))
        {
            Debug.LogWarning("Player nên có Tag là 'Player' để AI nhận diện!");
        }
    }

    /// <summary>
    /// Hàm này được gọi khi Collider này va chạm vật lý
    /// với một Collider khác
    /// </summary>
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Kiểm tra xem vật va chạm có script EnemyHealth không
        EnemyHealth enemyHealth = collision.gameObject.GetComponent<EnemyHealth>();
        
        if (enemyHealth != null)
        {
            // Nếu có, gây sát thương cho nó
            Debug.Log("Player va chạm và gây sát thương cho " + collision.gameObject.name);
            enemyHealth.TakeDamage(collisionDamage, gameObject);
        }
    }
}