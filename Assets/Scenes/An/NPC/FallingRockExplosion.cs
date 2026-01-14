using UnityEngine;
using System.Collections;

public class FallingRockExplosion : MonoBehaviour
{
    [Header("Cài đặt va chạm")]
    [Tooltip("Kéo thả Layer Đất vào đây")]
    public LayerMask groundLayer; // Chọn Layer đất trong Inspector

    [Tooltip("Tên Tag của Player")]
    public string playerTag = "Player";

    [Header("Sát thương lên Player")]
    [Tooltip("Sát thương khi đá rơi trúng Player")]
    public int damageToPlayer = 30;

    [Header("Cài đặt hiệu ứng (VFX)")]
    [Tooltip("Kéo Prefab hiệu ứng nổ vào đây")]
    public GameObject explosionVfxPrefab;

    [Tooltip("Điểm spawn VFX (nếu trống sẽ dùng vị trí của viên đá)")]
    public Transform explosionPoint;

    [Tooltip("Thời gian chờ hủy sau khi chạm đất")]
    public float groundHitDelay = 0.2f;

    private bool hasExploded = false; // Biến cờ để tránh nổ nhiều lần
    private Rigidbody2D rb;
    private Collider2D col;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();

        // Đảm bảo đá có trọng lực để rơi
        if (rb != null && rb.gravityScale == 0)
        {
            rb.gravityScale = 1f;
        }
    }

    // Sử dụng OnCollisionEnter2D khi đá là vật thể rắn (không phải Trigger)
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (hasExploded) return; // Nếu đã nổ rồi thì bỏ qua

        GameObject other = collision.gameObject;

        // 1. Kiểm tra nếu chạm Player (dựa theo Tag)
        if (other.CompareTag(playerTag))
        {
            // TÌM PlayerHealth trên Player (hoặc cha của nó)
            var health = other.GetComponent<PlayerHealth>();
            if (health == null)
                health = other.GetComponentInParent<PlayerHealth>();

            if (health != null && damageToPlayer > 0)
            {
                health.TakeDamage(damageToPlayer);
            }

            ExplodeImmediately();
        }
        // 2. Kiểm tra nếu chạm Đất (dựa theo LayerMask)
        else if (((1 << other.layer) & groundLayer) != 0)
        {
            StartCoroutine(ExplodeWithDelay(groundHitDelay));
        }
    }

    // Hàm xử lý nổ ngay lập tức (cho Player)
    private void ExplodeImmediately()
    {
        hasExploded = true;
        SpawnVFX();
        Destroy(gameObject);
    }

    // Coroutine xử lý nổ có độ trễ (cho Đất)
    private IEnumerator ExplodeWithDelay(float delay)
    {
        hasExploded = true;

        // Tùy chọn: Tắt vật lý và collider ngay khi chạm đất để nó không lăn lung tung trong 0.2s chờ đợi
        if (rb != null) rb.linearVelocity = Vector2.zero; // Nếu Unity cũ thì đổi thành rb.velocity = Vector2.zero;
        if (rb != null) rb.isKinematic = true;
        if (col != null) col.enabled = false;

        // Chờ delay giây
        yield return new WaitForSeconds(delay);

        // Sau khi chờ xong thì nổ
        SpawnVFX();
        Destroy(gameObject);
    }

    // Hàm sinh ra hiệu ứng nổ
    private void SpawnVFX()
    {
        if (explosionVfxPrefab != null)
        {
            // Nếu có gán explosionPoint → spawn tại đó, còn không thì dùng vị trí viên đá
            Vector3 spawnPos = explosionPoint != null ? explosionPoint.position : transform.position;
            Instantiate(explosionVfxPrefab, spawnPos, Quaternion.identity);
        }
    }
}
