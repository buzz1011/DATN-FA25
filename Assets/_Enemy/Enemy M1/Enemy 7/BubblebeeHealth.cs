using UnityEngine;

// Yêu cầu đối tượng phải có các component này để hoạt động
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(BubblebeeBehavior))] // Script AI của quái
public class BubblebeeHealth : MonoBehaviour
{
    [Header("Thiết lập Máu")]
    [Tooltip("Lượng máu tối đa")]
    [SerializeField] private int maxHealth = 100;

    [Header("Thiết lập Cái chết")]
    [Tooltip("Prefab hiệu ứng nổ/tan biến khi chết")]
    public GameObject deathEffectPrefab;
    [Tooltip("Thời gian chờ (giây) trước khi hủy GameObject (để rơi & animation chạy xong)")]
    public float destroyDelay = 3f; // Đã tăng lên 3s để chờ rơi

    // Biến nội bộ
    [SerializeField] private int currentHealth;
    private bool isDead = false;

    // Cache (lưu trữ) các component
    private Animator anim;
    private Rigidbody2D rb;
    private BubblebeeBehavior aiScript;
    private Collider2D[] allColliders; // Mảng chứa TẤT CẢ collider (vật lý + trigger)

    // Animator Hashes
    private int dieHash;

    void Start()
    {
        currentHealth = maxHealth;

        // Lấy và lưu trữ các component
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
        aiScript = GetComponent<BubblebeeBehavior>();
        allColliders = GetComponents<Collider2D>(); // Lấy tất cả collider trên quái

        // Lấy Hash ID từ Animator
        dieHash = Animator.StringToHash("Die");
    }

    public void TakeDamage(int damage)
    {
        // 1. Cờ (flag) để đảm bảo không nhận thêm sát thương khi đã chết
        if (isDead)
        {
            return;
        }

        // 2. Trừ máu
        currentHealth -= damage;
        
        // Dùng Debug để xem máu bị trừ trong Console
        Debug.Log("Quái nhận sát thương! Máu còn lại: " + currentHealth);

        // 3. Kiểm tra xem đã chết chưa
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }

    }

    private void Die()
    {
        // Đặt cờ để hàm này chỉ chạy 1 LẦN
        isDead = true;

        Debug.Log("Quái đã chết!");

        // 1. Kích hoạt animation "Die"
        if (anim != null)
        {
            anim.SetTrigger(dieHash);
        }

        // 2. Vô hiệu hóa script AI (để nó ngừng suy nghĩ)
        if (aiScript != null)
        {
            aiScript.enabled = false;
        }

        // 3. Vô hiệu hóa CÁC COLLIDER "TRIGGER" (như vòng phát hiện)
        //    NHƯNG GIỮ LẠI collider vật lý (để va chạm với đất)
        foreach (Collider2D col in allColliders)
        {
            if (col.isTrigger)
            {
                col.enabled = false; // Tắt vòng phát hiện, v.v.
            }
        }

        // 4. BẬT TRỌNG LỰC ĐỂ RƠI XUỐNG
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero; // Xóa vận tốc bay ngang
            rb.isKinematic = false; // Đảm bảo nó bị tác động bởi vật lý

            // Đây là chìa khóa: Đặt trọng lực về 1 (hoặc 2, 3... tùy bạn)
            rb.gravityScale = 1.5f;
        }

        // 5. (Bonus) Tạo hiệu ứng nổ/chết
        if (deathEffectPrefab != null)
        {
            Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);
        }

        // 6. Hủy đối tượng quái sau 1 khoảng thời gian
        Destroy(gameObject, destroyDelay);
    }
 
    // private void OnCollisionEnter2D(Collision2D collision)
    // {
    //     // 1. Kiểm tra xem có va chạm với "Player" không
    //     if (collision.gameObject.CompareTag("Player"))
    //     {
    //         // 2. Tự gây 10 sát thương cho chính mình
    //         Debug.Log("VA CHẠM VẬT LÝ VỚI PLAYER!"); // Thêm Debug.Log để test
    //         TakeDamage(10);
    //     }
    // }
    
}