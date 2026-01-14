using UnityEngine;

public class FallingRock : MonoBehaviour
{
    [Header("Cài đặt")]
    public float fallDelay = 0.5f;
    public float gravityScale = 3f;
    public GameObject rockShardPrefab; // prefab mảnh đá nhỏ
    public int shardCount = 6;         // số lượng mảnh vỡ
    public float shardForce = 5f;      // lực nổ khi vỡ
    public AudioClip breakSound;       // âm thanh vỡ (nếu có)

    private Rigidbody2D rb;
    private bool hasFallen = false;
    private bool hasBroken = false;
    public float damage = 3f;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f; // tắt gravity ban đầu
    }

    public void DropRock()
    {
        if (!hasFallen)
        {
            hasFallen = true;
            Invoke(nameof(EnableGravity), fallDelay);
        }
    }
   
    private void EnableGravity()
    {
        rb.gravityScale = gravityScale;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            // Gây damage tại đây
            PlayerHealth hp = collision.collider.GetComponent<PlayerHealth>();
            if (hp != null) hp.TakeDamage(damage);
        }

        if (collision.collider.CompareTag("Ground") || collision.collider.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
        if (!hasBroken && collision.relativeVelocity.magnitude > 3f) // va chạm đủ mạnh
        {
            hasBroken = true;
            BreakRock();
        }

    }

    void BreakRock()
    {
        // Hiển thị âm thanh (nếu có)
        if (breakSound)
        {
            AudioSource.PlayClipAtPoint(breakSound, transform.position);
        }

        // Tạo các mảnh vỡ
        for (int i = 0; i < shardCount; i++)
        {
            GameObject shard = Instantiate(rockShardPrefab, transform.position, Quaternion.identity);

            Rigidbody2D shardRb = shard.GetComponent<Rigidbody2D>();
            if (shardRb != null)
            {
                // Thêm lực nổ ngẫu nhiên
                Vector2 randomDir = new Vector2(Random.Range(-1f, 1f), Random.Range(0.2f, 1f)).normalized;
                shardRb.AddForce(randomDir * shardForce, ForceMode2D.Impulse);
                shardRb.AddTorque(Random.Range(-3f, 3f), ForceMode2D.Impulse);
            }

            Destroy(shard, 2f); // xoá mảnh vỡ sau 2 giây
        }

        // Xoá cục đá chính
        Destroy(gameObject);
    }
}
