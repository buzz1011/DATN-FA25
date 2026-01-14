using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class DragonBombProjectile : MonoBehaviour
{
    [Header("Damage")]
    public int damage = 10;
    public string playerTag = "Player";

    [Header("Ground Detect")]
    public LayerMask groundLayers;      // gán layer Ground trong Inspector

    [Header("Movement")]
    public float fallSpeed = 8f;        // nếu muốn tự điều khiển rơi
    public float lifeTime = 5f;         // tự hủy nếu không chạm gì

    [Header("Explosion FX")]
    public GameObject explosionVfx;
    public float explosionVfxLife = 1f;

    private Rigidbody2D _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        // Cho chắc: tắt gravity gốc, tự set vận tốc rơi
        _rb.gravityScale = 0f;
        _rb.linearVelocity = Vector2.down * fallSpeed;

        // Tự hủy sau lifeTime giây nếu không va chạm
        if (lifeTime > 0f)
            Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Nếu trúng Player
        if (other.CompareTag(playerTag))
        {
            var health = other.GetComponent<PlayerHealth>();
            if (health == null)
                health = other.GetComponentInParent<PlayerHealth>();

            if (health != null)
            {
                // Tùy theo hàm của bạn, có thể là TakeDamage / TakeDame
                health.TakeDamage(damage);
            }

            Explode();
            return;
        }

        // Nếu trúng Ground
        if (IsInLayerMask(other.gameObject.layer, groundLayers))
        {
            Explode();
        }
    }

    private bool IsInLayerMask(int layer, LayerMask mask)
    {
        return (mask.value & (1 << layer)) != 0;
    }

    private void Explode()
    {
        if (explosionVfx != null)
        {
            var fx = Instantiate(explosionVfx, transform.position, Quaternion.identity);
            Destroy(fx, explosionVfxLife);
        }

        Destroy(gameObject);
    }
}
