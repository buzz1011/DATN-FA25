using UnityEngine;

public class EnemyHealth1 : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;

    private Animator anim;
    private Rigidbody2D rb;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log(name + " đã chết!");

        // Play animation chết
        if (anim != null)
            anim.SetTrigger("Die");

        // Dừng mọi chuyển động vật lý
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;

            // Chuyển về Kinematic hoặc tắt mô phỏng để nó đứng yên
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.simulated = false;
        }

        // Tắt collider để không bị va chạm/được đánh tiếp
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
            col.enabled = false;

        // 🔥 Tắt script điều khiển di chuyển nếu có (EnemyControl2)
        var moveScript = GetComponent<EnemyControl2>();
        if (moveScript != null)
            moveScript.enabled = false;

        // Nếu còn script khác bạn muốn tắt, có thể tắt ở đây tương tự:
        // var other = GetComponent<SomeOtherScript>(); if (other) other.enabled = false;
        var qr = GetComponent<QuestEnemyKillReport>();
        if (qr != null)
        qr.ReportKilled();

        Destroy(gameObject, 2f);
    }

    public float GetCurrentHealth()
    {
        return currentHealth;
    }
}
