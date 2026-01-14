using UnityEngine;
using System.Collections;
using System.Collections.Generic; // Cần thư viện này để dùng List (nếu cần)

public class FallingRockLava : MonoBehaviour
{
    [Header("Cài đặt Sát Thương (NEW)")]
    public int damage = 1; // Sát thương của đá
    public float explosionRadius = 1.5f; // Bán kính nổ (AoE)

    [Header("Cài đặt va chạm")]
    [Tooltip("Kéo thả Layer Đất vào đây")]
    public LayerMask groundLayer; 

    [Tooltip("Tên Tag của Player")]
    public string playerTag = "Player";

    [Header("Cài đặt hiệu ứng (VFX)")]
    [Tooltip("Kéo Prefab hiệu ứng nổ vào đây")]
    public GameObject explosionVfxPrefab;

    [Tooltip("Thời gian chờ hủy sau khi chạm đất")]
    public float groundHitDelay = 0.2f;

    // --- CÁC BIẾN TRẠNG THÁI ---
    private bool hasExploded = false;     // Đã chạm cái gì đó chưa?
    private bool hasDealtDamage = false;  // Đã trừ máu chưa? (Khóa damage)
    
    private Rigidbody2D rb;
    private Collider2D col;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        
        if (rb != null && rb.gravityScale == 0)
        {
            rb.gravityScale = 1f;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (hasExploded) return; 

        // 1. Nếu đá rơi trúng đầu Player -> Nổ ngay lập tức
        if (collision.gameObject.CompareTag(playerTag))
        {
            ExplodeImmediately();
        }
        // 2. Nếu đá rơi xuống Đất -> Chờ xíu rồi nổ (gây damage lan)
        else if (((1 << collision.gameObject.layer) & groundLayer) != 0)
        {
            StartCoroutine(ExplodeWithDelay(groundHitDelay));
        }
    }

    private void ExplodeImmediately()
    {
        hasExploded = true;
        
        // Gọi hàm gây damage theo kiểu "Crab Logic"
        CheckExplosionDamage();
        
        SpawnVFX();
        Destroy(gameObject);
    }

    private IEnumerator ExplodeWithDelay(float delay)
    {
        hasExploded = true;

        // Dừng vật lý để đá nằm im trên đất
        if (rb != null) 
        {
            rb.linearVelocity = Vector2.zero; 
            rb.isKinematic = true;  
        }
        if (col != null) col.enabled = false;   

        // Chờ 0.2s (để người chơi kịp nhìn thấy hoặc kịp chạy nếu ở rìa)
        yield return new WaitForSeconds(delay);

        // Nổ và gây damage
        CheckExplosionDamage();
        
        SpawnVFX();
        Destroy(gameObject);
    }

    // --- LOGIC GÂY DAMAGE (GIỐNG BABY CRAB) ---
    // Hàm này dùng OverlapCircle để quét, đảm bảo trúng và không bị duplicate damage
    private void CheckExplosionDamage()
    {
        // 1. Kiểm tra khóa: Nếu đã gây damage rồi thì thôi
        if (hasDealtDamage) return;

        // 2. Quét vùng nổ
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius);

        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag(playerTag))
            {
                // Tìm script máu (Tìm cả ở cha cho chắc ăn)
                var playerHealth = hit.GetComponent<PlayerHealth>();
                if (playerHealth == null) playerHealth = hit.GetComponentInParent<PlayerHealth>();

                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(damage);
                    Debug.Log("Đá nổ trúng Player!");

                    // 3. KHÓA LẠI NGAY LẬP TỨC
                    hasDealtDamage = true; 
                    return; 
                }
            }
        }
    }

    private void SpawnVFX()
    {
        if (explosionVfxPrefab != null)
        {
            Instantiate(explosionVfxPrefab, transform.position, Quaternion.identity);
        }
    }

    // Vẽ vòng tròn nổ để dễ chỉnh bán kính trong Editor
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}