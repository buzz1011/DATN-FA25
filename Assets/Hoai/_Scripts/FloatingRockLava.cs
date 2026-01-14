using UnityEngine;

public class FloatingRockLava : MonoBehaviour
{
    [Header("Cài đặt Bay lơ lửng")]
    [Tooltip("Tốc độ nhấp nhô")]
    public float floatSpeed = 2f;
    [Tooltip("Biên độ nhấp nhô (độ cao lên xuống)")]
    public float floatAmplitude = 0.5f;
    [Tooltip("Có tự động xoay nhẹ không?")]
    public bool enableRotation = true;
    public float rotationSpeed = 30f;

    [Header("Cài đặt Sát Thương")]
    public int damage = 1;              // Sát thương
    public float explosionRadius = 1.5f; // Bán kính nổ (gây dame)

    [Header("Cài đặt Phát hiện Player (Tự nổ khi lại gần)")]
    [Tooltip("Có tự nổ khi Player đi vào vùng không?")]
    public bool autoExplodeOnPlayerNear = true;
    [Tooltip("Bán kính phát hiện Player để kích nổ")]
    private float detectRadius = 1.7f;

    [Header("Cài đặt Va chạm")]
    [Tooltip("Kéo Prefab hiệu ứng nổ vào đây")]
    public GameObject explosionVfxPrefab;
    [Tooltip("Tag của Player để nhận diện (Va chạm gây sát thương)")]
    public string targetTag = "Player";
    [Tooltip("Tên Layer của Player/Vũ khí (Va chạm chỉ nổ, không sát thương)")]
    public string targetLayer = "Player";

    private Vector3 startPos;
    private float randomOffset;
    private bool hasDealtDamage = false; // khóa damage để không trừ 2 lần

    void Start()
    {
        startPos = transform.position;
        randomOffset = Random.Range(0f, Mathf.PI * 2);
    }

    void Update()
    {
        // 1. Bay lơ lửng
        float newY = startPos.y + Mathf.Sin(Time.time * floatSpeed + randomOffset) * floatAmplitude;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);

        // 2. Xoay nếu bật
        if (enableRotation)
        {
            transform.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime);
        }

        // 3. Tự kiểm tra vùng phát hiện → nổ
        if (autoExplodeOnPlayerNear && !hasDealtDamage)
        {
            AutoDetectAndExplode();
        }
    }

    // --- PHÁT HIỆN PLAYER TRONG VÙNG detectRadius, TỰ NỔ ---
    void AutoDetectAndExplode()
    {
        // Quét tất cả collider trong bán kính phát hiện
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, detectRadius);
        foreach (var hit in hits)
        {
            if (hit.CompareTag(targetTag))
            {
                // Player đã vào vùng → nổ, có gây sát thương (dealDamage = true)
                ExplodeAndDisappear(true);
                return;
            }
        }
    }

    // --- XỬ LÝ VA CHẠM (BACKUP: nếu player/vũ khí chạm vẫn nổ như cũ) ---
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(targetTag))
        {
            ExplodeAndDisappear(true); // Gây sát thương
        }
        else if (other.gameObject.layer == LayerMask.NameToLayer(targetLayer))
        {
            ExplodeAndDisappear(false); // Chỉ nổ, không sát thương
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(targetTag))
        {
            ExplodeAndDisappear(true);
        }
        else if (collision.gameObject.layer == LayerMask.NameToLayer(targetLayer))
        {
            ExplodeAndDisappear(false);
        }
    }

    // --- HÀM KÍCH HOẠT NỔ ---
    void ExplodeAndDisappear(bool dealDamage)
    {
        // 1. Gây sát thương (Quét vùng nổ) - Chỉ chạy nếu dealDamage == true
        if (dealDamage)
        {
            CheckExplosionDamage();
        }

        // 2. Tạo hiệu ứng nổ
        if (explosionVfxPrefab != null)
        {
            Instantiate(explosionVfxPrefab, transform.position, Quaternion.identity);
        }
        else
        {
            Debug.LogWarning("Chưa gán Prefab nổ vào script FloatingRockLava!");
        }

        // 3. Hủy viên đá
        Destroy(gameObject);
    }

    // --- LOGIC QUÉT DAMAGE ---
    void CheckExplosionDamage()
    {
        if (hasDealtDamage) return;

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
                    Debug.Log("Đá bay nổ trúng Player!");
                    hasDealtDamage = true;
                    return;
                }
            }
        }
    }

    // Vẽ vòng tròn vùng nổ + vùng phát hiện trong Editor
    void OnDrawGizmosSelected()
    {
        // Vùng nổ (gây dame)
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);

        // Vùng phát hiện (kích nổ)
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRadius);
    }
}
