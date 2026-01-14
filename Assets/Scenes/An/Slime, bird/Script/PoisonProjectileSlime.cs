using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PoisonProjectileSlime : MonoBehaviour
{
    [Header("Damage")]
    public string playerTag = "Player";
    public int damage = 10;
    public bool destroyOnHit = true;

    [Header("Physics")]
    public float gravityScale = 1.2f;

    [Header("Life")]
    public float lifeTime = 6f;

    [Header("SFX/VFX (optional)")]
    public AudioClip hitSfx;
    public GameObject hitVfx;

    private Rigidbody2D rb;
    private bool hasHit;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = gravityScale;

        if (lifeTime > 0f) Destroy(gameObject, lifeTime);
    }

    // Fallback: bắn theo hướng
    public void Launch(Vector2 dir)
    {
        float speed = 6f;
        rb.gravityScale = gravityScale;

#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = dir.normalized * speed;
#else
        rb.velocity = dir.normalized * speed;
#endif
    }

    // ✅ Dành cho bắn parabol: nhận vận tốc ban đầu
    public void LaunchVelocity(Vector2 v0)
    {
        rb.gravityScale = gravityScale;

#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = v0;
#else
        rb.velocity = v0;
#endif
    }

    // Nếu collider của đạn là Trigger
    private void OnTriggerEnter2D(Collider2D other)
    {
        TryHitPlayer(other);
    }

    // Nếu collider của đạn KHÔNG phải Trigger
    private void OnCollisionEnter2D(Collision2D col)
    {
        TryHitPlayer(col.collider);
    }

    private void TryHitPlayer(Collider2D other)
    {
        if (hasHit) return;
        if (!other.CompareTag(playerTag)) return;

        hasHit = true;

        // Gọi các hàm damage phổ biến trên Player (không lỗi nếu không có)
        other.SendMessageUpwards("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);
        other.SendMessageUpwards("Damage", damage, SendMessageOptions.DontRequireReceiver);
        other.SendMessageUpwards("Hurt", damage, SendMessageOptions.DontRequireReceiver);
        other.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);

        if (hitVfx != null)
            Instantiate(hitVfx, transform.position, Quaternion.identity);

        if (hitSfx != null)
            AudioSource.PlayClipAtPoint(hitSfx, transform.position);

        if (destroyOnHit)
            Destroy(gameObject);
    }
}
