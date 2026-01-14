using UnityEngine;
using System.Collections;

public class OptimizedEnemyAI2D : MonoBehaviour
{
    private enum EnemyState
    {
        Idle,
        Chase,
        AlertAndDelay,
        ReturnToStart
    }

    [Header("1. Cài đặt Phạm vi & Tốc độ")]
    [SerializeField] private float chaseRange = 5f;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float returnSpeed = 3f;
    [SerializeField] private float delayTimeBeforeReturn = 1f;
    private const float ARRIVAL_DISTANCE = 0.2f;

    [Header("2. Animation")]
    [SerializeField] private Animator animator;
    private int idleHash, walkHash, attackTriggerHash;

    [Header("3. Tham chiếu & Trạng thái")]
    private Transform playerTransform;
    private Rigidbody2D rb; // Tham chiếu đến Rigidbody2D
    private Vector3 startPosition;
    private EnemyState currentState = EnemyState.Idle;
    private const string PLAYER_TAG = "Player";
    private float distanceToPlayer;
    private bool isAttacking = false; // Cờ kiểm soát trạng thái tấn công

    [Header("4. Cài đặt Tấn công & Cooldown")]
    [SerializeField] private float attackCooldown = 2f;
    [SerializeField] private float lungeDistance = 2f;
    [SerializeField] private float lungeDuration = 0.2f;
    private float attackTimer;

    private void Awake()
    {
        FindPlayerDynamically();
    }

    [System.Obsolete]
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position;

        idleHash = Animator.StringToHash("idle");
        walkHash = Animator.StringToHash("chay");
        attackTriggerHash = Animator.StringToHash("attack");

        ChangeState(EnemyState.Idle);
    }

    [System.Obsolete]
    private void Update()
    {
        if (playerTransform == null)
        {
            FindPlayerDynamically();
            return;
        }

        if (attackTimer > 0)
        {
            attackTimer -= Time.deltaTime;
        }

        distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

        HandleStateLogic();
    }

    [System.Obsolete]
    private void HandleStateLogic()
    {
        switch (currentState)
        {
            case EnemyState.Idle:
                if (distanceToPlayer <= chaseRange)
                {
                    ChangeState(EnemyState.Chase);
                }
                break;

            case EnemyState.Chase:
                if (distanceToPlayer > chaseRange)
                {
                    ChangeState(EnemyState.AlertAndDelay);
                }
                else
                {
                    ChasePlayer();
                }
                break;

            case EnemyState.ReturnToStart:
                ReturnToStartPosition();
                break;
        }
    }

    [System.Obsolete]
    private void ChangeState(EnemyState newState)
    {
        if (currentState == newState) return;

        StopAllCoroutines();
        currentState = newState;

        animator.SetBool(idleHash, false);
        animator.SetBool(walkHash, false);

        switch (newState)
        {
            case EnemyState.Idle:
                animator.SetBool(idleHash, true);
                break;

            case EnemyState.Chase:
            case EnemyState.ReturnToStart:
                if (rb != null && rb.isKinematic)
                {
                    rb.isKinematic = false;
                }

                if (newState == EnemyState.ReturnToStart)
                {
                    animator.SetBool(walkHash, true);
                }
                break;

            case EnemyState.AlertAndDelay:
                animator.SetBool(idleHash, true);
                StartCoroutine(AlertAndDelayRoutine());
                break;
        }
    }

    private void SetFacingDirection(float targetX)
    {
        float currentScaleX = transform.localScale.x;
        float baseScaleX = Mathf.Abs(currentScaleX);

        if (targetX < transform.position.x) // Mục tiêu ở bên trái
        {
            if (currentScaleX < 0)
            {
                transform.localScale = new Vector3(baseScaleX, transform.localScale.y, transform.localScale.z);
            }
        }
        else if (targetX > transform.position.x) // Mục tiêu ở bên phải
        {
            if (currentScaleX > 0)
            {
                transform.localScale = new Vector3(-baseScaleX, transform.localScale.y, transform.localScale.z);
            }
        }
    }

    private void ChasePlayer()
    {
        SetFacingDirection(playerTransform.position.x);

        if (distanceToPlayer <= attackRange)
        {
            if (attackTimer <= 0 && !isAttacking)
            {
                attackTimer = attackCooldown;
                isAttacking = true;

                animator.SetBool(walkHash, false);
                animator.SetTrigger(attackTriggerHash);
            }
            else
            {
                animator.SetBool(walkHash, false);
                animator.SetBool(idleHash, true);
            }
        }
        else
        {
            // Đảm bảo vận tốc X do vật lý bị loại bỏ, chỉ giữ vận tốc Y (trọng lực)
            if (rb != null)
            {
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            }

            // Tạo vị trí đích CHỈ VỚI TRỤC X của Player
            Vector3 targetPositionXOnly = new Vector3(
                playerTransform.position.x,
                transform.position.y,
                transform.position.z
            );

            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPositionXOnly, // khóa y
                moveSpeed * Time.deltaTime
            );

            animator.SetBool(walkHash, true);
            animator.SetBool(idleHash, false);
        }
    }

    [System.Obsolete]
    private IEnumerator AlertAndDelayRoutine()
    {
        yield return new WaitForSeconds(delayTimeBeforeReturn);

        float distanceAfterDelay = Vector3.Distance(transform.position, playerTransform.position);

        if (distanceAfterDelay > chaseRange)
        {
            ChangeState(EnemyState.ReturnToStart);
        }
        else
        {
            ChangeState(EnemyState.Chase);
        }
    }

    [System.Obsolete]
    private void ReturnToStartPosition()
    {
        float horizontalDistance = Mathf.Abs(transform.position.x - startPosition.x);

        if (horizontalDistance < ARRIVAL_DISTANCE)
        {
            if (rb != null) // xử lý lỗi enemy nhảy tưng khi về điểm xuất phát
            {
                rb.linearVelocity = Vector2.zero;
                transform.position = new Vector3(startPosition.x, transform.position.y, transform.position.z);
                rb.isKinematic = true;
            }

            ChangeState(EnemyState.Idle);
            return;
        }

        if (rb != null && rb.isKinematic)
        {
            rb.isKinematic = false;
        }
        if (rb != null)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }

        SetFacingDirection(startPosition.x);

        // Tạo vị trí đích CHỈ VỚI TRỤC X của điểm xuất phát
        Vector3 startPositionXOnly = new Vector3(
            startPosition.x,
            transform.position.y,
            transform.position.z
        );

        // Di chuyển chỉ trên trục X
        transform.position = Vector3.MoveTowards(
            transform.position,
            startPositionXOnly,
            returnSpeed * Time.deltaTime
        );
    }

    private void FindPlayerDynamically()
    {
        GameObject player = GameObject.FindGameObjectWithTag(PLAYER_TAG);
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    public void LungeForward()
    {
        if (playerTransform == null)
            return;

        StartCoroutine(PerformLunge());
    }

    private IEnumerator PerformLunge()
    {
        Vector3 startPos = transform.position;
        SetFacingDirection(playerTransform.position.x);
        Vector3 lungeTarget = Vector3.MoveTowards(startPos, playerTransform.position, lungeDistance);

        // Giới hạn cú lao chỉ trên trục X (giữ nguyên Y hiện tại)
        lungeTarget.y = startPos.y;
        lungeTarget.z = startPos.z;

        float elapsed = 0f;

        while (elapsed < lungeDuration)
        {
            transform.position = Vector3.Lerp(startPos, lungeTarget, elapsed / lungeDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = lungeTarget;
    }
    public void EndAttack()
    {
        isAttacking = false;
    }
}

/*
    enemy đứng yên tại chỗ, khi player vào trong phạm vi chase thì enemy chạy theo player,
    khi player ra khỏi phạm vi chase thì enemy đứng yên 1 lúc rồi chạy về điểm xuất phát ban đầu.
    enemy chỉ di chuyển trên trục x, không di chuyển trên trục y.
    enemy có thể tấn công player khi ở trong phạm vi attack, có thời gian hồi chiêu giữa các lần tấn công.
    enemy có thể lướt tới phía trước khi tấn công.
    enemy có thể tìm player động khi player xuất hiện trong scene.
    enemy có thể bị giết khi máu <= 0, khi chết thì chơi animation chết, vô hiệu hóa AI, collider, rigidbody2D và hủy gameObject sau 1 khoảng thời gian.

*/