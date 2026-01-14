using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class SkillDamageSender : MonoBehaviour
{
    [Header("1. Cài đặt Bay & Thời gian")]
    public float startDelay = 0.5f;
    public float lifetime = 5f;
    public float flySpeed = 15f;

    [Header("2. Cài đặt Sát thương")]
    public LayerMask damageLayers;
    public int damageAmount = 40;
    public bool destroyOnImpact = true;
    public GameObject hitVFX;

    [Header("2.1. Knockback / Stop move (giống PlayerAttack)")]
    public float knockbackStopTime = 0.4f;

    [Header("2.2. Mana gain (giống PlayerAttack)")]
    public float manaGainPerHit = 0.5f;
    public float manaGainCooldownPerEnemy = 0.5f;

    [Header("3. Âm thanh Bay (Loop)")]
    public AudioClip flySoundLoop;
    [Range(0f, 1f)] public float flyVolume = 0.8f;

    // Phát trước bao nhiêu giây so với lúc bay?
    public float soundLeadTime = 0.2f;

    [Header("SFX names (optional)")]
    public string castSfxName = "SkillPly";
    public string hitSfxName = "FireBall";

    private AudioSource flySource;
    private Rigidbody2D rb;
    private Transform playerTransform;
    private PlayerMana playerMana; // lấy mana từ player để hồi mana giống PlayerAttack
    private float facingDirection = 1f;
    private bool isLaunched = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;

#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = Vector2.zero;
#else
        rb.velocity = Vector2.zero;
#endif

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
            playerMana = player.GetComponent<PlayerMana>();
            UpdateFacingDirection();
        }

        // Setup loa bay loop
        if (flySoundLoop != null)
        {
            flySource = gameObject.AddComponent<AudioSource>();
            flySource.clip = flySoundLoop;
            flySource.loop = true;
            flySource.volume = flyVolume;
            flySource.playOnAwake = false;
            flySource.spatialBlend = 0.8f;
        }

        StartCoroutine(LaunchSequence());

        // Âm thanh cast skill (bụp 1 cái lúc gọi ra)
        if (AudioManager.Instance != null && !string.IsNullOrEmpty(castSfxName))
            AudioManager.Instance.PlaySFX(castSfxName);

        Destroy(gameObject, lifetime);
    }

    IEnumerator LaunchSequence()
    {
        float timer = 0f;
        bool hasStartedSound = false;

        float soundTriggerTime = Mathf.Max(0f, startDelay - soundLeadTime);

        while (timer < startDelay)
        {
            if (playerTransform != null) UpdateFacingDirection();

            if (!hasStartedSound && timer >= soundTriggerTime)
            {
                if (flySource != null) flySource.Play();
                hasStartedSound = true;
            }

            timer += Time.deltaTime;
            yield return null;
        }

        if (!hasStartedSound && flySource != null) flySource.Play();

        isLaunched = true;
        if (playerTransform != null) UpdateFacingDirection();

        // Bay!
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = new Vector2(facingDirection * flySpeed, 0f);
#else
        rb.velocity = new Vector2(facingDirection * flySpeed, 0f);
#endif

        Vector3 newScale = transform.localScale;
        newScale.x = Mathf.Abs(newScale.x) * (facingDirection < 0 ? -1 : 1);
        transform.localScale = newScale;
    }

    void UpdateFacingDirection()
    {
        if (playerTransform == null) return;

        if (playerTransform.localScale.x < 0) facingDirection = -1f;
        else facingDirection = 1f;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        AudioManager.Instance.PlaySFX("DiveImpact");
        // Tránh ăn va chạm trước khi launch (giữ logic bay/đợi ổn định hơn)
        if (!isLaunched) return;

        if (!IsInLayerMask(other.gameObject, damageLayers)) return;

        // === GÂY DAMAGE GIỐNG PLAYER ATTACK ===

        // 1) Enemy thường
        EnemyHealth enemyHealth = other.GetComponentInParent<EnemyHealth>();
        if (enemyHealth != null) enemyHealth.TakeDamage(damageAmount, this.gameObject);

        // 2) BossMap1Health
        BossMap1Health bossMap1 = other.GetComponentInParent<BossMap1Health>();
        if (bossMap1 != null) bossMap1.TakeDamage(damageAmount, this.gameObject);

        // 3) HealMiniBoss1
        HealMiniBoss1 miniBoss = other.GetComponentInParent<HealMiniBoss1>();
        if (miniBoss != null) miniBoss.TakeDamage(damageAmount);

        // 4) EnemyHealthBoss
        EnemyHealthBoss enemyHealthBoss = other.GetComponentInParent<EnemyHealthBoss>();
        if (enemyHealthBoss != null) enemyHealthBoss.TakeDamage(damageAmount, this.gameObject);

        // 5) BossHealth (nếu project có)
        BossHealth bossOld = other.GetComponentInParent<BossHealth>();
        if (bossOld != null) bossOld.TakeDamage(damageAmount);

        // Knockback / stop move (giống PlayerAttack)
        EnemyControl2 ec = other.GetComponentInParent<EnemyControl2>();
        if (ec != null) ec.StopMoveForKnockback(knockbackStopTime);

        HealthBossFinal HealthBossFinal = other.GetComponentInParent<HealthBossFinal>();
        if (HealthBossFinal != null) HealthBossFinal.TakeDamage(damageAmount);
        HealthBossFinal2 HealthBossFinal2 = other.GetComponentInParent<HealthBossFinal2>();
            if (HealthBossFinal2 != null) HealthBossFinal2.TakeDamage(damageAmount);

        // Mana gain per enemy cooldown (giống PlayerAttack)
        if (playerMana != null)
        {
            EnemyManaStamp stamper = other.GetComponent<EnemyManaStamp>();
            if (stamper == null) stamper = other.gameObject.AddComponent<EnemyManaStamp>();

            if (Time.time >= stamper.nextManaTime)
            {
                playerMana.RestoreMana(manaGainPerHit);
                playerMana.StartGlow();
                stamper.nextManaTime = Time.time + manaGainCooldownPerEnemy;
            }
        }

        HitCallback();
    }

    void HitCallback()
    {
        if (hitVFX != null)
        {
            Instantiate(hitVFX, transform.position, Quaternion.identity);

            if (AudioManager.Instance != null && !string.IsNullOrEmpty(hitSfxName))
                AudioManager.Instance.PlaySFX(hitSfxName);
        }

        if (destroyOnImpact)
        {
            if (flySource != null && flySource.isPlaying) flySource.Stop();
            Destroy(gameObject);
        }
    }

    bool IsInLayerMask(GameObject obj, LayerMask mask)
    {
        return (mask.value & (1 << obj.layer)) > 0;
    }
}
