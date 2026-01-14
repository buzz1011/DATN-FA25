using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class CannonBullet : MonoBehaviour
{
    [Header("Movement Settings")]
    public float flySpeed = 10f;       // Tốc độ bay thẳng
    public float waveFrequency = 5f;   // Độ nhấp nhô
    public float waveAmplitude = 2f;   // Độ rộng sóng
    public float maxLifetime = 5f;     // Thời gian tự hủy

    [Header("Explosion & Damage")]
    public int damage = 1;             // Sát thương
    public float explosionRadius = 1.5f; // Bán kính nổ
    public GameObject explosionVfxPrefab; 
    public LayerMask obstacleLayer;    // Layer Tường/Đất để đạn nổ khi va chạm
    public string targetTag = "Player";

    private Rigidbody2D rb;
    private float startTime;
    private bool hasExploded = false; 
    private bool hasDealtDamage = false; // Biến khóa damage (chống trừ 2 lần)

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0; // Đạn bay thẳng, không rơi
        startTime = Time.time;
        Destroy(gameObject, maxLifetime);
    }

    void FixedUpdate()
    {
        if (hasExploded) return;

        // --- LOGIC BAY UỐN LƯỢN ---
        float timeAlive = Time.time - startTime;

        // Vận tốc bay thẳng (theo hướng nòng súng)
        Vector2 forwardVelocity = transform.right * flySpeed;

        // Vận tốc dao động (vuông góc với hướng bay)
        float wave = Mathf.Sin(timeAlive * waveFrequency) * waveAmplitude;
        Vector2 perpendicularVelocity = transform.up * wave;

        // Tổng hợp lực
        rb.linearVelocity = forwardVelocity + perpendicularVelocity;
    }

    // Xử lý va chạm
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasExploded || other.CompareTag("Enemy")) return; // Bỏ qua đồng đội

        // Nếu chạm Player hoặc Tường/Đất -> Nổ
        if (other.CompareTag(targetTag) || (obstacleLayer.value & (1 << other.gameObject.layer)) > 0)
        {
            Explode();
        }
    }

    void Explode()
    {
        hasExploded = true;
        rb.linearVelocity = Vector2.zero; // Dừng bay

        // 1. Gây sát thương vùng nổ (Logic chuẩn giống Crab/Rock)
        CheckExplosionDamage();

        // 2. VFX
        if (explosionVfxPrefab != null)
        {
            Instantiate(explosionVfxPrefab, transform.position, Quaternion.identity);
        }

        // 3. Xóa đạn
        Destroy(gameObject);
    }

    // Hàm quét damage an toàn
    void CheckExplosionDamage()
    {
        if (hasDealtDamage) return; // Đã trừ rồi thì thôi

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius);

        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag(targetTag))
            {
                var playerHealth = hit.GetComponent<PlayerHealth>();
                if (playerHealth == null) playerHealth = hit.GetComponentInParent<PlayerHealth>();

                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(damage);
                    Debug.Log("Đạn pháo nổ trúng Player!");
                    
                    hasDealtDamage = true; // Khóa lại ngay lập tức
                    return;
                }
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}