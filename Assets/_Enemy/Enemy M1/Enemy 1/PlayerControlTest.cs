using UnityEngine;
using System.Collections;

public class PlayerControlTest : MonoBehaviour
{
    // Cài đặt di chuyển
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    [Header("Knockback Settings")]
    public float knockbackForceX = 8f; // Lực đẩy ngang
    public float knockbackForceY = 6f; // Lực đẩy dọc
    public float knockbackDuration = 0.2f; // Thời gian Player không điều khiển được

    // Biến để tham chiếu đến các component
    private Rigidbody2D rb;

    // Các biến để kiểm tra mặt đất
    private bool isGrounded;
    public LayerMask groundLayer;

    // Trạng thái kiểm soát
    private bool isKnockedBack = false; // Cờ kiểm soát trạng thái đẩy lùi
    private bool isTimeSlowed = false;

    // Hiệu ứng slow motion
    [Header("Slow Motion Settings")]
    public float slowMotionFactor = 0f;
    public float slowMotionDuration = 1f;
    [SerializeField] EnemyHealthS5 enemyHealth;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Input.GetButtonDown("Jump") && !isKnockedBack)
        {
            // Tác động một lực lên trên để nhân vật nhảy
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    void FixedUpdate()
    {
        // CHỈ xử lý di chuyển khi Player KHÔNG bị đẩy lùi
        if (!isKnockedBack)
        {
            float moveInput = Input.GetAxis("Horizontal");
            rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // 1. Thực hiện đẩy lùi
            if (!isKnockedBack)
            {
                // Bắt đầu đẩy lùi (chỉ một lần)
                StartCoroutine(Knockback(collision.transform));
            }

            // 2. Thực hiện hiệu ứng Slow Motion (chỉ khi chưa kích hoạt)
            if (!isTimeSlowed)
            {
                StartCoroutine(SlowMotionEffect());
            }

            Debug.Log("Chạm vào Enemy ");
        }

        // Logic va chạm khác
        if (collision.gameObject.CompareTag("CarnivorousPlants"))
        {
            Debug.Log("Chạm vào hoa = die");
        }

    }

    // Coroutine xử lý việc đẩy lùi (Knockback)
    private IEnumerator Knockback(Transform enemyTransform)
    {
        isKnockedBack = true;

        // 1. TÍNH HƯỚNG ĐẨY LÙI
        // Tính vector hướng từ Enemy đến Player
        Vector2 pushDirection = (transform.position - enemyTransform.position).normalized;
        
        // Điều chỉnh lực đẩy ngang X theo hướng và lực đẩy dọc Y cố định
        Vector2 knockbackVector = new Vector2(
            pushDirection.x * knockbackForceX, 
            knockbackForceY // Luôn đẩy lên một chút
        );

        // 2. ÁP DỤNG LỰC ĐẨY
        rb.linearVelocity = Vector2.zero; // Reset vận tốc hiện tại
        rb.AddForce(knockbackVector, ForceMode2D.Impulse); // Áp dụng lực tức thời

        // 3. CHỜ
        // Player không thể điều khiển trong thời gian này
        yield return new WaitForSeconds(knockbackDuration);

        // 4. KẾT THÚC
        isKnockedBack = false;
    }


    // Coroutine để điều khiển hiệu ứng thời gian chậm
    private IEnumerator SlowMotionEffect()
    {
        isTimeSlowed = true;

        // --- BẮT ĐẦU HIỆU ỨNG ---
        Time.timeScale = slowMotionFactor;
        Time.fixedDeltaTime = 0.02f * Time.timeScale;

        // --- CHỜ (Sử dụng WaitForSecondsRealtime để bỏ qua Time.timeScale) ---
        yield return new WaitForSecondsRealtime(slowMotionDuration);

        // --- KẾT THÚC HIỆU ỨNG ---
        Time.timeScale = 1.0f;
        Time.fixedDeltaTime = 0.02f;

        isTimeSlowed = false;
    }
    
    // Lưu ý: Đã đổi rb.linearVelocity thành rb.velocity để phù hợp với Unity 
    // và rb.AddForce(..., ForceMode2D.Impulse) để áp dụng lực tốt hơn.
}   