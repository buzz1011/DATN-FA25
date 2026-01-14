using UnityEngine;
using System.Collections;
using UnityEngine.Playables;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D))]
public class EnemyHealth : HealthSystem
{
    [Header("Visual Flash (Dùng Material)")]
    public Material flashMaterial;      // BẮT BUỘC: Kéo Material trắng vào đây
    public float flashDuration = 0.1f;

    [Header("Knockback Settings")]
    public float knockbackForce = 3f;
    public float stunTime = 0.3f;

    [Header("Defense State")]
    public bool isDefending = false;

    [Header("Death Settings")]
    public Animator animator;
    public bool destroyAfterDeath = true;
    public float destroyDelay = 20f;

    [Header("Drop On Death")]
    public GameObject deathDropPrefab;   // Prefab rớt ra khi boss chết
    public Transform dropPoint;

    [Header("Cutscene Settings")]
    public PlayableDirector deathCutscene; // timeline
    public Camera cutsceneCamera;          // camera cutscene
    public Camera playerCamera;            // camera player

    // --- MẢNG CHỨA NHIỀU SPRITE ---
    private SpriteRenderer[] allRenderers; 
    private Material[] originalMaterials; 
    
    private Rigidbody2D rb;
    private Coroutine flashRoutine;
    private bool isDead = false;
    private EnemyControl2 enemyControl;
    private CrabBehavior crabBehavior;  
    private RockSkill rockSkill;
     



    protected override void Awake()
    {
        base.Awake();
        rb = GetComponent<Rigidbody2D>();
        enemyControl = GetComponent<EnemyControl2>();
        if (!animator) animator = GetComponentInChildren<Animator>();

        // 1. Tìm TẤT CẢ các mảnh Sprite bên trong (Head, Body, Legs...)
        // IncludeInactive = true để tìm kể cả khi object con đang bị ẩn
        allRenderers = GetComponentsInChildren<SpriteRenderer>(true);

        // Debug: Kiểm tra xem tìm được bao nhiêu mảnh
        if (allRenderers.Length == 0)
        {
            Debug.LogError($"LỖI: Không tìm thấy mảnh Sprite nào trên {gameObject.name}! Hãy kiểm tra lại Hierarchy.");
        }
        else
        {
            // Lưu lại Material gốc của từng mảnh
            originalMaterials = new Material[allRenderers.Length];
            for (int i = 0; i < allRenderers.Length; i++)
            {
                originalMaterials[i] = allRenderers[i].material;
            }
        }

        OnDeathStarted += Die;
    }

    public override void TakeDamage(int amount, GameObject attacker)
    {
        if (isDead || currentHearts <= 0 || isDefending) return;

        base.TakeDamage(amount, attacker);

        // 2. Chạy hiệu ứng Flash cho toàn thân
        if (currentHearts > 0)
        {
            if (flashMaterial == null)
            {
                Debug.LogWarning("Chưa gắn Flash Material vào EnemyHealth! Quái sẽ không nháy.");
            }
            else
            {
                if (flashRoutine != null) StopCoroutine(flashRoutine);
                flashRoutine = StartCoroutine(DoFlash());
            }
        }

        ApplyKnockback(attacker);
    }

    public void TakeDamage(int amount)
    {
        TakeDamage(amount, null);
    }

    // --- LOGIC FLASH CHO NHIỀU MẢNH CÙNG LÚC ---
    private IEnumerator DoFlash()
    {
        // Đổi sang Material trắng
        for (int i = 0; i < allRenderers.Length; i++)
        {
            if(allRenderers[i]) allRenderers[i].material = flashMaterial;
        }

        yield return new WaitForSeconds(flashDuration);

        // Trả về Material gốc của từng cái
        for (int i = 0; i < allRenderers.Length; i++)
        {
            if(allRenderers[i]) allRenderers[i].material = originalMaterials[i];
        }
        
        flashRoutine = null;
    }

    public int GetHpEnemy()
    {
        return currentHearts;
    }

    private void ApplyKnockback(GameObject attacker)
    {
        if (rb == null || attacker == null) return;

        if (enemyControl != null) enemyControl.StopMoveForKnockback(stunTime);

        Vector2 direction = (transform.position - attacker.transform.position).normalized;

#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = Vector2.zero;
#else
        rb.velocity = Vector2.zero;
#endif
        rb.AddForce(direction * knockbackForce, ForceMode2D.Impulse);
    }
    private void SpawnDeathLoot()
    {
        if (deathDropPrefab == null)
            return;

        Vector3 pos = dropPoint != null ? dropPoint.position : transform.position;
        Instantiate(deathDropPrefab, pos, Quaternion.identity);
        
    }


    // --- SỬA LOGIC CHẾT ĐỂ RƠI ĐỒ ---
    protected override void Die()
    {
        if (isDead) return;
        isDead = true;

        // 🔥 TẮT TOÀN BỘ SCRIPT CỦA BOSS
        DisableAllBossScripts();

        // ----- LOOT -----
        LootSpawner spawner = GetComponent<LootSpawner>();
        if (spawner != null)
            spawner.DropLoot();

        // ----- Reset material -----
        if (originalMaterials != null)
        {
            for (int i = 0; i < allRenderers.Length; i++)
                if (allRenderers[i])
                    allRenderers[i].material = originalMaterials[i];
        }

        // ----- Animation chết -----
        if (animator)
        {
            animator.enabled = true;      // đảm bảo animator còn chạy
            animator.SetTrigger("Die");
        }

        // ----- Disable collider -----
        foreach (var col in GetComponentsInChildren<Collider2D>())
            col.enabled = false;

        // ----- Rigidbody -----
        rb.bodyType = RigidbodyType2D.Kinematic;
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = Vector2.zero;
#else
    rb.velocity = Vector2.zero;
#endif

        // ----- Drop prefab -----
        SpawnDeathLoot();

        // ----- Cutscene -----
        if (deathCutscene != null)
            StartCoroutine(PlayDeathCutscene());

        if (destroyAfterDeath)
            Destroy(gameObject, 20f);

        var itemDrop = GetComponent<UniversalEnemyItemDrop>();
        
        // 2. Nếu có script đó thì gọi hàm rớt đồ
        if (itemDrop != null)
        {
            itemDrop.DropItem();
        }
    }

    void DisableAllBossScripts()
    {
        MonoBehaviour[] scripts = GetComponents<MonoBehaviour>();

        foreach (MonoBehaviour script in scripts)
        {
            // ❌ Không tắt EnemyHealth
            if (script == this) continue;

            script.enabled = false;
        }
    }

    IEnumerator PlayDeathCutscene()
    {
        yield return new WaitForSeconds(1f);
        // Bật camera cutscene
        if (cutsceneCamera != null)
            cutsceneCamera.enabled = true;

        if (playerCamera != null)
            playerCamera.enabled = false;

        // Play timeline
        deathCutscene.enabled = true;
        deathCutscene.Play();


        // chờ timeline chạy xong
        yield return new WaitForSeconds((float)deathCutscene.duration);

        // Tắt camera cutscene
        if (cutsceneCamera != null)
            cutsceneCamera.enabled = false;

        // Bật lại camera player
        if (playerCamera != null)
            playerCamera.enabled = true;
        if (QuestManager.Instance != null)
            QuestManager.Instance.SetQuest("New quest!", "Chạy đến cổng dịch chuyển.");
        Debug.Log("Cutscene kết thúc!");
    }

}