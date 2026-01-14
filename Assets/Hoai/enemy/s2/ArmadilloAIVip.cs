using UnityEngine;

public class ArmadilloAI : MonoBehaviour
{
    [Header("Settings")]
    public float patrolRange = 5f;      // Phạm vi tuần tra (5m)
    public float patrolSpeed = 2f;
    public float chaseSpeed = 4f;
    public float attackDashSpeed = 10f; // Tốc độ khi "ủi"
    public float leashPadding = 2f;     // Phạm vi cho phép đi lố (2m)

    [Header("Attack Settings")]
    public float attackTriggerDist = 1f; // Khoảng cách kích hoạt tấn công (1m)
    public float retreatDistance = 1.5f; // Lùi lại xa hơn 1 chút để tránh kẹt trạng thái (1.5m)
    public float attackDuration = 0.5f;  // Thời gian lướt khi ủi

    [Header("References")]
    public Transform playerCheck;       // Kéo Player vào đây hoặc để code tự tìm
    public LayerMask playerLayer;
    
    // Các trạng thái của quái
    private enum State { Patrol, Chase, Attack, Retreat, ReturnHome }
    private State currentState;

    private Rigidbody2D rb;
    private Animator anim;
    private Vector2 startPos;
    private Transform playerTransform;
    private float stateTimer; // Dùng đếm giờ cho hành động ủi

    private bool isFacingRight = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        startPos = transform.position; // Ghi nhớ vị trí ban đầu
        currentState = State.Patrol;
    }

    void Update()
    {
        // Tìm player nếu chưa có
        if (playerTransform == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) playerTransform = p.transform;
        }

        // Điều khiển Animation
        UpdateAnimation();
    }

    void FixedUpdate()
    {
        switch (currentState)
        {
            case State.Patrol:
                HandlePatrol();
                break;
            case State.Chase:
                HandleChase();
                break;
            case State.Attack:
                HandleAttack();
                break;
            case State.Retreat:
                HandleRetreat();
                break;
            case State.ReturnHome:
                HandleReturnHome();
                break;
        }
    }

    // 1. TUẦN TRA
    void HandlePatrol()
    {
        float distFromStart = Vector2.Distance(transform.position, startPos);
        
        // Di chuyển
        rb.linearVelocity = new Vector2((isFacingRight ? 1 : -1) * patrolSpeed, rb.linearVelocity.y);

        // Nếu đi quá biên giới hạn tuần tra (chia đôi vì tính từ tâm) -> Quay đầu
        if (distFromStart > patrolRange / 2)
        {
            Flip();
        }

        // Kiểm tra Player
        if (CanSeePlayer())
        {
            currentState = State.Chase;
        }
    }

    // 2. ĐUỔI THEO
    void HandleChase()
    {
        if (playerTransform == null) return;

        float distToPlayer = Vector2.Distance(transform.position, playerTransform.position);
        float distFromStart = Vector2.Distance(transform.position, startPos);

        // Kiểm tra nếu đi quá xa (5m + 2m) -> Về nhà
        if (distFromStart > (patrolRange / 2 + leashPadding))
        {
            currentState = State.ReturnHome;
            return;
        }

        // Hướng về player
        LookAtTarget(playerTransform.position);

        // Logic tấn công
        if (distToPlayer <= attackTriggerDist)
        {
            stateTimer = attackDuration; // Bắt đầu đếm ngược thời gian ủi
            currentState = State.Attack;
        }
        else
        {
            // Chạy tới player
            MoveTowards(playerTransform.position, chaseSpeed);
        }
    }

    // 3. TẤN CÔNG (ỦI)
    void HandleAttack()
    {
        // Lao thẳng về phía trước với tốc độ cao
        rb.linearVelocity = new Vector2((isFacingRight ? 1 : -1) * attackDashSpeed, rb.linearVelocity.y);
        
        stateTimer -= Time.fixedDeltaTime;
        
        // Hết thời gian ủi -> Chuyển sang lùi
        if (stateTimer <= 0)
        {
            currentState = State.Retreat;
        }
    }

    // 4. LÙI LẠI (Hit & Run)
    void HandleRetreat()
    {
        if (playerTransform == null) 
        {
            currentState = State.Patrol;
            return;
        }

        float distToPlayer = Vector2.Distance(transform.position, playerTransform.position);

        // Quay mặt về phía player để đề phòng, nhưng đi lùi
        LookAtTarget(playerTransform.position); 
        
        // Đi ngược hướng player
        float moveDir = (transform.position.x > playerTransform.position.x) ? 1 : -1;
        rb.linearVelocity = new Vector2(moveDir * patrolSpeed, rb.linearVelocity.y);

        // Nếu đã lùi đủ xa -> Quay lại trạng thái đuổi để tấn công tiếp
        if (distToPlayer >= retreatDistance)
        {
            currentState = State.Chase;
        }
    }

    // 5. QUAY VỀ VỊ TRÍ CŨ
    void HandleReturnHome()
    {
        float distToStart = Vector2.Distance(transform.position, startPos);

        LookAtTarget(startPos);
        MoveTowards(startPos, patrolSpeed);

        // Về đến nơi -> Tiếp tục tuần tra
        if (distToStart < 0.5f)
        {
            currentState = State.Patrol;
        }
    }

    // --- CÁC HÀM HỖ TRỢ ---

    void MoveTowards(Vector2 target, float speed)
    {
        Vector2 direction = (target - (Vector2)transform.position).normalized;
        rb.linearVelocity = new Vector2(direction.x * speed, rb.linearVelocity.y);
    }

    void LookAtTarget(Vector3 target)
    {
        if (target.x > transform.position.x && !isFacingRight) Flip();
        else if (target.x < transform.position.x && isFacingRight) Flip();
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    bool CanSeePlayer()
    {
        if (playerTransform == null) return false;
        float distToPlayer = Vector2.Distance(transform.position, playerTransform.position);
        
        // Chỉ phát hiện nếu player nằm trong tầm nhìn nào đó (ví dụ bằng tầm Chase)
        // Ở đây giả định cứ vào vùng tuần tra là thấy
        return distToPlayer < patrolRange || distToPlayer < 5f; 
    }

    void UpdateAnimation()
    {
        // Giả sử Animator có parameter "IsMoving" (bool) và "IsAttacking" (bool)
        bool isMoving = Mathf.Abs(rb.linearVelocity.x) > 0.1f;
        anim.SetBool("IsMoving", isMoving);
        anim.SetBool("IsAttacking", currentState == State.Attack);
    }

    // Vẽ Gizmos để dễ chỉnh sửa trong Editor
    void OnDrawGizmosSelected()
    {
        if (Application.isPlaying)
            Gizmos.color = Color.green; // Vị trí gốc
            Gizmos.DrawWireSphere(startPos, 0.2f);

        Gizmos.color = Color.yellow; // Phạm vi tuần tra
        Gizmos.DrawWireCube(Application.isPlaying ? (Vector3)startPos : transform.position, new Vector3(patrolRange, 1, 0));

        Gizmos.color = Color.red; // Phạm vi bỏ về (Leash)
        Gizmos.DrawWireCube(Application.isPlaying ? (Vector3)startPos : transform.position, new Vector3(patrolRange + (leashPadding * 2), 1, 0));
    }
}