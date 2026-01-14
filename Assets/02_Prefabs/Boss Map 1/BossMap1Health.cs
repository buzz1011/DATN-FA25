using UnityEngine;
using System.Collections;
using UnityEngine.Playables;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D))]
public class BossMap1Health : MonoBehaviour, IHealth
{
    [Header("Boss Health")]
    public int maxHP = 300;
    public int currentHP;

    [Header("Flash Effect")]
    public Material flashMaterial;
    public float flashDuration = 0.1f;

    [Header("Knockback")]
    public float knockbackForce = 3f;
    public float knockbackStunTime = 0.2f;

    [Header("Death Settings")]
    public Animator animator;
    public string deathTrigger = "Die";
    public float deathAnimDuration = 2.5f;

    // --- SLOW MOTION SETTINGS ---
    [Header("Death Slow Motion")]
    [Tooltip("Độ chậm: 0.05 = cực chậm (đóng băng), 1 = bình thường")]
    public float slowMotionScale = 0.1f; 
    [Tooltip("Thời gian duy trì hiệu ứng (giây thực tế)")]
    public float slowMotionDuration = 2f;
    // ----------------------------

    [Header("Loot Drop Settings")]
    public GameObject[] lootItems;
    public int lootCount = 2;
    public float lootForce = 6f;

    public System.Action<int> OnDamaged;
    public System.Action OnDeathStarted;

    private Rigidbody2D rb;
    private SpriteRenderer[] renderers;
    private Material[] originalMaterials;
    private Coroutine flashRoutine;
    private bool isDead = false;

    private float damageMultiplier = 1f;
    public float CurrentHealth => currentHP;
    public float MaxHealth => maxHP;

    private Vector3 spawnPos;
    private Quaternion spawnRot;

    private Coroutine deathSequenceRoutine;
    public PlayableDirector deathCutscene;
    public GameObject cutsceneRoot; // kéo CutsceneRoot vào


    // Biến để đảm bảo Slow Mo chỉ chạy 1 lần
    private bool hasTriggeredSlowMo = false;

    void Start()
    {
        if (cutsceneRoot != null) cutsceneRoot.SetActive(false);

        if (deathCutscene != null)
        {
            deathCutscene.Stop();
            deathCutscene.time = 0;
            deathCutscene.Evaluate();
            deathCutscene.enabled = false;
        }
    }
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHP = maxHP;
        spawnPos = transform.position;
        spawnRot = transform.rotation;

        if (!animator) animator = GetComponentInChildren<Animator>();

        renderers = GetComponentsInChildren<SpriteRenderer>(true);
        originalMaterials = new Material[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
            originalMaterials[i] = renderers[i].material;
    }

    public void SetDamageMultiplier(float value)
    {
        damageMultiplier = Mathf.Clamp(value, 0f, 1f);
    }

    // ========================================================
    // LOGIC NHẬN SÁT THƯƠNG (ĐÃ SỬA ĐỔI)
    // ========================================================
    public void TakeDamage(int dmg, GameObject attacker = null)
    {
        if (isDead) return;

        int finalDamage = Mathf.RoundToInt(dmg * damageMultiplier);

        // --- CHECK KẾT LIỄU: Kiểm tra xem đòn này có giết boss không? ---
        if (currentHP - finalDamage <= 0 && !hasTriggeredSlowMo)
        {
            hasTriggeredSlowMo = true;
            // Kích hoạt Slow Motion NGAY LẬP TỨC tại đây (trước khi trừ máu)
            StartCoroutine(DoDeathSlowMo());
        }
        // ----------------------------------------------------------------

        currentHP -= finalDamage;
        OnDamaged?.Invoke(finalDamage);

        if (flashMaterial != null)
        {
            if (flashRoutine != null) StopCoroutine(flashRoutine);
            flashRoutine = StartCoroutine(DoFlash());
        }

        if (attacker != null)
            ApplyKnockback(attacker.transform);

        if (currentHP <= 0)
            Die();
    }

    public void TakeDamage(int dmg) => TakeDamage(dmg, null);

    // ========================================================
    // XỬ LÝ SLOW MOTION
    // ========================================================
    IEnumerator DoDeathSlowMo()
    {
        // Làm chậm thời gian ngay lập tức
        Time.timeScale = slowMotionScale;

        // Chờ theo thời gian thực (Realtime) để không bị ảnh hưởng bởi độ chậm
        yield return new WaitForSecondsRealtime(slowMotionDuration);

        // Trả lại tốc độ bình thường dần dần (cho mượt hơn)
        float startScale = Time.timeScale;
        float t = 0f;
        while (t < 0.5f) // Hồi phục trong 0.5 giây thực
        {
            t += Time.unscaledDeltaTime;
            Time.timeScale = Mathf.Lerp(startScale, 1f, t / 0.5f);
            yield return null;
        }

        Time.timeScale = 1f;
    }

    // ========================================================
    // CÁC HÀM KHÁC (GIỮ NGUYÊN)
    // ========================================================
    IEnumerator DoFlash()
    {
        for (int i = 0; i < renderers.Length; i++)
            if (renderers[i] != null) renderers[i].material = flashMaterial;
        yield return new WaitForSeconds(flashDuration);
        for (int i = 0; i < renderers.Length; i++)
            if (renderers[i] != null) renderers[i].material = originalMaterials[i];
        flashRoutine = null;
    }

    void ApplyKnockback(Transform attacker)
    {
        Vector2 dir = (transform.position - attacker.position).normalized;
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = Vector2.zero;
#else
        rb.velocity = Vector2.zero;
#endif
        rb.AddForce(dir * knockbackForce, ForceMode2D.Impulse);
    }

    void DropItemLoot()
    {
        if (lootItems == null || lootItems.Length == 0) return;
        for (int i = 0; i < lootCount; i++)
        {
            GameObject prefab = lootItems[Random.Range(0, lootItems.Length)];
            GameObject loot = Instantiate(prefab, transform.position, Quaternion.identity);
            Rigidbody2D rbLoot = loot.GetComponent<Rigidbody2D>();
            if (rbLoot)
            {
                Vector2 force = new Vector2(Random.Range(-1.2f, 1.2f), Random.Range(0.9f, 1.5f)) * lootForce;
                rbLoot.AddForce(force, ForceMode2D.Impulse);
            }
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        OnDeathStarted?.Invoke();

        foreach (var c in GetComponentsInChildren<Collider2D>())
            c.enabled = false;

        rb.bodyType = RigidbodyType2D.Kinematic;
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = Vector2.zero;
#else
        rb.velocity = Vector2.zero;
#endif

        if (animator != null)
            animator.SetTrigger(deathTrigger);

        var itemDrop = GetComponent<UniversalEnemyItemDrop>();
        if (itemDrop != null) itemDrop.DropItem();

        LootSpawner spawner = GetComponent<LootSpawner>();
        if (spawner != null) spawner.DropLoot();

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayMusic("GameTheme2");

        deathSequenceRoutine = StartCoroutine(DeathSequence());
    }

    IEnumerator DeathSequence()
    {
        if (deathAnimDuration > 0f)
            yield return new WaitForSeconds(deathAnimDuration); // Lưu ý: WaitForSeconds bị ảnh hưởng bởi TimeScale, nên anim sẽ chạy chậm theo => Rất đẹp!

        DropItemLoot();

        if (QuestManager.Instance != null)
            QuestManager.Instance.SetQuest("New quest!", "Đi tới cửa đã mở.");

        if (cutsceneRoot != null) cutsceneRoot.SetActive(true);

        deathCutscene.enabled = true;
        deathCutscene.Play();


        // Không destroy để giữ xác
    }

    public void ResetBossState(bool resetToSpawnPosition = true)
    {
        Time.timeScale = 1f; // Reset time
        hasTriggeredSlowMo = false; // Reset cờ slow mo

        if (flashRoutine != null) { StopCoroutine(flashRoutine); flashRoutine = null; }
        if (deathSequenceRoutine != null) { StopCoroutine(deathSequenceRoutine); deathSequenceRoutine = null; }

        isDead = false;
        currentHP = maxHP;

        foreach (var c in GetComponentsInChildren<Collider2D>(true))
            c.enabled = true;

        rb.bodyType = RigidbodyType2D.Dynamic;
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = Vector2.zero;
#else
        rb.velocity = Vector2.zero;
#endif
        rb.angularVelocity = 0f;

        if (renderers != null && originalMaterials != null)
        {
            for (int i = 0; i < renderers.Length; i++)
                if (renderers[i] != null) renderers[i].material = originalMaterials[i];
        }

        if (animator != null)
        {
            animator.ResetTrigger(deathTrigger);
            animator.Rebind();
            animator.Update(0f);
        }

        if (deathCutscene != null)
        {
            deathCutscene.Stop();
            deathCutscene.time = 0;
            deathCutscene.Evaluate();
            deathCutscene.enabled = false;
        }

        if (resetToSpawnPosition)
        {
            transform.position = spawnPos;
            transform.rotation = spawnRot;
        }
    }
}