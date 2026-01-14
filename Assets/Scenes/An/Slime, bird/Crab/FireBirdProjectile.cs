using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class FireBirdProjectile : MonoBehaviour
{
    [Header("Damage")]
    public string playerTag = "Player";
    public int damage = 10;
    public bool destroyOnHit = true;

    [Header("Life")]
    public float lifeTime = 5f;

    [Header("Optional")]
    public GameObject hitVfx;
    public AudioClip hitSfx;

    private Rigidbody2D rb;
    private bool hitOnce;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // Khuyên dùng: collider đạn là Trigger để đỡ kẹt tường
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;

        // Đạn bay thẳng -> tắt gravity
        rb.gravityScale = 0f;

        if (lifeTime > 0f) Destroy(gameObject, lifeTime);
    }

    public void Launch(Vector2 dir, float speed)
    {
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = dir.normalized * speed;
#else
        rb.velocity = dir.normalized * speed;
#endif
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hitOnce) return;

        if (!other.CompareTag(playerTag)) return;

        hitOnce = true;

        // Gọi các hàm damage phổ biến (để không phụ thuộc cứng vào PlayerHealth của bạn)
        other.SendMessageUpwards("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);
        other.SendMessageUpwards("Damage", damage, SendMessageOptions.DontRequireReceiver);
        other.SendMessageUpwards("Hurt", damage, SendMessageOptions.DontRequireReceiver);
        other.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver);

        if (hitVfx != null) Instantiate(hitVfx, transform.position, Quaternion.identity);
        if (hitSfx != null) AudioSource.PlayClipAtPoint(hitSfx, transform.position);

        if (destroyOnHit) Destroy(gameObject);
    }
}
