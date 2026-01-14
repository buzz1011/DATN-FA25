using UnityEngine;
using System.Collections;

public class Boss1PatrolAndDetect : MonoBehaviour
{
    [Header("Target Player")]
    public Transform player;
    public Transform attackPoint;
    public float detectRange = 8f;

    [Header("Patrol Settings")]
    public Transform leftPoint;
    public Transform rightPoint;
    public float patrolSpeed = 2f;

    [Header("Attack1 Settings")]
    public float attackMoveSpeed = 6f;
    public float attackDuration = 4f;

    [Header("Attack2 Settings")]
    public Transform pointAttackLeft;
    public Transform pointAttackRight;
    public float attack2MoveSpeed = 10f;
    public float attack2Duration = 4f;

    [Header("Fire Points")]
    public Transform firePointLeft;
    public Transform firePointRight;
    public Transform firePointMiddle;

    [Header("Bullet Settings")]
    public GameObject bulletPrefab;
    public float bulletSpeed = 12f;
    public float shootRate = 0.2f;

    [HideInInspector] public bool isPhase2 = false;

    private bool playerDetected = false;
    private bool isWaiting = false;
    [HideInInspector] public bool isAttacking = false;

    private float originalScaleX;
    private Animator anim;
    private bool patrolGoingLeft = true;
    private Vector3 targetPoint;
    private Vector3 patrolReturnPoint;
    private Coroutine shootingRoutine;

    [Header("Phase 2 Charge Skill")]
    public float phase2ChargeSpeed = 14f;
    public float phase2ChargePrepareTime = 1f;
    public float phase2ChargeStopTime = 1f;
    public float phase2ChargeRange = 0.3f;
    public int phase2ChargeCount = 2;


    private void Start()
    {
        anim = GetComponent<Animator>();
        originalScaleX = Mathf.Abs(transform.localScale.x);
        targetPoint = leftPoint.position;
        patrolReturnPoint = transform.position;

        Flip(true);
        anim.SetBool("isFlying", true);
    }

    private void Update()
    {
        DetectPlayer();

        if (isAttacking) return;

        if (isPhase2)
        {
            if (!isAttacking)
                StartCoroutine(Phase2Skill_Charge());
            return;
        }

        if (playerDetected)
        {
            FacePlayer();
            StartCoroutine(AttackSequence());
        }
        else
        {
            Patrol();
        }
    }

    void DetectPlayer()
    {
        if (player == null) return;
        playerDetected = Vector2.Distance(transform.position, player.position) <= detectRange;
    }

    // ---------- PATROL ----------
    void Patrol()
    {
        if (isWaiting) return;

        Flip(patrolGoingLeft);
        transform.position = Vector3.MoveTowards(transform.position, targetPoint, patrolSpeed * Time.deltaTime);

        if (Vector2.Distance(transform.position, targetPoint) < 0.1f)
            StartCoroutine(WaitBeforeTurn());
    }

    IEnumerator WaitBeforeTurn()
    {
        isWaiting = true;
        anim.SetBool("isFlying", false);
        anim.SetTrigger("idle");
        yield return new WaitForSeconds(0.5f);

        if (targetPoint == leftPoint.position)
        {
            targetPoint = rightPoint.position;
            patrolGoingLeft = false;
        }
        else
        {
            targetPoint = leftPoint.position;
            patrolGoingLeft = true;
        }

        anim.SetBool("isFlying", true);
        isWaiting = false;
    }

    void FacePlayer()
    {
        if (player == null) return;
        bool faceLeft = player.position.x < transform.position.x;
        Flip(faceLeft);
    }

    void Flip(bool faceLeft)
    {
        Vector3 scale = transform.localScale;
        scale.x = faceLeft ? Mathf.Abs(originalScaleX) : -Mathf.Abs(originalScaleX);
        transform.localScale = scale;
    }

    // ---------- SHOOT ----------
    void Shoot(Transform fp)
    {
        GameObject b = Instantiate(bulletPrefab, fp.position, fp.rotation);
        Rigidbody2D rb = b.GetComponent<Rigidbody2D>();
        rb.linearVelocity = fp.up * bulletSpeed;
    }

    IEnumerator ShootFirePoint(Transform fp)
    {
        while (true)
        {
            Shoot(fp);
            yield return new WaitForSeconds(shootRate);
        }
    }

    void StartShooting(IEnumerator routine)
    {
        if (shootingRoutine != null) StopCoroutine(shootingRoutine);
        shootingRoutine = StartCoroutine(routine);
    }

    void StopShooting()
    {
        if (shootingRoutine != null)
        {
            StopCoroutine(shootingRoutine);
            shootingRoutine = null;
        }
    }

    // ======================================================
    // ATTACK 3 — JUMP DASH TO PLAYER   🔥 (MỚI THÊM)
    // ======================================================
    IEnumerator Attack3_JumpDash()
    {
        if (player == null) yield break;

        anim.SetBool("isFlying", false);
        anim.SetTrigger("jump"); // animator phải có trigger này
        yield return new WaitForSeconds(0.25f);

        Vector3 startPos = transform.position;
        Vector3 targetPos = player.position;
        float dashSpeed = 11f;
        float timer = 0f;
        float maxTime = 1.2f;

        anim.SetBool("isFlying", true);

        while (timer < maxTime && Vector2.Distance(transform.position, targetPos) > 0.2f)
        {
            FacePlayer();
            transform.position = Vector3.MoveTowards(transform.position, targetPos, dashSpeed * Time.deltaTime);
            timer += Time.deltaTime;

            if (Vector2.Distance(transform.position, player.position) <= 1.1f)
            {
                PlayerHealth hp = player.GetComponent<PlayerHealth>();
                if (hp != null) hp.TakeDamage(30);
                break;
            }
            yield return null;
        }

        while (Vector2.Distance(transform.position, startPos) > 0.2f)
        {
            transform.position = Vector3.MoveTowards(transform.position, startPos, patrolSpeed * Time.deltaTime);
            yield return null;
        }
    }

    // ======================================================
    // FULL ATTACK SEQUENCE (Attack1 → Attack3 → Attack2)
    // ======================================================
    IEnumerator AttackSequence()
    {
        isAttacking = true;
        patrolReturnPoint = transform.position;

        // Attack1
        anim.SetBool("isFlying", true);
        while (Vector2.Distance(transform.position, attackPoint.position) > 0.2f)
        {
            FacePlayer();
            transform.position = Vector3.MoveTowards(transform.position, attackPoint.position, attackMoveSpeed * Time.deltaTime);
            yield return null;
        }

        anim.SetBool("isFlying", false);
        anim.SetBool("attack1", true);
        yield return new WaitForSeconds(attackDuration);
        anim.SetBool("attack1", false);

        // 🔥 Attack3 Jump Dash to Player
        yield return StartCoroutine(Attack3_JumpDash());

        // Attack2
        yield return StartCoroutine(Attack2Sequence());

        anim.SetBool("isFlying", true);
        isAttacking = false;
    }

    // ======================================================
    // ATTACK 2 GIỮ NGUYÊN
    // ======================================================
    IEnumerator Attack2Sequence()
    {
        yield return new WaitForSeconds(1f);

        anim.SetBool("isFlying", true);
        while (Vector2.Distance(transform.position, pointAttackLeft.position) > 0.2f)
        {
            FacePlayer();
            transform.position = Vector3.MoveTowards(transform.position, pointAttackLeft.position, attack2MoveSpeed * Time.deltaTime);
            yield return null;
        }

        anim.SetBool("isFlying", false);
        anim.SetBool("attack2", true);

        IEnumerator RotateFirePointZ(Transform fp, float minZ, float maxZ)
        {
            bool goingUp = true;
            while (true)
            {
                Vector3 rot = fp.localEulerAngles;
                if (rot.z > 180f) rot.z -= 360f;

                if (goingUp) { rot.z += 30f * Time.deltaTime; if (rot.z >= maxZ) goingUp = false; }
                else { rot.z -= 30f * Time.deltaTime; if (rot.z <= minZ) goingUp = true; }

                fp.localEulerAngles = rot;
                yield return null;
            }
        }

        Coroutine rotateLeft = StartCoroutine(RotateFirePointZ(firePointLeft, -135f, -115f));
        StartShooting(ShootFirePoint(firePointLeft));
        yield return new WaitForSeconds(attack2Duration);
        StopShooting();
        StopCoroutine(rotateLeft);
        anim.SetBool("attack2", false);

        anim.SetBool("isFlying", true);
        while (Vector2.Distance(transform.position, pointAttackRight.position) > 0.2f)
        {
            FacePlayer();
            transform.position = Vector3.MoveTowards(transform.position, pointAttackRight.position, attack2MoveSpeed * Time.deltaTime);
            yield return null;
        }

        anim.SetBool("isFlying", false);
        anim.SetBool("attack2", true);
        Coroutine rotateRight = StartCoroutine(RotateFirePointZ(firePointRight, 115f, 135f));
        StartShooting(ShootFirePoint(firePointRight));
        yield return new WaitForSeconds(attack2Duration);
        StopShooting();
        StopCoroutine(rotateRight);
        anim.SetBool("attack2", false);

        anim.SetBool("attack2", true);
        Coroutine dropCoroutine = StartCoroutine(DropBombs());
        while (Vector2.Distance(transform.position, pointAttackLeft.position) > 0.2f)
        {
            FacePlayer();
            transform.position = Vector3.MoveTowards(transform.position, pointAttackLeft.position, attack2MoveSpeed * Time.deltaTime);
            yield return null;
        }
        StopCoroutine(dropCoroutine);
        anim.SetBool("attack2", false);
    }

    IEnumerator DropBombs()
    {
        while (true)
        {
            GameObject b = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
            Rigidbody2D rb = b.GetComponent<Rigidbody2D>();
            rb.linearVelocity = Vector2.down * bulletSpeed;
            yield return new WaitForSeconds(shootRate);
        }
    }

    // ======================================================
    // PHASE 2 — GIỮ NGUYÊN
    // ======================================================
    public void StartPhase2()
    {
        isPhase2 = true;
        isAttacking = false;

        StopAllCoroutines();
        StopShooting();

        anim.SetBool("isFlying", false);
        anim.SetBool("attack1", false);
        anim.SetBool("attack2", false);

        anim.SetTrigger("idle2");

        StartCoroutine(Phase2Skill_Charge());
    }
    IEnumerator Phase2Skill_Charge()
    {
        isAttacking = true;
        anim.SetBool("isFlying", false);
        anim.SetTrigger("idle2");
        yield return new WaitForSeconds(1f);

        Transform currentAttackPoint = pointAttackLeft;

        while (true)
        {
            anim.SetBool("isFlying", true);
            while (Vector2.Distance(transform.position, currentAttackPoint.position) > 0.2f)
            {
                FacePlayer();
                transform.position = Vector3.MoveTowards(transform.position, currentAttackPoint.position, attack2MoveSpeed * Time.deltaTime);
                yield return null;
            }

            anim.SetBool("isFlying", false);
            anim.SetBool("attack2", true);
            yield return new WaitForSeconds(phase2ChargePrepareTime);

            for (int i = 0; i < 2; i++)
            {
                FacePlayer();
                Vector3 targetPos = player.position;

                anim.SetBool("isFlying", false);
                anim.SetBool("attack2", true);

                while (Vector2.Distance(transform.position, targetPos) > phase2ChargeRange)
                {
                    transform.position = Vector3.MoveTowards(transform.position, targetPos, phase2ChargeSpeed * Time.deltaTime);
                    yield return null;
                }

                anim.SetTrigger("idle2");
                yield return new WaitForSeconds(phase2ChargeStopTime);
            }

            currentAttackPoint = (currentAttackPoint == pointAttackLeft) ? pointAttackRight : pointAttackLeft;
            anim.SetBool("isFlying", false);
            anim.SetTrigger("idle2");
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectRange);
    }
}
