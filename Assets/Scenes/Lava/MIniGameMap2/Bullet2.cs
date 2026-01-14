using UnityEngine;

public class Bullet2 : MonoBehaviour
{
    [Header("Stats")]
    public float damage = 10f;
    public float lifeTime = 5f;
    public float speed = 10f;   // tốc độ đạn

    [Header("Effect")]
    public GameObject hitEffect;

    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Bắn theo hướng transform.right (local right)
        rb.linearVelocity = transform.right * speed;

        // Auto destroy
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // ---- 1. trúng player ----
        if (collision.CompareTag("Player"))
        {
            PlayerHealth player = collision.GetComponent<PlayerHealth>();
            if (player != null)
            {
                player.TakeDamage(damage);
            }

            SpawnEffect();
            Destroy(gameObject);
        }

        // ---- 2. trúng tường ----
        if (collision.CompareTag("Ground"))
        {
            SpawnEffect();
            Destroy(gameObject);
        }
    }

    void SpawnEffect()
    {
        if (hitEffect != null)
        {
            GameObject fx = Instantiate(hitEffect, transform.position, Quaternion.identity);
            Destroy(fx, 2f);
        }
    }
}
