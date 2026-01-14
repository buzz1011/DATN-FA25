using UnityEngine;

public class FallingBomb : MonoBehaviour
{
    [Header("Cài đặt Sát Thương")]
    public int damage = 1;
    public float explosionRadius = 2f; // Bán kính nổ

    [Header("Cài đặt Va chạm")]
    public LayerMask explodeOnLayers; // Chọn Layer: Ground, Player
    public GameObject explosionVfx;   // Prefab hiệu ứng nổ

    private bool hasExploded = false;
    private bool hasDealtDamage = false;

    // Tự hủy nếu rơi xuống vực sâu quá lâu
    void Start()
    {
        Destroy(gameObject, 5f);
    }

    // Dùng OnCollisionEnter2D nếu bom là vật rắn, hoặc OnTriggerEnter2D nếu là trigger
    // Ở đây dùng OnTriggerEnter2D cho nhạy và dễ xuyên qua các vật thể phụ
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasExploded) return;

        // Kiểm tra xem vật va chạm có nằm trong LayerMask được chọn không
        // (Ví dụ: Chạm Đất hoặc chạm Player đều nổ)
        if (((1 << other.gameObject.layer) & explodeOnLayers) != 0 || other.CompareTag("Player"))
        {
            Explode();
        }
    }

    void Explode()
    {
        hasExploded = true;

        // 1. Tạo hiệu ứng
        if (explosionVfx != null)
        {
            Instantiate(explosionVfx, transform.position, Quaternion.identity);
        }

        // 2. Gây sát thương (Quét vùng nổ)
        CheckExplosionDamage();

        // 3. Xóa bom
        Destroy(gameObject);
    }

    void CheckExplosionDamage()
    {
        if (hasDealtDamage) return;

        // Quét tất cả trong vùng nổ
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius);

        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                var playerHealth = hit.GetComponent<PlayerHealth>();
                if (playerHealth == null) playerHealth = hit.GetComponentInParent<PlayerHealth>();

                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(damage);
                    hasDealtDamage = true;
                    return; // Trừ 1 lần rồi thoát ngay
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