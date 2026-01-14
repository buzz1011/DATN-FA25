/*
    Logic điều khiển hành vi của quái Bubblebee:
    - Tuần tra trong một bán kính nhất định quanh điểm "nhà"
    - Phát hiện và truy đuổi người chơi khi vào bán kính phát hiện
    - Giữ khoảng cách tối thiểu với người chơi khi truy đuổi
*/
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CircleCollider2D))]
public class BubblebeeBehavior : MonoBehaviour
{
    [Header("Cài đặt Tuần tra (Patrol)")]
    [Tooltip("Tốc độ bay tối đa khi tuần tra")]
    public float patrolSpeed = 2f;
    [Tooltip("Bán kính của khu vực tuần tra")]
    public float patrolRadius = 5f;
    [Tooltip("Sức 'bẻ lái' của quái, càng cao 'cua' càng gắt")]
    public float patrolSteerStrength = 1.0f;
    [Tooltip("Sức mạnh kéo quái về 'nhà' nếu bay quá xa")]
    public float returnHomeForce = 1.0f;
    [Tooltip("Khoảng cách tối thiểu để quái 'chán' và đổi điểm tuần tra mới")]
    public float patrolTargetDistanceThreshold = 0.5f;


    [Header("Cài đặt Truy đuổi (Chase)")]
    [Tooltip("Tốc độ khi truy đuổi người chơi")]
    public float chaseSpeed = 5f;
    [Tooltip("Bán kính phát hiện người chơi (PHẢI KHỚP với bán kính của CircleCollider2D)")]
    public float detectionRadius = 7f;
    [Tooltip("Khoảng cách TỐI THIỂU giữ với người chơi (khi gần hơn sẽ lùi lại)")]
    public float minDistanceToPlayer = 3f;
    [Tooltip("Vùng đệm xung quanh khoảng cách tối thiểu để tránh bị 'gật'")]
    public float hoverBuffer = 0.5f;

    // CẬP NHẬT: Thay đổi biến
    [Header("Cài đặt Animation")]
    [Tooltip("Thời gian ở trạng thái bình thường (giây)")]
    public float normalDuration = 5.0f;
    [Tooltip("Thời gian ở trạng thái phình to (giây)")]
    public float bloatedDuration = 2.0f;

    // Biến nội bộ
    private Rigidbody2D rb;
    private Transform playerTransform;
    private Vector2 anchorPoint; // Điểm "nhà" để tính bán kính tuần tra
    private Vector2 currentPatrolTarget;

    // State machine
    private enum EnemyState { PATROLLING, CHASING }
    private EnemyState currentState;

    private CircleCollider2D detectionCollider;

    // Biến cho Animator
    private Animator anim;
    private int bloatedHash; // (Như bạn yêu cầu)
    private float stateChangeTimer;
    private bool isCurrentlyBloated;
    
    private int isChasingHash;
    private int speedHash;
    private BubblebeeHealth healthScript; // Biến này bạn đã khai báo


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0; 
        anchorPoint = transform.position;
        currentState = EnemyState.PATROLLING;
        PickNewPatrolPoint(); 

        detectionCollider = GetComponent<CircleCollider2D>();
        detectionCollider.isTrigger = true;
        detectionCollider.radius = detectionRadius;

        // Khởi tạo Animator
        anim = GetComponentInChildren<Animator>(); 
        if (anim == null)
        {
            Debug.LogError("Không tìm thấy Animator trên Dragonfly hoặc con của nó!");
        }
        
        bloatedHash = Animator.StringToHash("IsBloated"); 
        isChasingHash = Animator.StringToHash("IsChasing");
        speedHash = Animator.StringToHash("Speed");
        
        // Khởi tạo trạng thái ban đầu
        isCurrentlyBloated = false;
        if(anim != null)
        {
            anim.SetBool(bloatedHash, isCurrentlyBloated);
        }
        
        // CẬP NHẬT: Đặt hẹn giờ ban đầu là 5s
        stateChangeTimer = normalDuration; 
        
        // --- MỚI: Lấy component healthScript ---
        healthScript = GetComponent<BubblebeeHealth>();
        if (healthScript == null)
        {
            // Báo lỗi nếu không tìm thấy script máu
            Debug.LogError("Không tìm thấy component BubblebeeHealth!", this.gameObject);
        }
    }

    void Update()
    {
        // Chạy bộ đếm thời gian để đổi trạng thái phình/thường
        HandleBloatStateChange();
    }

    // CẬP NHẬT: Toàn bộ hàm này
    void HandleBloatStateChange()
    {
        if (anim == null) return; // Nếu không có Animator, không làm gì cả

        // 1. Đếm ngược thời gian
        stateChangeTimer -= Time.deltaTime;
        
        // 2. Kiểm tra nếu hết giờ
        if (stateChangeTimer <= 0f)
        {
            // Hết giờ, kiểm tra xem vừa hết trạng thái nào
            
            if (isCurrentlyBloated)
            {
                // Trạng thái "phình to" (2s) VỪA HẾT
                // Bây giờ chuyển về "bình thường"
                isCurrentlyBloated = false;
                anim.SetBool(bloatedHash, false);
                
                // Đặt hẹn giờ cho trạng thái "bình thường" (5 giây)
                stateChangeTimer = normalDuration; 
            }
            else
            {
                // Trạng thái "bình thường" (5s) VỪA HẾT
                // Bây giờ chuyển sang "phình to"
                isCurrentlyBloated = true;
                anim.SetBool(bloatedHash, true);
                
                // Đặt hẹn giờ cho trạng thái "phình to" (2 giây)
                stateChangeTimer = bloatedDuration;
            }
        }
    }

    void FixedUpdate()
    {
        // Quản lý hành vi dựa trên trạng thái hiện tại
        switch (currentState)
        {
            case EnemyState.PATROLLING:
                HandlePatrol();
                break;
            case EnemyState.CHASING:
                HandleChase();
                break;
        }

        if (anim != null)
        {
            anim.SetFloat(speedHash, rb.linearVelocity.magnitude);
        }

        FlipSprite();
    }

    void HandlePatrol()
    {
        if (anim != null)
        {
            anim.SetBool(isChasingHash, false);
        }

        // --- 1. Logic đổi mục tiêu (Target Switching) ---
        if (currentPatrolTarget == Vector2.zero || Vector2.Distance(transform.position, currentPatrolTarget) < patrolTargetDistanceThreshold)
        {
            PickNewPatrolPoint();
        }

        // --- 2. Logic Bẻ lái (Steering) ---
        Vector2 desiredDirection = (currentPatrolTarget - (Vector2)transform.position).normalized;
        Vector2 desiredVelocity = desiredDirection * patrolSpeed;
        Vector2 steerForce = (desiredVelocity - rb.linearVelocity) * patrolSteerStrength;
        rb.AddForce(steerForce);

        // --- 3. Logic "Dây xích" (Leash) ---
        float distanceFromAnchor = Vector2.Distance(transform.position, anchorPoint);
        if (distanceFromAnchor > patrolRadius)
        {
            Vector2 directionToAnchor = (anchorPoint - (Vector2)transform.position).normalized;
            float extraDistance = distanceFromAnchor - patrolRadius; 
            rb.AddForce(directionToAnchor * returnHomeForce * extraDistance);
        }

        // --- 4. Giới hạn tốc độ tối đa ---
        if (rb.linearVelocity.magnitude > patrolSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * patrolSpeed;
        }
    }
    void HandleChase()
    {
        if (anim != null)
        {
            anim.SetBool(isChasingHash, true);
        }

        // Đề phòng trường hợp player bị hủy
        if (playerTransform == null)
        {
            currentState = EnemyState.PATROLLING;
            rb.linearVelocity = Vector2.zero;
            PickNewPatrolPoint();
            return;
        }

        // Tính toán khoảng cách và hướng
        float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);
        Vector2 directionToPlayer = (playerTransform.position - transform.position).normalized;

        // Logic vùng đệm
        if (distanceToPlayer > minDistanceToPlayer + hoverBuffer)
        {
            // 1. Ở quá xa -> TIẾN TỚI
            Vector2 desiredVel = directionToPlayer * chaseSpeed;
            Vector2 steerForce = (desiredVel - rb.linearVelocity) * (patrolSteerStrength * 2f); 
            rb.AddForce(steerForce);
            if (rb.linearVelocity.magnitude > chaseSpeed)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * chaseSpeed;
            }
        }
        else if (distanceToPlayer < minDistanceToPlayer - hoverBuffer)
        {
            // 2. Ở quá gần -> LÙI LẠI
            Vector2 desiredVel = -directionToPlayer * chaseSpeed * 0.8f; 
            Vector2 steerForce = (desiredVel - rb.linearVelocity) * (patrolSteerStrength * 2f);
            rb.AddForce(steerForce);
            float maxRetreatSpeed = chaseSpeed * 0.8f;
            if (rb.linearVelocity.magnitude > maxRetreatSpeed)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * maxRetreatSpeed;
            }
        }
        else
        {
            // 3. Ở trong vùng đệm -> DỪNG LẠI
            rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, Vector2.zero, Time.fixedDeltaTime * 10f);
        }
    }

    void PickNewPatrolPoint()
    {
        Vector2 randomDirection = Random.insideUnitCircle * patrolRadius;
        currentPatrolTarget = anchorPoint + randomDirection;
    }

    void FlipSprite()
    {
        if (Mathf.Abs(rb.linearVelocity.x) > 0.1f)
        {
            float sign = Mathf.Sign(rb.linearVelocity.x);
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x) * sign, transform.localScale.y, transform.localScale.z);
        }
    }

    // --- Phát hiện Player bằng Trigger ---
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerTransform = other.transform; 
            currentState = EnemyState.CHASING; 
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerTransform = null; 
            currentState = EnemyState.PATROLLING;
        }
    }

    // --- Vẽ Gizmos để dễ dàng debug trong Editor ---
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Vector3 anchor = (Application.isPlaying) ? anchorPoint : transform.position;
        Gizmos.DrawWireSphere(anchor, patrolRadius);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, minDistanceToPlayer);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, minDistanceToPlayer + hoverBuffer);
        Gizmos.DrawWireSphere(transform.position, minDistanceToPlayer - hoverBuffer);

        if (Application.isPlaying && currentState == EnemyState.PATROLLING)
        {
            Gizmos.color = Color.white;
            Gizmos.DrawLine(transform.position, currentPatrolTarget);
        }
    }

   
}