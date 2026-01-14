using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class LavaProjectile : MonoBehaviour
{
    [Header("Damage")]
    public int damage = 10;
    public string playerTag = "Player";

    [Header("Thời gian tồn tại")]
    public float lifeTime = 5f;

    [Header("Knockback (đẩy Player ra)")]
    public float knockbackPower = 8f;
    public float knockbackUp = 2f;

    [Header("VFX khi trúng")]
    [Tooltip("Prefab VFX nổ khi lava trúng Player.")]
    public GameObject hitVfxPrefab;

    [Tooltip("Thời gian tồn tại của VFX hit (giây).")]
    public float hitVfxLifetime = 0.8f;

    Collider2D _col;

    private void Awake()
    {
        _col = GetComponent<Collider2D>();
        _col.isTrigger = true;

        if (lifeTime > 0f)
            Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag))
            return;

        // Damage
        PlayerHealth health = other.GetComponent<PlayerHealth>();
        if (health == null)
            health = other.GetComponentInParent<PlayerHealth>();

        if (health != null)
        {
            health.TakeDamage(damage); // đổi tên hàm nếu bạn đang dùng tên khác
        }

        // Knockback
        Rigidbody2D rbPlayer = other.attachedRigidbody;
        if (rbPlayer == null)
            rbPlayer = other.GetComponentInParent<Rigidbody2D>();

        if (rbPlayer != null)
        {
            Vector2 dir = (rbPlayer.worldCenterOfMass - (Vector2)transform.position).normalized;
            if (dir.y < 0f) dir.y = 0f;

            Vector2 knock = new Vector2(dir.x * knockbackPower, knockbackUp);

            rbPlayer.linearVelocity = new Vector2(knock.x, 0f);
            rbPlayer.linearVelocity += new Vector2(0f, knock.y);
        }

        // VFX hit → TỰ HỦY SAU hitVfxLifetime GIÂY
        if (hitVfxPrefab != null)
        {
            GameObject fx = Instantiate(hitVfxPrefab, transform.position, Quaternion.identity);

            if (hitVfxLifetime > 0f)
                Destroy(fx, hitVfxLifetime);
        }

        // KHÔNG Destroy(gameObject); // viên lava vẫn tồn tại
    }
}
