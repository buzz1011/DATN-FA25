using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class FireBirdChase : MonoBehaviour
{
    public enum State { Patrol, Chase, Attacking }

    [Header("=== Patrol đường bay ===")]
    public Transform[] patrolPoints;
    public float patrolSpeed = 3f;
    public float patrolArriveThreshold = 0.1f;
    public bool startFacingRight = true;

    [Header("=== Phát hiện Player ===")]
    public LayerMask playerLayer;
    public Transform detectCenter;
    public float detectRadius = 6f;

    [Header("=== Chase GIỮ KHOẢNG CÁCH RỒI MỚI BẮN ===")]
    public float chaseSpeed = 4f;

    [Tooltip("Khoảng cách muốn giữ để bắn (chim sẽ cố đứng quanh tầm này).")]
    public float attackRange = 2.0f;

    [Tooltip("Vùng dao động tránh giật. Ví dụ 0.35 => chỉ bắn khi dist nằm trong [attackRange-tol .. attackRange+tol].")]
    public float keepTolerance = 0.35f;

    [Tooltip("Nếu quá gần (< attackRange - tol) thì có lùi ra xa không?")]
    public bool backOffWhenTooClose = true;

    [Tooltip("Hồi chiêu giữa 2 lần bắn.")]
    public float fireCooldown = 2.5f;

    [Tooltip("Trigger Animator của anim bắn (vẫn dùng anim PhunLua nếu bạn muốn).")]
    public string fireTriggerName = "PhunLua";

    [Tooltip("Đang bắn có đứng im không? (vẫn lùi nếu quá sát, nếu bật backOff).")]
    public bool stopMovingWhileAttacking = true;

    [Header("=== BẮN ĐẠN ===")]
    [Tooltip("Prefab đạn (gắn script FireBirdProjectile).")]
    public GameObject projectilePrefab;

    [Tooltip("Điểm bắn (miệng chim). Nếu trống -> dùng fireVfxObject hoặc chính chim.")]
    public Transform shootPoint;

    public float projectileSpeed = 8f;
    public int projectileDamage = 10;
    public Vector2 aimOffset = new Vector2(0f, 0.6f);

    [Header("=== VFX miệng (tuỳ chọn) ===")]
    public GameObject fireVfxObject;
    public float fireAutoOffDelay = 0.35f;

    [Header("Debug")]
    public bool drawGizmos = true;

    private Animator anim;
    private State state = State.Patrol;
    private int patrolIndex = 0;
    private Transform player;
    private float nextFireTime = 0f;
    private Coroutine fireCo;

    private void Awake()
    {
        anim = GetComponent<Animator>();

        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * (startFacingRight ? 1 : -1);
        transform.localScale = s;

        if (detectCenter == null) detectCenter = transform;

        if (fireVfxObject != null) fireVfxObject.SetActive(false);

        if (shootPoint == null && fireVfxObject != null)
            shootPoint = fireVfxObject.transform;
    }

    private void Update()
    {
        // auto tìm player theo tag
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        switch (state)
        {
            case State.Patrol:
                HandlePatrol();
                DetectPlayer();
                break;

            case State.Chase:
                HandleChaseKeepDistance();
                break;

            case State.Attacking:
                HandleAttackingKeepDistance();
                break;
        }
    }

    #region PATROL
    void HandlePatrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;

        Transform target = patrolPoints[patrolIndex];
        Vector3 toTarget = target.position - transform.position;

        if (toTarget.magnitude <= patrolArriveThreshold)
        {
            patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
            return;
        }

        Vector3 dir = toTarget.normalized;
        transform.position += dir * patrolSpeed * Time.deltaTime;

        if (dir.x > 0.01f) FaceDirection(1);
        else if (dir.x < -0.01f) FaceDirection(-1);
    }
    #endregion

    #region DETECT
    void DetectPlayer()
    {
        if (player == null) return;
        if (playerLayer == 0) return;

        Vector2 center = detectCenter.position;
        Collider2D hit = Physics2D.OverlapCircle(center, detectRadius, playerLayer);
        if (hit != null && hit.transform == player)
            state = State.Chase;
    }

    bool IsPlayerInDetectZone()
    {
        if (player == null || playerLayer == 0) return false;
        Vector2 center = detectCenter.position;
        Collider2D hit = Physics2D.OverlapCircle(center, detectRadius, playerLayer);
        return hit != null && hit.transform == player;
    }
    #endregion

    #region CHASE: GIỮ TẦM RỒI MỚI BẮN
    void HandleChaseKeepDistance()
    {
        if (player == null)
        {
            state = State.Patrol;
            return;
        }

        // Player ra khỏi vùng detect -> về patrol
        if (!IsPlayerInDetectZone())
        {
            state = State.Patrol;
            return;
        }

        Vector3 toPlayer = player.position - transform.position;
        float dist = toPlayer.magnitude;

        // quay mặt
        if (toPlayer.x > 0.01f) FaceDirection(1);
        else if (toPlayer.x < -0.01f) FaceDirection(-1);

        float farLimit = attackRange + keepTolerance;
        float nearLimit = Mathf.Max(0.05f, attackRange - keepTolerance);

        // Quá xa -> tiến lại gần đến đúng tầm
        if (dist > farLimit)
        {
            transform.position += toPlayer.normalized * chaseSpeed * Time.deltaTime;
            return;
        }

        // Quá gần -> lùi ra để giữ tầm (nếu bật)
        if (dist < nearLimit)
        {
            if (backOffWhenTooClose)
                transform.position += (-toPlayer).normalized * chaseSpeed * Time.deltaTime;
            return;
        }

        // Đang ở đúng "vùng bắn" -> mới trigger anim bắn (nếu hết cooldown)
        if (Time.time >= nextFireTime)
            StartAttack();
    }
    #endregion

    #region ATTACKING: đang bắn vẫn giữ tầm (đỡ dí sát)
    void HandleAttackingKeepDistance()
    {
        if (player == null)
        {
            state = State.Patrol;
            return;
        }

        Vector3 toPlayer = player.position - transform.position;
        float dist = toPlayer.magnitude;

        if (toPlayer.x > 0.01f) FaceDirection(1);
        else if (toPlayer.x < -0.01f) FaceDirection(-1);

        float farLimit = attackRange + keepTolerance;
        float nearLimit = Mathf.Max(0.05f, attackRange - keepTolerance);

        if (stopMovingWhileAttacking)
        {
            // đứng im nhưng vẫn lùi nếu quá sát
            if (dist < nearLimit && backOffWhenTooClose)
                transform.position += (-toPlayer).normalized * chaseSpeed * Time.deltaTime;
            return;
        }

        // vừa bắn vừa giữ tầm
        if (dist > farLimit)
            transform.position += toPlayer.normalized * chaseSpeed * Time.deltaTime;
        else if (dist < nearLimit && backOffWhenTooClose)
            transform.position += (-toPlayer).normalized * chaseSpeed * Time.deltaTime;
    }

    void StartAttack()
    {
        state = State.Attacking;
        nextFireTime = Time.time + fireCooldown;

        if (!string.IsNullOrEmpty(fireTriggerName))
            anim.SetTrigger(fireTriggerName);
    }
    #endregion

    #region Animation Events (Spawn đạn ở AE_FireOn)
    public void AE_FireOn()
    {
        // bật VFX miệng (tuỳ chọn)
        if (fireVfxObject != null)
        {
            fireVfxObject.SetActive(true);

            if (fireAutoOffDelay > 0f)
            {
                if (fireCo != null) StopCoroutine(fireCo);
                fireCo = StartCoroutine(CoAutoOff());
            }
        }

        // spawn đạn
        ShootProjectileAtPlayer();
    }

    void ShootProjectileAtPlayer()
    {
        if (projectilePrefab == null) return;
        if (player == null) return;

        Transform sp = (shootPoint != null) ? shootPoint : transform;

        Vector2 start = sp.position;
        Vector2 target = (Vector2)player.position + aimOffset;
        Vector2 dir = target - start;
        if (dir.sqrMagnitude < 0.0001f) dir = Vector2.right;

        GameObject go = Instantiate(projectilePrefab, start, Quaternion.identity);

        // set hướng xoay (nếu sprite cần)
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        go.transform.rotation = Quaternion.Euler(0f, 0f, angle);

        var proj = go.GetComponent<FireBirdProjectile>();
        if (proj != null)
        {
            proj.damage = projectileDamage;
            proj.Launch(dir.normalized, projectileSpeed);
            return;
        }

        // fallback nếu prefab chưa có FireBirdProjectile
        Rigidbody2D rb = go.GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.linearVelocity = dir.normalized * projectileSpeed;
    }

    IEnumerator CoAutoOff()
    {
        yield return new WaitForSeconds(fireAutoOffDelay);
        if (fireVfxObject != null) fireVfxObject.SetActive(false);
        fireCo = null;
    }

    public void AE_FireOff()
    {
        if (fireVfxObject != null) fireVfxObject.SetActive(false);
        if (fireCo != null) { StopCoroutine(fireCo); fireCo = null; }
    }

    public void AE_FireAttackEnd()
    {
        // kết thúc anim -> quay lại chase nếu còn detect
        state = IsPlayerInDetectZone() ? State.Chase : State.Patrol;
    }
    #endregion

    #region Helper
    void FaceDirection(int dirSign)
    {
        if (dirSign == 0) return;
        Vector3 s = transform.localScale;
        float absX = Mathf.Abs(s.x);
        s.x = absX * (dirSign > 0 ? 1 : -1);
        transform.localScale = s;
    }
    #endregion

    private void OnDrawGizmosSelected()
    {
        if (!drawGizmos) return;

        Transform dc = detectCenter != null ? detectCenter : transform;

        Gizmos.color = new Color(1f, 0f, 1f, 0.4f);
        Gizmos.DrawWireSphere(dc.position, detectRadius);

        Gizmos.color = new Color(1f, 0.5f, 0f, 0.7f);
        Gizmos.DrawWireSphere(dc.position, attackRange);
    }
}
