using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Playables;

public class HealMiniBoss1 : MonoBehaviour, IHealth
{
    [Header("Boss Stats")]
    public float maxHealth = 500f;
    public float currentHealth;
    public bool isPhase2 = false;

    [Header("References")]
    public Animator anim;
    public BossPatrolAndDetect bossAI;

    public GameObject deathParticle;
    [Header("Gate Reference")]
    public GameObject gate;

    [Header("Cutscene Settings")]
    public PlayableDirector deathCutscene; // timeline
    public Camera cutsceneCamera;          // camera cutscene
    public Camera playerCamera;            // camera player
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;



    void Start()
    {
        currentHealth = maxHealth;

        if (anim == null) anim = GetComponent<Animator>();
        if (bossAI == null) bossAI = GetComponent<BossPatrolAndDetect>();
    }

    void Update()
    {
        if (!isPhase2 && currentHealth <= maxHealth * 0.5f)
        {
            isPhase2 = true;
            StartCoroutine(Phase2Start());
        }
    }

    IEnumerator Phase2Start()
    {
        Debug.Log("Boss vào PHASE 2!");

        bossAI.isAttacking = true;

        anim.SetTrigger("idle2");

        yield return new WaitForSeconds(2f);

        bossAI.StartPhase2();

        bossAI.isAttacking = false;
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (currentHealth <= 0) Die();
            
    }
    IEnumerator PlayDeathParticleThenDestroy()
    {
        yield return new WaitForSeconds(3.5f);

        // Spawn particle tại vị trí boss
        if (deathParticle != null)
            Instantiate(deathParticle, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
    void Die()
    {
        DisableAllBossScripts();
        if (bossAI != null)
        {
            bossAI.isDead = true;
            bossAI.StopAllCoroutines();
            bossAI.enabled = false;
        }
        

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        if (anim != null) anim.SetTrigger("Die");


        // Xóa Gate khi boss chết
        if (gate != null)
            Destroy(gate);
        if (deathCutscene != null)
            StartCoroutine(PlayDeathCutscene());

        // Gọi particle sau 4s
        StartCoroutine(PlayDeathParticleThenDestroy());

        LootSpawner spawner = GetComponent<LootSpawner>();
        // 2. Nếu có script đó thì gọi hàm rớt đồ
        var itemDrop = GetComponent<UniversalEnemyItemDrop>();
        
        // 2. Nếu có script đó thì gọi hàm rớt đồ
        if (itemDrop != null)
        {
            itemDrop.DropItem();
        }

        // --- BƯỚC 2: GỌI HÀM NẾU TÌM THẤY ---
        if (spawner != null)
        {
            spawner.DropLoot(); // <--- GỌI NÓ Ở ĐÂY
        }
        Destroy(gameObject, 4f);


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
        yield return new WaitForSeconds(3.5f);
        // Bật camera cutscene
        if (cutsceneCamera != null)
            cutsceneCamera.enabled = true;

        if (playerCamera != null)
            playerCamera.enabled = false;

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

        Debug.Log("Cutscene kết thúc!");
    }

}
