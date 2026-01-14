using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class SpikeProjectile : MonoBehaviour
{
    [Header("Owner / Damage")]
    public GameObject owner;
    public GameObject explosionFX;
    public int damage = 1;
    public float destroyDelay = 0.05f;

    [Header("Move Settings")]
    public float moveSpeed = 10f;   // 🔥 TỐC ĐỘ ĐẠN → muốn bay nhanh hơn thì tăng số này
    public string playerTag = "Player";

    private Rigidbody2D rb;
    private Transform target;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        // Tìm player theo Tag
        GameObject playerObj = GameObject.FindGameObjectWithTag(playerTag);
        if (playerObj != null)
        {
            target = playerObj.transform;

            // Hướng từ đạn tới player
            Vector2 dir = ((Vector2)target.position - rb.position).normalized;

            // Gán vận tốc cho đạn
            rb.linearVelocity = dir * moveSpeed;
        }
        else
        {
            // Nếu không tìm thấy player thì cho nó bay thẳng theo hướng local right
            rb.linearVelocity = transform.right * moveSpeed;
        }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject == owner) return; // tránh tự bắn mình

        if (col.CompareTag("Player"))
        {
            var health = col.GetComponent<PlayerHealth>();
            if (health)
                health.TakeDamage(damage);

            Explode();
        }

        // va chạm ground
        if (col.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Explode();
        }
    }

    void Explode()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col) col.enabled = false;

        if (explosionFX)
        {
            GameObject fx = Instantiate(explosionFX, transform.position, Quaternion.identity);
            Destroy(fx, 1.5f);
        }

        Destroy(gameObject, destroyDelay);
    }
}
