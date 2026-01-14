using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class PlayerDash : MonoBehaviour
{
    [Header("Dash Settings")]
    public float dashSpeed = 18f;
    public float dashDuration = 0.18f;
    public float dashCooldown = 0.7f;

    [Header("Mana Cost")]
    public float dashManaCost = 2f;

    [Header("Dash Effects")]
    public GameObject afterimagePrefab;
    public float afterimageInterval = 0.04f;
    public Material flashMaterial;

    [Header("UI Interface")]
    public Image dashCooldownImage;

    private bool isDashing = false;
    private float cooldownTimer = 0f;

    private Rigidbody2D rb;
    private Animator anim;
    private PlayerMana playerMana;
    private SpriteRenderer sr;
    private Material originalMaterial;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        playerMana = GetComponent<PlayerMana>();
        sr = GetComponent<SpriteRenderer>();
        originalMaterial = sr.material;

        // [LOGIC MỚI] Ban đầu skill sẵn sàng -> Hình phải đầy (1)
        if (dashCooldownImage != null)
        {
            dashCooldownImage.fillAmount = 1f;
        }
    }

    void Update()
    {
        // --- LOGIC GIẢM COOLDOWN & CẬP NHẬT UI ---
        if (cooldownTimer > 0)
        {
            cooldownTimer -= Time.deltaTime;

            if (dashCooldownImage != null)
            {
                // [LOGIC MỚI] 
                // Công thức: 1 - (Thời gian còn lại / Tổng thời gian)
                // Ví dụ: Còn 0.7s (mới bấm) -> 1 - 1 = 0 (Rỗng)
                // Ví dụ: Còn 0s (hết giờ) -> 1 - 0 = 1 (Đầy)
                dashCooldownImage.fillAmount = 1f - (cooldownTimer / dashCooldown);
            }
        }
        else
        {
            // [LOGIC MỚI] Hết giờ thì đảm bảo nó luôn đầy
            if (dashCooldownImage != null && dashCooldownImage.fillAmount < 1f)
            {
                dashCooldownImage.fillAmount = 1f;
            }
        }
        // ------------------------------------------

        if (Input.GetKeyDown(KeyCode.L) && cooldownTimer <= 0 && !isDashing)
        {
            if (playerMana != null && playerMana.currentMana >= dashManaCost)
            {
                playerMana.ConsumeFloat(dashManaCost);
                StartCoroutine(DashRoutine());
            }
        }
    }

    IEnumerator DashRoutine()
    {
        AudioManager.Instance.PlaySFX("Dash");
        isDashing = true;
        
        cooldownTimer = dashCooldown;
        
        // [LOGIC MỚI] Vừa bấm nút là hình biến mất (về 0) để bắt đầu nạp lại
        if (dashCooldownImage != null) dashCooldownImage.fillAmount = 0f;

        anim.SetBool("isDashing", true);
        anim.Play("Dash", 0, 0f);
        anim.speed = 1.7f;

        StartCoroutine(FlashEffect());

        float originalGravity = rb.gravityScale;
        rb.gravityScale = 0;
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = Vector2.zero;
#else
        rb.velocity = Vector2.zero;
#endif

        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(0.02f);
        Time.timeScale = 1f;

        yield return new WaitForSeconds(0.05f);

        float direction = transform.localScale.x > 0 ? 1 : -1;
        float timer = dashDuration;
        float spawnTimer = 0f;

        float lockedY = transform.position.y;

        while (timer > 0)
        {
            float ratio = timer / dashDuration;
            float burst = Mathf.Lerp(1.3f, 1f, 1 - ratio);

            rb.MovePosition(new Vector2(
                transform.position.x + direction * dashSpeed * burst * Time.fixedDeltaTime,
                lockedY
            ));

            spawnTimer -= Time.deltaTime;
            if (spawnTimer <= 0f)
            {
                SpawnAfterimage();
                spawnTimer = afterimageInterval;
            }

            timer -= Time.deltaTime;
            yield return null;
        }

        anim.speed = 0f;

#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = Vector2.zero;
#else
        rb.velocity = Vector2.zero;
#endif
        rb.gravityScale = originalGravity;

        yield return new WaitForSeconds(0.04f);

        anim.speed = 1f;
        anim.SetBool("isDashing", false);
        isDashing = false;
    }

    void SpawnAfterimage()
    {
        if (!afterimagePrefab) return;
        var go = Instantiate(afterimagePrefab, rb.position, transform.rotation);
        var srCopy = go.GetComponent<SpriteRenderer>();
        if (srCopy != null)
        {
            srCopy.sprite = sr.sprite;
            go.transform.localScale = transform.localScale;
        }
    }

    IEnumerator FlashEffect()
    {
        if (!flashMaterial) yield break;
        sr.material = flashMaterial;
        yield return new WaitForSeconds(0.04f);
        sr.material = originalMaterial;
    }

    public bool IsDashing() => isDashing;
}