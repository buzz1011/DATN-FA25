using UnityEngine;
using System.Collections;
using UnityEngine.UI;

[RequireComponent(typeof(Movement))]
public class PlayerDiveSkill : MonoBehaviour
{
    public KeyCode diveKey = KeyCode.O;

    [Header("Dive Settings")]
    public float preDiveDelay = 0.25f;
    public float diveSpeed = -45f;

    [Header("Mana & Damage")]
    public float manaCost = 1f;
    public float impactRadius = 2f;
    public int impactDamage = 30;
    public LayerMask enemyMask;

    [Header("Effect & Invincibility")]
    public float timeslowDuration = 0.3f;
    public float recoveryTime = 0.5f;
    public Material flashMaterial;
    public float flashRate = 0.1f;

    [Header("Cooldown")]
    public float cooldown = 1.5f;
    private float cooldownTimer = 0f;

    [Header("VFX")]
    public GameObject pauseVFX;
    public GameObject diveBodyVFX;
    public GameObject impactVFX;

    [Tooltip("Nếu gán, Impact VFX sẽ spawn tại đây (ví dụ: điểm dưới chân). Nếu không gán sẽ dùng transform.position")]
    public Transform impactVFXTarget;

    public Renderer playerRenderer;

    [Header("UI Interface")]
    [Tooltip("Kéo Image (Filled/Radial 360) vào đây")]
    public Image diveCooldownImage;

    // =============================
    // THÊM GIỐNG PLAYER ATTACK
    // =============================
    [Header("Hit Effect (like PlayerAttack)")]
    public GameObject hitEffectPrefab;

    [Header("Knockback (like PlayerAttack)")]
    public float knockbackStopTime = 0.4f;

    [Header("Mana Gain On Hit (like PlayerAttack)")]
    public float manaGainPerHit = 0.5f;
    public float manaGainCooldownPerEnemy = 0.5f;

    private GameObject fxPause;
    private GameObject fxDiveBody;
    private Rigidbody2D rb;
    private Movement mv;
    private PlayerMana mana;
    private PlayerHealth playerHealth;
    private Material originalMaterial;
    private UIEquipmentManager ui;

    private float originalGravity;
    private bool isDiving = false;
    private bool isInDelay = false;
    private bool isRecovering = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        mv = GetComponent<Movement>();
        mana = GetComponent<PlayerMana>();
        playerHealth = GetComponent<PlayerHealth>();

#if UNITY_6000_0_OR_NEWER
        ui = FindFirstObjectByType<UIEquipmentManager>();
#else
        ui = FindObjectOfType<UIEquipmentManager>();
#endif

        originalGravity = rb.gravityScale;
        if (playerRenderer) originalMaterial = playerRenderer.material;

        if (diveCooldownImage != null) diveCooldownImage.fillAmount = 1f;
    }

    void Update()
    {
        if (cooldownTimer > 0) cooldownTimer -= Time.deltaTime;

        // --- 1. LOGIC CẬP NHẬT UI (GIỮ NGUYÊN) ---
        bool isUnlocked = (ui != null && ui.IsSlotUnlocked(3)); // Slot 3 cho Dive

        if (diveCooldownImage != null)
        {
            if (!isUnlocked)
            {
                diveCooldownImage.fillAmount = 0f;
            }
            else
            {
                if (cooldownTimer > 0)
                    diveCooldownImage.fillAmount = 1f - (cooldownTimer / cooldown);
                else
                    diveCooldownImage.fillAmount = 1f;
            }
        }

        // --- 2. XỬ LÝ INPUT (GIỮ NGUYÊN) ---
        if (!isUnlocked && Input.GetKeyDown(diveKey)) return;

        if (Input.GetKeyDown(diveKey)
            && !mv.IsGrounded
            && cooldownTimer <= 0
            && !isDiving && !isInDelay && !isRecovering)
        {
            if (mana != null && !mana.ConsumeFloat(manaCost))
                return;

            StartCoroutine(DiveRoutine());
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX("DiveStart");
        }

        if (isDiving && mv.IsGrounded) EndDive();

#if UNITY_6000_0_OR_NEWER
        if (isDiving || isRecovering) rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
#else
        if (isDiving || isRecovering) rb.velocity = new Vector2(0f, rb.velocity.y);
#endif
    }

    IEnumerator DiveRoutine()
    {
        isInDelay = true;
        if (playerHealth) playerHealth.isInvincible = true;

        rb.gravityScale = 0;
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = Vector2.zero;
#else
        rb.velocity = Vector2.zero;
#endif

        if (playerRenderer) playerRenderer.enabled = false;
        if (pauseVFX) fxPause = Instantiate(pauseVFX, transform.position, Quaternion.identity);
        if (fxPause) fxPause.transform.SetParent(transform);

        float originalTimeScale = Time.timeScale;
        Time.timeScale = timeslowDuration;
        yield return new WaitForSeconds(preDiveDelay * Time.timeScale * 4f);
        Time.timeScale = 1f;

        if (fxPause) Destroy(fxPause);
        if (diveBodyVFX) fxDiveBody = Instantiate(diveBodyVFX, transform.position, Quaternion.identity);
        if (fxDiveBody) fxDiveBody.transform.SetParent(transform);

        isInDelay = false;
        isDiving = true;

        rb.gravityScale = originalGravity;
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = new Vector2(0, diveSpeed);
#else
        rb.velocity = new Vector2(0, diveSpeed);
#endif
    }

    void EndDive()
    {
        isDiving = false;
        isInDelay = false;

        if (playerRenderer) playerRenderer.enabled = true;
        if (fxDiveBody) Destroy(fxDiveBody);

        Vector3 impactPos = (impactVFXTarget != null) ? impactVFXTarget.position : transform.position;
        Quaternion impactRot = (impactVFXTarget != null) ? impactVFXTarget.rotation : Quaternion.identity;

        if (impactVFX) Instantiate(impactVFX, impactPos, impactRot);

        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX("DiveImpact");

        rb.gravityScale = originalGravity;
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = Vector2.zero;
#else
        rb.velocity = Vector2.zero;
#endif

        DealDamage(); // impact -> damage -> recovery (GIỮ NGUYÊN FLOW)
        StartCoroutine(PostDiveRecovery());
    }

    // =======================================================================
    // DEAL DAMAGE: LÀM GIỐNG PlayerAttack.DealDamageEvent()
    // =======================================================================
    void DealDamage()
    {
        Vector3 center3 = (impactVFXTarget != null) ? impactVFXTarget.position : transform.position;
        Vector2 center = (Vector2)center3;

        Collider2D[] enemiesHit = Physics2D.OverlapCircleAll(center, impactRadius, enemyMask);
        if (enemiesHit == null || enemiesHit.Length == 0) return;

        foreach (Collider2D enemyCol in enemiesHit)
        {
            if (enemyCol == null) continue;

            // 1) Enemy thường
            EnemyHealth enemyHealth = enemyCol.GetComponentInParent<EnemyHealth>();
            if (enemyHealth != null) enemyHealth.TakeDamage(impactDamage, this.gameObject);

            // 2) Boss Map1 (nếu bạn đang dùng)
            BossMap1Health bossMap1 = enemyCol.GetComponentInParent<BossMap1Health>();
            if (bossMap1 != null) bossMap1.TakeDamage(impactDamage, this.gameObject);

            // 3) MiniBoss HealMiniBoss1
            HealMiniBoss1 miniBoss = enemyCol.GetComponentInParent<HealMiniBoss1>();
            if (miniBoss != null) miniBoss.TakeDamage(impactDamage);

            // 4) Boss kiểu khác (nếu bạn có)
            EnemyHealthBoss enemyHealthBoss = enemyCol.GetComponentInParent<EnemyHealthBoss>();
            if (enemyHealthBoss != null) enemyHealthBoss.TakeDamage(impactDamage, this.gameObject);

            // 5) (Tuỳ bạn) BossHealth cũ nếu project có dùng
            BossHealth bossOld = enemyCol.GetComponentInParent<BossHealth>();
            if (bossOld != null) bossOld.TakeDamage(impactDamage);

            HealthBossFinal HealthBossFinal = enemyCol.GetComponentInParent<HealthBossFinal>();
            if (HealthBossFinal != null) HealthBossFinal.TakeDamage(impactDamage);

            HealthBossFinal2 HealthBossFinal2 = enemyCol.GetComponentInParent<HealthBossFinal2>();
            if (HealthBossFinal2 != null) HealthBossFinal2.TakeDamage(impactDamage);

            // Hit effect (giống PlayerAttack)
            if (hitEffectPrefab != null)
            {
                Destroy(Instantiate(hitEffectPrefab, enemyCol.transform.position, Quaternion.identity), 1f);
            }

            // Knockback stop move (giống PlayerAttack)
            EnemyControl2 ec = enemyCol.GetComponentInParent<EnemyControl2>();
            if (ec != null) ec.StopMoveForKnockback(knockbackStopTime);

            // Mana gain per enemy cooldown (giống PlayerAttack)
            EnemyManaStamp stamper = enemyCol.GetComponent<EnemyManaStamp>();
            if (stamper == null) stamper = enemyCol.gameObject.AddComponent<EnemyManaStamp>();

            if (Time.time >= stamper.nextManaTime)
            {
                if (mana != null)
                {
                    mana.RestoreMana(manaGainPerHit);
                    mana.StartGlow();
                }
                stamper.nextManaTime = Time.time + manaGainCooldownPerEnemy;
            }
        }
    }

    IEnumerator PostDiveRecovery()
    {
        isRecovering = true;
        cooldownTimer = cooldown;

        if (playerHealth) playerHealth.isInvincible = true;

        float timer = 0f;
        while (timer < recoveryTime)
        {
            if (playerRenderer && flashMaterial) playerRenderer.material = flashMaterial;
            yield return new WaitForSeconds(flashRate);
            if (playerRenderer) playerRenderer.material = originalMaterial;
            yield return new WaitForSeconds(flashRate);
            timer += flashRate * 2;
        }

        isRecovering = false;
        if (playerHealth) playerHealth.isInvincible = false;
        if (playerRenderer) playerRenderer.material = originalMaterial;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = (Application.isPlaying && cooldownTimer > 0)
            ? new Color(1, 0.2f, 0.2f, 0.6f)
            : new Color(0.2f, 1, 0.2f, 0.6f);

        Vector3 center = (impactVFXTarget != null) ? impactVFXTarget.position : transform.position;
        Gizmos.DrawWireSphere(center, impactRadius);
    }
}
