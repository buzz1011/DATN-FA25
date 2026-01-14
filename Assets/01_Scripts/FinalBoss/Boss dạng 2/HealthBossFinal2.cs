using UnityEngine;
using UnityEngine.Playables; // 👈 cần để dùng Timeline
using System.Collections;

public class HealthBossFinal2 : MonoBehaviour, IHealth
{
    [Header("Health")]
    public float maxHealth = 1000f;
    public float currentHealth;

    [Header("Phase 2")]
    [Range(0f, 1f)]
    public float phase2HealthPercent = 0.5f; // 50%
    public float stunTime = 1f;

    private bool phase2Triggered = false;

    [Header("Boss Transform")]
    public float spawnDelay = 1.5f;

    [Header("References")]
    public Animator animator;
    public BossAi2 bossAI;

    [Header("UI")]
    public GameObject bossHealthCanvas;  // Canvas health boss

    [Header("Cutscene Timeline")]
    public PlayableDirector deathTimeline;  // Timeline chạy khi boss chết

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    void Start()
    {
        currentHealth = maxHealth;

        if (animator == null)
            animator = GetComponent<Animator>();

        if (bossAI == null)
            bossAI = GetComponent<BossAi2>();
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
            StartCoroutine(DieSequence());
        }
    }

    IEnumerator Phase2_StunThenStart()
    {
        Debug.Log("Boss vào STUN – chuẩn bị Phase 2");

        if (bossAI != null)
            bossAI.enabled = false;

        if (animator != null)
            animator.SetTrigger("Stuned");

        yield return new WaitForSeconds(stunTime);

        if (bossAI != null)
        {
            bossAI.enabled = true;
            bossAI.SendMessage("EnterPhase2", SendMessageOptions.DontRequireReceiver);
        }

        Debug.Log("Boss đã vào PHASE 2");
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

    IEnumerator DieSequence()
    {
        currentHealth = 0;

        // 1️⃣ Stop AI
        if (bossAI != null)
        {
            bossAI.StopAllCoroutines();
            bossAI.enabled = false;
        }

        // 2️⃣ Stop tất cả Coroutine
        StopAllCoroutines();

        // 3️⃣ Play animation chết
        if (animator != null)
        {
            animator.SetTrigger("Dead");
            animator.applyRootMotion = false;
        }

        // 4️⃣ Disable các script khác
        DisableAllBossScripts();

        // 5️⃣ Destroy Canvas health boss
        if (bossHealthCanvas != null)
        {
            Destroy(bossHealthCanvas);
        }

        // 6️⃣ Chạy Cutscene Timeline (nếu có)
        if (deathTimeline != null)
        {
            deathTimeline.Play();
            yield return new WaitForSeconds((float)deathTimeline.duration);
        }
        else
        {
            // fallback nếu không có timeline
            yield return new WaitForSeconds(spawnDelay);
        }


    }
}
