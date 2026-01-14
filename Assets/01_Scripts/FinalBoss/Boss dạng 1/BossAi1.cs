using UnityEngine;
using System.Collections;
using FirstGearGames.SmoothCameraShaker;

public class BossAi1 : MonoBehaviour
{
    [Header("Player")]
    public Transform player;

    [Header("Boss Settings")]
    public float detectRange = 15f;
    public float stopDistance = 2.5f; // Attack1 range
    public float throwRange = 8f;     // Attack2 range
    public float moveSpeed = 4f;

    [Header("Attack Settings")]
    public float attack1Cooldown = 1.5f;
    public float attack2Cooldown = 2f;

    // =========================
    // ATTACK 3 (LAO TỚI + ĐÈ)
    // =========================
    [Header("Attack3 (Lunge / Grab)")]
    public float attack3Range = 3.5f;      // Tầm kích hoạt Attack3 (gizmos)
    public float attack3Cooldown = 3.5f;   // Hồi chiêu Attack3
    public float attack3Duration = 1.2f;   // Tổng thời gian Attack3
    public float attack3LungeSpeed = 10f;  // Tốc độ lao tới
    public float attack3LungeTime = 0.25f; // Lao tới trong bao lâu đầu animation

    [Header("Attack3 Condition")]
    public float attack3StayTime = 3f;     // Player phải đứng trong gizmos Attack3 bao lâu mới ra đòn

    [Header("Phase 2")]
    public bool isPhase2 = false;

    [Header("Phase 2 Jump")]
    public float jumpSpeed = 12f;
    public float jumpHeight = 3f;
    public float jumpDuration = 0.6f;

    [Header("Phase 2 Control")]
    public float attack2Phase2Duration = 3f;
    private bool phase2Running = false;

    private float a3StayTimer = 0f;
    private bool isAttacking = false;

    [Header("Throw Rock")]
    public GameObject rockPrefab;
    public Transform throwPoint;
    public float rockSpeed = 18f;

    [Header("Components")]
    public Animator animator;

    [Header("Camera Shake (Smooth Camera Shaker)")]
    public ShakeData attack4ShakeData;     // Gán ShakeData cho Attack4
    public bool shakeOnAttack4 = true;

    private static CameraShaker cachedMainShaker;

    private bool isRunning = false;
    private Vector3 originalScale;

    void Awake()
    {
        // ✅ Cache scale sớm để tránh EnterPhase2 chạy trước Start()
        originalScale = transform.localScale;

        // ✅ Cache CameraShaker từ MainCamera (có fallback)
        if (cachedMainShaker == null)
        {
            if (Camera.main != null)
                cachedMainShaker = Camera.main.GetComponent<CameraShaker>();

            if (cachedMainShaker == null)
                cachedMainShaker = FindFirstObjectByType<CameraShaker>(); // Unity 6+
        }
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        // =========================
        // 1) LUÔN CỘNG TIMER ATTACK3 TRƯỚC (kể cả đang đánh)
        // =========================
        bool inAttack3Range = (distance <= attack3Range);

        if (inAttack3Range)
        {
            a3StayTimer += Time.deltaTime;
            if (a3StayTimer > attack3StayTime) a3StayTimer = attack3StayTime; // clamp
        }
        else
        {
            a3StayTimer = 0f;
        }

        // Nếu đang attack → không làm gì thêm (nhưng timer attack3 vẫn được cộng ở trên)
        if (isAttacking) return;

        // =========================
        // 2) NẾU ATTACK3 ĐỦ 3s → ƯU TIÊN CHẠY ATTACK3
        // =========================
        if (!isPhase2 && inAttack3Range && a3StayTimer >= attack3StayTime)
        {
            StopMoving();
            a3StayTimer = 0f;
            StartCoroutine(Attack3());
            return;
        }

        // =========================
        // 3) ATTACK1
        // =========================
        if (!isPhase2 && distance <= stopDistance)
        {
            StopMoving();
            StartCoroutine(Attack1());
            return;
        }

        // =========================
        // 4) ATTACK2
        // =========================
        if (!isPhase2 && distance <= throwRange)
        {
            StopMoving();
            StartCoroutine(Attack2());
            return;
        }

        // =========================
        // 5) MOVE
        // =========================
        if (distance <= detectRange)
            MoveToPlayer();
        else
            StopMoving();
    }

    //==========================================================
    // MOVE
    //==========================================================
    void MoveToPlayer()
    {
        FacePlayer_ByScale();

        Vector3 dir = (player.position - transform.position).normalized;
        dir.y = 0;

        transform.position += dir * moveSpeed * Time.deltaTime;

        if (!isRunning)
        {
            isRunning = true;
            animator.SetBool("IsRunning", true);
        }
    }

    void FacePlayer_ByScale()
    {
        if (player.position.x > transform.position.x)
            transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        else
            transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
    }

    void StopMoving()
    {
        if (isRunning)
        {
            isRunning = false;
            animator.SetBool("IsRunning", false);
        }
    }

    //==========================================================
    // ATTACK 3
    //==========================================================
    IEnumerator Attack3()
    {
        isAttacking = true;
        a3StayTimer = 0f;
        animator.ResetTrigger("Attack1");
        animator.ResetTrigger("Attack2");

        animator.SetTrigger("Attack3");

        float t = 0f;

        while (t < attack3Duration)
        {
            FacePlayer_ByScale();

            if (t < attack3LungeTime && player != null)
            {
                Vector3 target = new Vector3(player.position.x, transform.position.y, transform.position.z);
                transform.position = Vector3.MoveTowards(transform.position, target, attack3LungeSpeed * Time.deltaTime);
            }

            t += Time.deltaTime;
            yield return null;
        }

        yield return new WaitForSeconds(attack3Cooldown);
        isAttacking = false;
    }

    //==========================================================
    // ATTACK 1
    //==========================================================
    IEnumerator Attack1()
    {
        isAttacking = true;

        animator.SetTrigger("Attack1");

        float t = 0;
        float attackDuration = 1f;

        while (t < attackDuration)
        {
            FacePlayer_ByScale();
            t += Time.deltaTime;
            yield return null;
        }

        yield return new WaitForSeconds(attack1Cooldown);
        isAttacking = false;
    }

    //==========================================================
    // ATTACK 2
    //==========================================================
    IEnumerator Attack2()
    {
        isAttacking = true;

        animator.SetTrigger("Attack2");
        FacePlayer_ByScale();

        float t = 0;
        float attackDuration = 1f;

        while (t < attackDuration)
        {
            FacePlayer_ByScale();

            float distance = Vector3.Distance(transform.position, player.position);

            // Player quá gần → hủy Attack2
            if (distance <= stopDistance)
            {
                isAttacking = false;
                yield break;
            }

            // Player chạy ra khỏi tầm ném → hủy Attack2
            if (distance > throwRange)
            {
                isAttacking = false;
                yield break;
            }

            t += Time.deltaTime;
            yield return null;
        }

        yield return new WaitForSeconds(attack2Cooldown);
        isAttacking = false;
    }

    //==========================================================
    // THROW ROCK (ANIMATION EVENT)
    //==========================================================
    public void ThrowRock()
    {
        if (rockPrefab == null || throwPoint == null) return;

        GameObject rock = Instantiate(rockPrefab, throwPoint.position, Quaternion.identity);

        Rigidbody2D rb = rock.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            Vector2 dir = (player.position - throwPoint.position).normalized;
            rb.linearVelocity = dir * rockSpeed;
        }
    }

    //==========================================================
    // PHASE 2
    //==========================================================
    public void EnterPhase2()
    {
        if (isPhase2) return;

        Debug.Log("Boss ENTER PHASE 2");

        isPhase2 = true;

        StopAllCoroutines();
        StopMoving();

        StartCoroutine(Phase2_Loop());
    }

    IEnumerator Phase2_JumpToPlayer()
    {
        isAttacking = true;

        FacePlayer_ByScale();
        animator.SetTrigger("Jump");

        Vector3 startPos = transform.position;
        Vector3 targetPos = new Vector3(player.position.x, startPos.y, startPos.z);

        float t = 0f;

        while (t < jumpDuration)
        {
            float progress = t / jumpDuration;

            float x = Mathf.Lerp(startPos.x, targetPos.x, progress);
            float y = startPos.y + Mathf.Sin(progress * Mathf.PI) * jumpHeight;

            transform.position = new Vector3(x, y, startPos.z);

            t += Time.deltaTime;
            yield return null;
        }

        transform.position = targetPos;

        isAttacking = false;
    }

    IEnumerator Phase2_Loop()
    {
        if (phase2Running) yield break;
        phase2Running = true;

        while (isPhase2)
        {
            yield return StartCoroutine(Phase2_JumpAndAttack4());
            yield return StartCoroutine(Phase2_JumpAndAttack4());
            yield return StartCoroutine(Phase2_Attack2_Only());
        }
    }

    IEnumerator Phase2_Attack2_Only()
    {
        isAttacking = true;

        float timer = 0f;

        while (timer < attack2Phase2Duration)
        {
            animator.SetTrigger("Attack2");
            FacePlayer_ByScale();

            yield return new WaitForSeconds(1f);
            timer += 1f;
        }

        isAttacking = false;
    }

    IEnumerator Phase2_JumpAndAttack4()
    {
        yield return StartCoroutine(Phase2_JumpToPlayer());
        yield return StartCoroutine(Attack4());
    }

    //==========================================================
    // ATTACK 4 + SHAKE
    //==========================================================
    IEnumerator Attack4()
    {
        isAttacking = true;

        for (int i = 0; i < 4; i++)
        {
            float dir = (i % 2 == 0) ? 1f : -1f;

            transform.localScale = new Vector3(
                dir * Mathf.Abs(originalScale.x),
                originalScale.y,
                originalScale.z
            );

            animator.SetTrigger("Attack4");

            // ✅ Rung cam khi bắt đầu mỗi hit Attack4
            DoAttack4Shake();

            yield return new WaitForSeconds(0.5f);
        }

        isAttacking = false;
    }

    // (Tuỳ chọn) gọi bằng Animation Event tại frame impact cho chuẩn nhịp
    public void ShakeAttack4Event()
    {
        DoAttack4Shake();
    }

    void DoAttack4Shake()
    {
        if (!shakeOnAttack4) return;
        if (attack4ShakeData == null) return;

        // ✅ Nếu camera spawn trễ / đổi scene → tự recache
        if (cachedMainShaker == null)
        {
            if (Camera.main != null)
                cachedMainShaker = Camera.main.GetComponent<CameraShaker>();

            if (cachedMainShaker == null)
                cachedMainShaker = FindFirstObjectByType<CameraShaker>();
        }

        if (cachedMainShaker == null) return;

        cachedMainShaker.Shake(attack4ShakeData);
    }

    //==========================================================
    // GIZMOS
    //==========================================================
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRange);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, throwRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, stopDistance);

        Gizmos.color = new Color(1f, 0.2f, 1f, 1f);
        Gizmos.DrawWireSphere(transform.position, attack3Range);
    }
}
