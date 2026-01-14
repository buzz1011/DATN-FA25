using UnityEngine;
using System.Collections;

public class BossPatrolAndDetect : MonoBehaviour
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

    [Header("Phase 2 Charge Skill")]
    public float phase2ChargeSpeed = 14f;
    public float phase2ChargePrepareTime = 1f;
    public float phase2ChargeStopTime = 1f;
    public float phase2ChargeRange = 0.3f;
    public int phase2ChargeCount = 2;   // Lao 2 lần

    [Header("Phase 2 Attack3 Settings")]
    public float attack3Duration = 1.5f; // thời gian chạy animation Attack3

    [Header("Spike Settings")]
    public GameObject spikePrefab;      // Prefab gai
    public float spikeRiseHeight = 2f;  // Chiều cao gai nhô lên
    public float spikeRiseSpeed = 5f;   // Tốc độ nhô lên
    public float spikeDuration = 0.5f;  // Thời gian tồn tại trước khi lún xuống

    [Header("Spike Ground Points")]
    public Transform spikePointLeft;
    public Transform spikePointRight;

    [HideInInspector] public bool isPhase2 = false;
    [HideInInspector] public bool isAttacking = false;

    private bool playerDetected = false;
    private bool isWaiting = false;
    private float originalScaleX;
    private Animator anim;
    private bool patrolGoingLeft = true;
    private Vector3 targetPoint;
    private Vector3 patrolReturnPoint;
    private Coroutine shootingRoutine;

    public bool isDead = false;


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
        if (isDead) return;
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
     public void StopAllBossActions()
    {
        StopAllCoroutines();
        // Tắt tất cả trigger attack để animation không lặp lại
        if (anim != null)
        {
            anim.SetBool("attack1", false);
            anim.SetBool("attack2", false);
            anim.SetBool("attack3", false); ;
            anim.SetTrigger("idle2");
        }

      
    }
    void DetectPlayer()
    {
        if (player == null) return;
        playerDetected = Vector2.Distance(transform.position, player.position) <= detectRange;
    }

    // ---------------- PATROL -----------------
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

    // ---------------- FACE PLAYER -----------------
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

    // ---------------- SHOOT -----------------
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

    // ---------------- ATTACK SEQUENCE -----------------
    IEnumerator AttackSequence()
    {
        isAttacking = true;
        patrolReturnPoint = transform.position;

        // Bay tới attackPoint
        anim.SetBool("isFlying", true);
        while (Vector2.Distance(transform.position, attackPoint.position) > 0.2f)
        {
            FacePlayer();
            transform.position = Vector3.MoveTowards(transform.position, attackPoint.position, attackMoveSpeed * Time.deltaTime);
            yield return null;
        }

        // --------------------------
        //       ATTACK 1
        // --------------------------
        anim.SetBool("isFlying", false);
        anim.SetBool("attack1", true);

        float timer = 0f;
        float faceDuration = 1.3f;   // Thời gian quay mặt theo player

        while (timer < attackDuration)
        {
            timer += Time.deltaTime;

            // FacePlayer trong 1.5s đầu
            if (timer <= faceDuration)
            {
                FacePlayer();
            }

            yield return null;
        }

        anim.SetBool("attack1", false);

        // --------------------------
        //     BAY VỀ VỊ TRÍ CŨ
        // --------------------------
        anim.SetBool("isFlying", true);
        while (Vector2.Distance(transform.position, patrolReturnPoint) > 0.2f)
        {
            transform.position = Vector3.MoveTowards(transform.position, patrolReturnPoint, patrolSpeed * Time.deltaTime);
            yield return null;
        }

        // Attack2
        yield return StartCoroutine(Attack2Sequence());

        anim.SetBool("isFlying", true);
        isAttacking = false;
    }

    IEnumerator Attack2Sequence()
    {
        yield return new WaitForSeconds(1f);

        // PART 1: LEFT
        anim.SetBool("isFlying", true);
        while (Vector2.Distance(transform.position, pointAttackLeft.position) > 0.2f)
        {
            FacePlayer();
            transform.position = Vector3.MoveTowards(transform.position, pointAttackLeft.position, attack2MoveSpeed * Time.deltaTime);
            yield return null;
        }

        anim.SetBool("isFlying", false);
        anim.SetBool("attack2", true);

        // Rotate firePointLeft
        IEnumerator RotateFirePointZ(Transform fp, float minZ, float maxZ)
        {
            bool goingUp = true;
            while (true)
            {
                Vector3 rot = fp.localEulerAngles;
                if (rot.z > 180f) rot.z -= 360f;

                if (goingUp)
                {
                    rot.z += 30f * Time.deltaTime;
                    if (rot.z >= maxZ) goingUp = false;
                }
                else
                {
                    rot.z -= 30f * Time.deltaTime;
                    if (rot.z <= minZ) goingUp = true;
                }

                fp.localEulerAngles = rot;
                yield return null;
            }
        }

        Coroutine rotateLeft = StartCoroutine(RotateFirePointZ(firePointLeft, -140f, -115f));
        StartShooting(ShootFirePoint(firePointLeft));
        yield return new WaitForSeconds(attack2Duration);
        StopShooting();
        StopCoroutine(rotateLeft);
        anim.SetBool("attack2", false);

        // PART 2: RIGHT
        anim.SetBool("isFlying", true);
        while (Vector2.Distance(transform.position, pointAttackRight.position) > 0.2f)
        {
            FacePlayer();
            transform.position = Vector3.MoveTowards(transform.position, pointAttackRight.position, attack2MoveSpeed * Time.deltaTime);
            yield return null;
        }

        anim.SetBool("isFlying", false);
        anim.SetBool("attack2", true);
        Coroutine rotateRight = StartCoroutine(RotateFirePointZ(firePointRight, 115f, 150f));
        StartShooting(ShootFirePoint(firePointRight));
        yield return new WaitForSeconds(attack2Duration);
        StopShooting();
        StopCoroutine(rotateRight);
        anim.SetBool("attack2", false);

        // PART 3: RIGHT → LEFT + thả bom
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

    public void StartPhase2()
    {
        Debug.Log("Boss: Phase 2 bắt đầu!");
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
        int attack2CycleCount = 0;

        while (true)
        {
            // Bay lên điểm attack hiện tại
            anim.SetBool("isFlying", true);
            while (Vector2.Distance(transform.position, currentAttackPoint.position) > 0.2f)
            {
                FacePlayer();
                transform.position = Vector3.MoveTowards(transform.position, currentAttackPoint.position, attack2MoveSpeed * Time.deltaTime);
                yield return null;
            }

            // Chuẩn bị tấn công
            anim.SetBool("isFlying", false);
            anim.SetBool("attack2", true);
            yield return new WaitForSeconds(phase2ChargePrepareTime);

            // Lao xuống player 2 lần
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

            attack2CycleCount++;

            // Nếu boss vừa hoàn tất Skill 1 (2 lần từ right) thì bắt đầu Skill 2 Attack3
            if (currentAttackPoint == pointAttackRight && attack2CycleCount >= 2)
            {
                yield return StartCoroutine(Phase2Skill2_Attack3());
                attack2CycleCount = 0;
            }

            // Chuyển điểm attack sang bên kia
            currentAttackPoint = (currentAttackPoint == pointAttackLeft) ? pointAttackRight : pointAttackLeft;
            anim.SetBool("isFlying", false);
            anim.SetTrigger("idle2");
        }
    }

    // Skill 2 Phase2: Attack3
    IEnumerator Phase2Skill2_Attack3()
    {
        for (int i = 0; i < 2; i++)
        {
            Transform targetPoint = (i % 2 == 0) ? pointAttackLeft : pointAttackRight;

            anim.SetBool("isFlying", true);
            while (Vector2.Distance(transform.position, targetPoint.position) > 0.2f)
            {
                FacePlayer();
                transform.position = Vector3.MoveTowards(transform.position, targetPoint.position, attack2MoveSpeed * Time.deltaTime);
                yield return null;
            }

            FacePlayer();
            anim.SetBool("isFlying", false);
            anim.SetBool("attack3", true);

            // Spike sẽ xuất hiện nhờ animation event
            yield return new WaitForSeconds(attack3Duration);

            anim.SetBool("attack3", false);
        }
    }
    IEnumerator SpawnSpike(Vector3 position)
    {
        GameObject spike = Instantiate(spikePrefab, position, Quaternion.identity);

        // Tìm child SpikeBody
        Transform body = spike.transform.Find("SpikeBody");
        if (body == null)
        {
            Debug.LogError("SpikePrefab thiếu child tên 'SpikeBody'");
            yield break;
        }

        // Spike giữ nguyên scale, chỉ scale "body"
        Vector3 originalScale = body.localScale;
        body.localScale = new Vector3(originalScale.x, 0f, originalScale.z);

        // Nhô lên
        while (body.localScale.y < originalScale.y)
        {
            float newY = body.localScale.y + spikeRiseSpeed * Time.deltaTime;
            body.localScale = new Vector3(originalScale.x, Mathf.Min(newY, originalScale.y), originalScale.z);
            yield return null;
        }

        // Giữ spike tồn tại
        yield return new WaitForSeconds(spikeDuration);

        // Lún xuống
        while (body.localScale.y > 0f)
        {
            float newY = body.localScale.y - spikeRiseSpeed * Time.deltaTime;
            body.localScale = new Vector3(originalScale.x, Mathf.Max(newY, 0f), originalScale.z);
            yield return null;
        }

        Destroy(spike);
    }

    // Hàm cho Animation Event của Attack3
    public void AnimationEvent_SpawnSpike()
    {
        // Kiểm tra boss đang ở gần điểm nào hơn
        float distLeft = Vector2.Distance(transform.position, pointAttackLeft.position);
        float distRight = Vector2.Distance(transform.position, pointAttackRight.position);

        Transform chosenSpikePoint = (distLeft < distRight) ? spikePointLeft : spikePointRight;

        Debug.Log("Spawn Spike at: " + chosenSpikePoint.name);

        StartCoroutine(SpawnSpike(chosenSpikePoint.position));
    }
   
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectRange);
    }
}
