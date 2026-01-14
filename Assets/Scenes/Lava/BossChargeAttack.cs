using UnityEngine;

public class BossChargeAttack : MonoBehaviour
{
    public float chargeTime = 2f;        // Thời gian nạp lực
    public float dashSpeed = 10f;        // Tốc độ lao
    public float dashDuration = 1f;      // Thời gian lao
    public float detectionRange = 5f;    // Khoảng phát hiện player

    private Transform player;
    private Rigidbody2D rb;
    private bool isCharging = false;
    private bool isDashing = false;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        // Nếu player trong tầm và boss chưa tấn công
        if (distance < detectionRange && !isCharging && !isDashing)
        {
            StartCoroutine(ChargeAndDash());
        }
    }

    private System.Collections.IEnumerator ChargeAndDash()
    {
        isCharging = true;
        rb.linearVelocity = Vector2.zero;

        // 🔥 Giai đoạn nạp lực
        // Ở đây bạn có thể thêm animation “nạp lực” hoặc hiệu ứng rung người
        yield return new WaitForSeconds(chargeTime);

        // ✅ Giai đoạn lao tới player
        isCharging = false;
        isDashing = true;

        // Hướng tới player tại thời điểm bắt đầu lao
        Vector2 direction = (player.position - transform.position).normalized;

        float timer = 0f;
        while (timer < dashDuration)
        {
            rb.linearVelocity = direction * dashSpeed;
            timer += Time.deltaTime;
            yield return null;
        }

        // ⛔ Dừng lại sau khi lao xong
        rb.linearVelocity = Vector2.zero;
        isDashing = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Nếu boss đang ủi mà va vào tường hoặc player thì dừng lại
        if (isDashing)
        {
            rb.linearVelocity = Vector2.zero;
            isDashing = false;

            // Nếu player bị trúng => gây sát thương
            if (collision.collider.CompareTag("Player"))
            {
                Debug.Log("Player trúng đòn ủi!");
                // Gọi hàm trừ máu player ở đây
            }
        }
    }
}
