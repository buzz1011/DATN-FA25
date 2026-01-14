using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class BossBehavior : MonoBehaviour
{
    [Header("UI Reference")]
    public GameObject uiHealthBar; // Kéo Canvas/Panel thanh máu Boss vào đây

    [Header("Animator / Animation Names")]
    public Animator animator;
    public string idleAnim = "Bug Idle";
    public string stunAnim = "Wait";
    public string rockAnim = "Attack_Gun";
    public string chargeAnim = "Bug Ui";
    public string roarAnim = "Roar";

    // ====================== ROCK DROP =======================
    [Header("Rock Drop Settings")]
    public GameObject rocketPrefab;
    public int rocketCount = 5;
    public float rocketDelay = 0.25f;
    public float rocketSpawnHeight = 8f;
    public float rocketRange = 6f;
    public int rockCastsPerPhase = 5;
    public float delayBetweenRockCasts = 0.7f;
    public float rockIdleCooldown = 3f;

    // ====================== STUN =======================
    [Header("Stun Settings")]
    public float stunDuration = 8f;
    public float hpPercentPerStun = 0.2f;

    // ====================== DAMAGE REDUCTION =======================
    [Header("Player Damage Reduction While Stunned")]
    public float damageReductionPercent = 0.55f;
    private bool isCurrentlyDamageReduced = false;

    // ====================== CHARGE SKILL =======================
    [Header("Charge Skill")]
    public Transform pointA;
    public Transform pointB;
    public float chargeSpeed = 12f;
    public float chargePauseTime = 0.4f;
    public float chargeDamage = 35f;
    public float chargeRadius = 1.6f;

    // ====================== ROAR PUSH =======================
    [Header("Roar Push Settings")]
    public float roarDuration = 1.4f;
    public float roarPushRadius = 2.4f;
    public float roarPushForce = 13f;

    // ====================== LINKS =======================
    [Header("Boss Area")]
    public BossAreaTrigger bossArea;

    // ====================== INTERNAL =======================
    private BossMap1Health bossHealth;
    private Rigidbody2D rb;
    private Transform player;

    private bool isDead = false;
    private bool isStunning = false;
    private bool isRoaring = false;
    private string currentAnim = "";
    private int nextStunHP;
    private bool chargeToA = true;

    // --- BIẾN ĐỂ QUẢN LÝ INTRO ---
    [HideInInspector] public bool isIntroPlaying = false;
    [HideInInspector] public bool isWaitingForIntro = false;

    private Coroutine mainAIRoutine;

    void Awake()
    {
        bossHealth = GetComponent<BossMap1Health>();
        rb = GetComponent<Rigidbody2D>();

        if (bossHealth != null)
        {
            bossHealth.OnDeathStarted += () =>
            {
                isDead = true;
                StopAllCoroutines();
                mainAIRoutine = null;
                // Tắt UI khi Boss chết
                if (uiHealthBar) uiHealthBar.SetActive(false);
            };
            bossHealth.OnDamaged += OnBossDamaged;

            nextStunHP = bossHealth.maxHP - Mathf.RoundToInt(bossHealth.maxHP * hpPercentPerStun);
        }

        // Mặc định ẩn UI khi mới load scene
        if (uiHealthBar) uiHealthBar.SetActive(false);

        if (bossArea != null)
        {
            bossArea.OnPlayerEntered += (p) =>
            {
                if (isDead) return;
                player = p;
                StartMainAIIfNeeded();
            };

            bossArea.OnPlayerExited += () =>
            {
                player = null;
                StopMainAIIfRunning();
                PlayAnimation(idleAnim);
            };
        }
    }

    void Start()
    {
        if (!animator) animator = GetComponent<Animator>();
        PlayAnimation(idleAnim);

        if (bossArea != null && bossArea.IsPlayerInside)
            StartMainAIIfNeeded();
    }

    void Update()
    {
        if (isDead || isIntroPlaying) return;
        if (player == null) return;

        bool lookRight = player.position.x > transform.position.x;
        transform.localScale = lookRight ? new Vector3(1, 1, 1) : new Vector3(-1, 1, 1);
    }

    // ======================================================
    // LOGIC START / STOP AI (ĐÃ SỬA LỖI UI TẠI ĐÂY)
    // ======================================================
    void StartMainAIIfNeeded()
    {
        // Nếu đang kẹt ở Intro thì không chạy
        if (isWaitingForIntro || isIntroPlaying) return;

        if (mainAIRoutine != null) return;
        if (player == null) return;

        // --- FIX LỖI: Luôn bật UI khi Boss bắt đầu đánh ---
        ShowHealthBar(); 
        // --------------------------------------------------

        mainAIRoutine = StartCoroutine(MainAI());
    }

    public void StopMainAIIfRunning()
    {
        if (mainAIRoutine == null) return;
        StopCoroutine(mainAIRoutine);
        mainAIRoutine = null;
    }

    // Hàm này gọi từ Intro Trigger sau khi hết phim
    public void ForceStartWithPlayer(Transform p)
    {
        if (p == null) return;
        player = p;

        StopAllCoroutines();

        // --- Đảm bảo bật UI ---
        ShowHealthBar();

        mainAIRoutine = StartCoroutine(MainAI());
    }

    public void ShowHealthBar()
    {
        if (uiHealthBar != null) uiHealthBar.SetActive(true);
    }

    // ======================================================
    // LOGIC RESET KHI PLAYER CHẾT
    // ======================================================
    public void ResetAIOnPlayerDeath()
    {
        StopAllCoroutines();
        mainAIRoutine = null;

        isDead = false;
        isStunning = false;
        isRoaring = false;
        isIntroPlaying = false; 
        isWaitingForIntro = false; // Reset cờ chờ intro (vì intro đã bị destroy rồi)

        isCurrentlyDamageReduced = false;
        currentAnim = "";
        chargeToA = true;

        // Tắt UI
        if (uiHealthBar != null) uiHealthBar.SetActive(false);

        // Hồi đầy máu
        if (bossHealth != null)
        {
            bossHealth.SetDamageMultiplier(1f);
            bossHealth.currentHP = bossHealth.maxHP;
            nextStunHP = bossHealth.maxHP - Mathf.RoundToInt(bossHealth.maxHP * hpPercentPerStun);
        }

        player = null;
        PlayAnimation(idleAnim);
    }

    // ======================================================
    // GAMEPLAY LOOPS (GIỮ NGUYÊN)
    // ======================================================
    IEnumerator MainAI()
    {
        while (!isDead)
        {
            while (isRoaring || isStunning) yield return null;
            yield return StartCoroutine(RockPhase());
            if (isDead) yield break;
            while (isRoaring || isStunning) yield return null;
            yield return StartCoroutine(ChargePhase());
        }
    }

    IEnumerator RockPhase()
    {
        for (int i = 0; i < rockCastsPerPhase && !isDead && !isStunning; i++)
        {
            yield return StartCoroutine(CastRockOnce());
            yield return new WaitForSeconds(delayBetweenRockCasts);
        }
        PlayAnimation(idleAnim);
        yield return new WaitForSeconds(rockIdleCooldown);
    }

    IEnumerator CastRockOnce()
    {
        if (isDead || player == null) yield break;
        PlayAnimation(rockAnim);
        if (rocketPrefab == null) yield break;

        for (int i = 0; i < rocketCount; i++)
        {
            if (isDead || player == null) yield break;
            Vector3 targetPos = player.position + new Vector3(Random.Range(-rocketRange, rocketRange), 0, 0);
            Vector3 spawnPos = targetPos + Vector3.up * rocketSpawnHeight;
            Instantiate(rocketPrefab, spawnPos, Quaternion.identity);
            yield return new WaitForSeconds(rocketDelay);
        }
        PlayAnimation(idleAnim);
    }

    void OnBossDamaged(int dmg)
    {
        if (isStunning || isDead || bossHealth == null) return;
        if (bossHealth.currentHP <= nextStunHP)
        {
            nextStunHP -= Mathf.RoundToInt(bossHealth.maxHP * hpPercentPerStun);
            if (nextStunHP < 0) nextStunHP = 0;
            StartCoroutine(StunRoutine());
        }
    }

    IEnumerator StunRoutine()
    {
        isStunning = true;
        isCurrentlyDamageReduced = true;
        bossHealth.SetDamageMultiplier(damageReductionPercent);

        PlayAnimation(stunAnim);
        yield return new WaitForSeconds(stunDuration);
        yield return StartCoroutine(RoarSkill());

        isCurrentlyDamageReduced = false;
        bossHealth.SetDamageMultiplier(1f);
        isStunning = false;
        PlayAnimation(idleAnim);
    }

    IEnumerator RoarSkill()
    {
        isRoaring = true;
        PlayAnimation(roarAnim);
        float timer = 0f;
        while (timer < roarDuration)
        {
            timer += Time.deltaTime;
            if (timer > 0.25f)
            {
                Collider2D hit = Physics2D.OverlapCircle(transform.position, roarPushRadius, LayerMask.GetMask("Player"));
                if (hit != null)
                {
                    Rigidbody2D prb = hit.GetComponent<Rigidbody2D>();
                    if (prb != null)
                    {
                        float dir = Mathf.Sign(prb.transform.position.x - transform.position.x);
                        prb.AddForce(new Vector2(dir * roarPushForce, roarPushForce * 0.45f), ForceMode2D.Impulse);
                    }
                }
            }
            yield return null;
        }
        isRoaring = false;
    }

    IEnumerator ChargePhase()
    {
        for (int i = 0; i < 4 && !isDead && !isStunning; i++)
        {
            yield return StartCoroutine(DoCharge());
            yield return new WaitForSeconds(chargePauseTime);
        }
        PlayAnimation(idleAnim);
    }

    IEnumerator DoCharge()
    {
        Transform target = chargeToA ? pointA : pointB;
        chargeToA = !chargeToA;
        PlayAnimation(chargeAnim);

        while (Vector2.Distance(transform.position, target.position) > 0.25f && !isDead)
        {
            transform.position = Vector3.MoveTowards(transform.position, target.position, chargeSpeed * Time.deltaTime);
            Collider2D hit = Physics2D.OverlapCircle(transform.position, chargeRadius, LayerMask.GetMask("Player"));
            if (hit != null)
            {
                PlayerHealth playerHP = hit.GetComponent<PlayerHealth>();
                if (playerHP != null)
                {
                    playerHP.TakeDamage((int)chargeDamage);
                    yield return new WaitForSeconds(0.25f);
                }
            }
            yield return null;
        }
        transform.position = target.position;
        yield return new WaitForSeconds(chargePauseTime);
    }

    void PlayAnimation(string name)
    {
        if (!animator || currentAnim == name) return;
        animator.CrossFade(name, 0.1f);
        currentAnim = name;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, chargeRadius);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, roarPushRadius);
    }
}