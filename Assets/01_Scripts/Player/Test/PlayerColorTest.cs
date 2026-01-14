using UnityEngine;
using System.Collections;

public class PlayerColorTest : MonoBehaviour
{
[Header("Flash Settings")]
    public Color flashColor = Color.white;
    public float flashDuration = 0.1f;
    public int flashCount = 3;

    [Header("Knockback Settings")]
    public float knockbackForce = 8f;
    public Vector2 knockbackDirection = new Vector2(-1f, 0.5f);

    [Header("Invincibility")]
    public float invincibleTime = 0.8f;

    private Rigidbody2D rb;
    private SpriteRenderer[] renderers;
    private Color[] originalColors;
    private bool isFlashing = false;
    private bool isInvincible = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Lấy tất cả sprite renderers kể cả bị disable
        renderers = GetComponentsInChildren<SpriteRenderer>(includeInactive: true);
        originalColors = new Color[renderers.Length];

        for (int i = 0; i < renderers.Length; i++)
            originalColors[i] = renderers[i].color;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T) && !isFlashing)
        {
            StartCoroutine(HitReaction());
        }
    }

    IEnumerator HitReaction()
    {
        if (isInvincible) yield break;

        isInvincible = true;

        // Bắt đầu flash và knockback song song
        StartCoroutine(FlashEffect());
        Knockback();

        yield return new WaitForSeconds(invincibleTime);

        isInvincible = false;
    }

    void Knockback()
    {
        rb.linearVelocity = Vector2.zero;

        Vector2 force = knockbackDirection.normalized * knockbackForce;

        // Nếu có flipX, đổi hướng
        SpriteRenderer main = renderers.Length > 0 ? renderers[0] : null;
        if (main != null && main.flipX)
            force.x *= -1;

        rb.AddForce(force, ForceMode2D.Impulse);
    }

    IEnumerator FlashEffect()
    {
        isFlashing = true;

        for (int i = 0; i < flashCount; i++)
        {
            // Bật sáng trắng
            foreach (var sr in renderers)
            {
                if (sr != null)
                    sr.material.color = flashColor; // Dùng material color, an toàn hơn
            }

            yield return new WaitForSeconds(flashDuration);

            // Quay lại màu gốc
            for (int j = 0; j < renderers.Length; j++)
            {
                if (renderers[j] != null)
                    renderers[j].material.color = originalColors[j];
            }

            yield return new WaitForSeconds(flashDuration * 0.5f);
        }

        isFlashing = false;
    }
}
