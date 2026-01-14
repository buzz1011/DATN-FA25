using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Chỉ số máu")]
    public float maxHealth = 250f;
    public float currentHealth;
    public bool isDead = false;
    public bool isInvincible = false;

    [Header("UI Thanh Máu")]
    public Slider healthSlider;
    public Image sliderFill;
    public Color uiHitFlashColor = Color.white;
    public float uiFlashDuration = 0.2f;
    private float displayHealth;
    private Color originalUIColor;

    // KẾT NỐI
    private Animator anim;
    private PlayerHealFX fx;
    private PlayerRespawn respawnSystem;

    // BIẾN VẬT LÝ
    private Rigidbody2D rb;
    private Collider2D playerCollider;

    void Awake()
    {
        anim = GetComponent<Animator>();
        fx = GetComponent<PlayerHealFX>();
        respawnSystem = GetComponent<PlayerRespawn>();
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
    }

    void Start()
    {
        ResetHealth();
        if (sliderFill != null) originalUIColor = sliderFill.color;
    }

    void Update()
    {
        if (healthSlider != null)
        {
            // giữ logic cũ của bạn: cập nhật maxValue để khớp maxHealth
            if (healthSlider.maxValue != maxHealth)
                healthSlider.maxValue = maxHealth;

            displayHealth = Mathf.Lerp(displayHealth, currentHealth, Time.deltaTime * 5f);
            healthSlider.value = displayHealth;
        }

        if (Input.GetKeyDown(KeyCode.M)) TakeDamage(1);
    }

    public void TakeDamage(float dmg)
    {
        if (isDead || isInvincible) return;

        currentHealth -= dmg;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (anim != null) anim.SetTrigger("isHit");
        fx?.PlayHitFX();
        if (sliderFill != null) StartCoroutine(FlashUIEffect());

        if (currentHealth <= 0) Die();
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        // giữ logic cũ: khóa vật lý/collider
        if (rb != null)
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = Vector2.zero;
#else
            rb.velocity = Vector2.zero;
#endif
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        if (playerCollider != null)
            playerCollider.enabled = false;

        // ===== RESET BOSS (GIỮ Ý TƯỞNG CŨ, CHỈ LÀM AN TOÀN HƠN) =====
#if UNITY_2022_2_OR_NEWER
        var bosses = FindObjectsByType<BossMap1Health>(FindObjectsSortMode.None);
#else
        var bosses = FindObjectsOfType<BossMap1Health>();
#endif
        if (bosses != null && bosses.Length > 0)
        {
            foreach (var b in bosses)
            {
                if (b == null) continue;

                // reset HP + trạng thái (về spawn)
                b.ResetBossState(true);

                // reset AI để boss không đứng sau khi player hồi sinh
                var ai = b.GetComponent<BossBehavior>();
                if (ai != null)
                    ai.ResetAIOnPlayerDeath();
            }
        }
        // ===========================================================

        // respawn như cũ
        respawnSystem?.Die();
    }

    public void Heal(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        if (anim != null) anim.SetTrigger("HealSuccess");
    }

    public void SetInvincible(float duration)
    {
        StartCoroutine(InvincibleRoutine(duration));
    }

    IEnumerator InvincibleRoutine(float duration)
    {
        isInvincible = true;
        yield return new WaitForSeconds(duration);
        isInvincible = false;
    }

    public void ResetHealth()
    {
        isDead = false;
        isInvincible = false;
        currentHealth = maxHealth;

        if (rb != null) rb.bodyType = RigidbodyType2D.Dynamic;
        if (playerCollider != null) playerCollider.enabled = true;
        if (anim != null) anim.ResetTrigger("isHit");

        UpdateUIInstant();
    }

    void UpdateUIInstant()
    {
        displayHealth = currentHealth;
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    IEnumerator FlashUIEffect()
    {
        if (sliderFill == null) yield break;

        sliderFill.color = uiHitFlashColor;
        yield return new WaitForSeconds(uiFlashDuration);
        sliderFill.color = originalUIColor;
    }

    // Damage im lặng dùng cho DoT (độc/đốt)
    public void TakeDamageDOT(float dmg, bool respectInvincible = true)
    {
        if (isDead) return;
        if (respectInvincible && isInvincible) return;

        currentHealth -= dmg;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (currentHealth <= 0) Die();
    }
}
