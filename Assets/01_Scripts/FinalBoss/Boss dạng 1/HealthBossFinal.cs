using UnityEngine;
using UnityEngine.Playables; // 👈 cần để dùng Timeline
using System.Collections;

public class HealthBossFinal : MonoBehaviour, IHealth
{
    [Header("Health")]
    public float maxHealth = 1000f;
    public float currentHealth;

    [Header("Phase 2")]
    [Range(0f, 1f)]
    public float phase2HealthPercent = 0.5f;
    public float stunTime = 1f;

    private bool phase2Triggered = false;

    [Header("Boss Transform (ENABLE instead of Instantiate)")]
    public GameObject bossMagmaObject;
    public Transform spawnPoint;
    public float spawnDelay = 1.5f;

    [Header("Cutscene Timeline")]
    public PlayableDirector deathTimeline;  // Timeline chạy khi Boss chết

    [Header("Boss Magma Effect")]
    public GameObject magmaSpawnEffect; // Hiệu ứng particle khi Magma xuất hiện

    [Header("UI")]
    public GameObject bossHealthCanvas;  // Canvas health boss để xóa khi chết

    [Header("References")]
    public Animator animator;
    public BossAi1 bossAI;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    void Start()
    {
        currentHealth = maxHealth;

        if (animator == null)
            animator = GetComponent<Animator>();

        if (bossAI == null)
            bossAI = GetComponent<BossAi1>();
    }

    public void TakeDamage(float damage)
    {
        if (currentHealth <= 0) return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (!phase2Triggered && currentHealth <= maxHealth * phase2HealthPercent)
        {
            phase2Triggered = true;
            StartCoroutine(Phase2_StunThenStart());
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    IEnumerator Phase2_StunThenStart()
    {
        if (bossAI != null) bossAI.enabled = false;
        if (animator != null) animator.SetTrigger("Stuned");
        yield return new WaitForSeconds(stunTime);
        if (bossAI != null)
        {
            bossAI.enabled = true;
            bossAI.SendMessage("EnterPhase2", SendMessageOptions.DontRequireReceiver);
        }
    }

    void DisableAllBossScripts()
    {
        MonoBehaviour[] scripts = GetComponents<MonoBehaviour>();
        foreach (MonoBehaviour script in scripts)
        {
            if (script == this) continue;
            script.enabled = false;
        }
    }

    void Die()
    {
        currentHealth = 0;

        if (bossAI != null)
        {
            bossAI.StopAllCoroutines();
            bossAI.enabled = false;
        }

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        StopAllCoroutines();

        if (animator != null)
        {
            animator.SetTrigger("Dead");
            animator.applyRootMotion = false;
        }

        DisableAllBossScripts();

        // 👇 Xóa canvas health boss khi chết
        if (bossHealthCanvas != null)
        {
            Destroy(bossHealthCanvas);
        }

        // Start cutscene before enabling magma boss
        StartCoroutine(DeathSequence());
    }

    IEnumerator DeathSequence()
    {
        // 1️⃣ Play Timeline nếu có
        if (deathTimeline != null)
        {
            deathTimeline.Play();
            yield return new WaitForSeconds((float)deathTimeline.duration);
        }
        else
        {
            yield return new WaitForSeconds(spawnDelay);
        }

        // 2️⃣ Spawn hiệu ứng magma trước khi boss xuất hiện
        if (magmaSpawnEffect != null)
        {
            Vector3 effectPos = spawnPoint != null ? spawnPoint.position : transform.position;
            Instantiate(magmaSpawnEffect, effectPos, Quaternion.identity);
        }

        // 3️⃣ Enable Boss Magma
        if (bossMagmaObject != null)
        {
            Vector3 pos = spawnPoint != null ? spawnPoint.position : transform.position;
            bossMagmaObject.transform.position = pos;
            bossMagmaObject.transform.rotation = transform.rotation;
            bossMagmaObject.SetActive(true);
        }

        // 4️⃣ Destroy Boss Stone
        Destroy(gameObject);
    }
}
