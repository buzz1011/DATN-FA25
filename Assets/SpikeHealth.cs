using UnityEngine;

public class SpikeHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 2;
    private int currentHealth;
    private bool isDead = false;

    [Header("VFX & Feedback")]
    public SpikeHitFlash hitFlash; // Script chớp trắng

    [Header("Death Settings")]
    public Animator anim;
    public string deathTrigger = "Die";
    public float destroyDelay = 1.0f;

    void Start()
    {
        currentHealth = maxHealth;

        if (!anim)
            anim = GetComponent<Animator>();

        if (!hitFlash)
            hitFlash = GetComponent<SpikeHitFlash>();
    }

    public void TakeHit(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;

        // ✅ Gọi chớp trắng khi bị đánh
        if (hitFlash)
            hitFlash.Flash();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        // ✅ Tắt AI & Collider
        SpikePatrol ai = GetComponent<SpikePatrol>();
        if (ai) ai.enabled = false;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb) rb.linearVelocity = Vector2.zero;

        Collider2D col = GetComponent<Collider2D>();
        if (col) col.enabled = false;

        // ✅ Animation chết
        if (anim)
            anim.SetTrigger(deathTrigger);

        // ✅ Xoá enemy sau animation
        Destroy(gameObject, destroyDelay);
    }
}
