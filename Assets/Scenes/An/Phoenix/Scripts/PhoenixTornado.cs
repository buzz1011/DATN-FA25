using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PhoenixTornado : MonoBehaviour
{
    [Header("Fall & Move")]
    public float fallSpeed = 10f;        // tốc độ rơi xuống
    public float moveSpeed = 5f;         // tốc độ chạy ngang sau khi chạm đất
    public float groundCheckRadius = 0.1f;
    public LayerMask groundMask;         // layer mặt đất

    [Header("Lifetime")]
    public float lifeTime = 6f;          // tự hủy sau X giây

    private Rigidbody2D rb;
    private bool grounded = false;
    private int moveDir = -1;             // 1 = phải, -1 = trái

    // Boss sẽ gọi để set hướng di chuyển
    public void Initialize(int direction)
{
    // 1 = qua phải, -1 = qua trái
    moveDir = (direction >= 0) ? 1 : -1;

    // Lốc xoáy tròn nên không cần flip scale, để nguyên cũng được.
    // Nếu sau này muốn lật VFX theo hướng thì thêm phần scale ở đây.
}


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        // Không dùng gravity, tự set velocity
        rb.gravityScale = 0f;

        if (lifeTime > 0)
        {
            Destroy(gameObject, lifeTime);
        }
    }

    private void FixedUpdate()
    {
        if (!grounded)
        {
            // Rơi xuống
            rb.linearVelocity = new Vector2(0f, -fallSpeed);

            // Kiểm tra đất ngay dưới chân
            Vector2 checkPos = rb.position + Vector2.down * 0.1f;
            Collider2D hit = Physics2D.OverlapCircle(checkPos, groundCheckRadius, groundMask);
            if (hit != null)
            {
                grounded = true;
                rb.linearVelocity = new Vector2(moveDir * moveSpeed, 0f);
            }
        }
        else
        {
            // Khi đã chạm đất thì chỉ chạy ngang
            rb.linearVelocity = new Vector2(moveDir * moveSpeed, 0f);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (rb == null) return;

        Gizmos.color = Color.cyan;
        Vector3 pos = rb.position;
        Gizmos.DrawWireSphere(pos + Vector3.down * 0.1f, groundCheckRadius);
    }
}
