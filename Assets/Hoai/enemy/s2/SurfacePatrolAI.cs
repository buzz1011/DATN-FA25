using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(EnemyHealth1))]
public class SurfacePatrolAI : MonoBehaviour
{
    [Header("Patrol Points")]
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [Tooltip("Khoảng cách 'đủ gần' để đổi mục tiêu")]
    [SerializeField] private float targetThreshold = 0.5f;

    [Header("Movement (Sticking)")]
    [SerializeField] private float speed = 2f;
    [SerializeField] private LayerMask groundLayer;
    [Tooltip("Tốc độ bọ xoay để bám vào góc")]
    [SerializeField] private float rotationSpeed = 10f;
    [Tooltip("Khoảng cách raycast tìm đất (từ tâm bọ)")]
    [SerializeField] private float groundCheckDistance = 1f;

    [Header("Physics")]
    [Tooltip("Trọng lực khi chết (để rơi xuống)")]
    [SerializeField] private float fallGravityScale = 2f;
    [Tooltip("Thời gian chờ trước khi biến mất (sau khi chết)")]
    [SerializeField] private float destroyDelay = 2f;

    [Header("Defense State")]
    [SerializeField] private float defenseDuration = 3f;

    // Components
    private Rigidbody2D rb;
    private Animator animator;
    private EnemyHealth healthSystem;

    // State
    private bool canMove = true;
    private Transform currentTarget;
    private float originalGravityScale; // Lưu lại trọng lực gốc
    private bool isDead = false;

    // Animator Hashes
    private int khienTankHash;
    private int dieHash;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        healthSystem = GetComponent<EnemyHealth>();

        // Cấu hình vật lý cho BÁM TƯỜNG
        originalGravityScale = rb.gravityScale;
        rb.gravityScale = 0; // TẮT trọng lực khi sống
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.freezeRotation = true; // Script sẽ xoay = transform
    }

    void OnEnable()
    {
        if (healthSystem != null)
        {
            healthSystem.OnTakeDamage += EnterDefenseState;
            healthSystem.OnDied += OnDeath;
        }
    }

    void Start()
    {
        if (pointA == null || pointB == null)
        {
            Debug.LogError("Vui lòng gán Point A và Point B!");
            canMove = false;
            return;
        }

        // Bắt đầu tại A, mục tiêu là B
        transform.position = pointA.position;
        currentTarget = pointB; 

        khienTankHash = Animator.StringToHash("khien");
        dieHash = Animator.StringToHash("die");
    }

    void FixedUpdate()
    {
        if (!canMove)
        {
            // Xử lý khi bị dừng (phòng thủ hoặc chết)
            HoldPosition();
            return;
        }

        PatrolAndStick();
    }

    /// <summary>
    /// Logic chính: Tuần tra A-B VÀ Bám tường
    /// </summary>
    private void PatrolAndStick()
    {
        // --- 1. KIỂM TRA BÁM TƯỜNG (RAYCAST) ---
        // Bắn một tia ray TỪ DƯỚI CHÂN con bọ (relative -transform.up)
        RaycastHit2D hit = Physics2D.Raycast(transform.position, -transform.up, groundCheckDistance, groundLayer);

        if (hit.collider == null)
        {
            // Mất dấu đất -> Dừng lại (hoặc bạn có thể cho nó rơi)
            rb.linearVelocity = Vector2.zero; 
            return;
        }

        // --- 2. LOGIC XOAY (BÁM VÀO BỀ MẶT) ---
        // Xoay con bọ để nó bám song song với mặt đất
        Quaternion targetRotation = Quaternion.FromToRotation(transform.up, hit.normal) * transform.rotation;
        // Dùng Slerp để xoay mượt mà khi qua góc cua
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);

        // --- 3. LOGIC TUẦN TRA (PATROL) ---
        // Kiểm tra xem đã đến gần mục tiêu chưa
        float distanceToTarget = Vector2.Distance(transform.position, currentTarget.position);
        if (distanceToTarget < targetThreshold)
        {
            // Đổi mục tiêu
            currentTarget = (currentTarget == pointA) ? pointB : pointA;
        }

        // --- 4. LOGIC DI CHUYỂN & LẬT SPRITE ---
        // Xác định hướng "phía trước" của con bọ so với mục tiêu
        Vector2 directionToTarget = (currentTarget.position - transform.position).normalized;
        float dot = Vector2.Dot(transform.right, directionToTarget);

        float moveDirection = 0f;
        
        // Cần biết mặt bọ đang hướng về bên phải hay trái so với mục tiêu
        if (dot > 0.1f) // Mục tiêu ở "phía trước" (bên phải)
        {
            moveDirection = 1f;
        }
        else if (dot < -0.1f) // Mục tiêu ở "phía sau" (bên trái)
        {
            moveDirection = -1f;
        }
        else
        {
            // Đang đi thẳng vào mục tiêu, không cần lật
            moveDirection = 1f;
        }
        
        // Lật sprite (Giả sử 1 là bình thường, -1 là lật)
        // Dùng localScale.y để lật thay vì localScale.x để nó không bị lộn ngược
        float targetScaleY = (moveDirection > 0f) ? 1f : -1f; 
        if (transform.localScale.y != targetScaleY)
        {
            transform.localScale = new Vector3(transform.localScale.x, targetScaleY, transform.localScale.z);
        }

        // Di chuyển về phía "trước" (relative transform.right)
        rb.linearVelocity = transform.right * speed * moveDirection;
    }

    // --- CÁC HÀM CŨ TỪ ENEMYCONTROL2 (Đã sửa đổi) ---

    /// <summary>
    /// Giữ vị trí khi không thể di chuyển
    /// </summary>
    private void HoldPosition()
    {
        // Nếu đã chết, trọng lực sẽ bật, chỉ giữ vận tốc Y (để rơi)
        if (isDead && rb.gravityScale > 0)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
        else // Nếu đang thủ (gravity = 0), dừng hoàn toàn
        {
            rb.linearVelocity = Vector2.zero;
        }
    }
    
    // (Knockback vẫn hoạt động như cũ)
    public void StopMoveForKnockback(float duration)
    {
        StartCoroutine(KnockbackRoutine(duration));
    }
    private IEnumerator KnockbackRoutine(float duration)
    {
        canMove = false;
        yield return new WaitForSeconds(duration);
        canMove = true;
    }

    // (Defense vẫn hoạt động như cũ)
    private void EnterDefenseState()
    {
        if (!canMove || isDead) return;
        StartCoroutine(DefenseRoutine());
    }
    private IEnumerator DefenseRoutine()
    {
        canMove = false;
        if (healthSystem) healthSystem.isDefending = true;
        animator.SetBool(khienTankHash, true);
        rb.linearVelocity = Vector2.zero; // Dừng hoàn toàn

        yield return new WaitForSeconds(defenseDuration);

        if (healthSystem != null && !isDead)
        {
            animator.SetBool(khienTankHash, false);
            canMove = true;
            healthSystem.isDefending = false;
        }
    }

    // (Hàm chết để RƠI XUỐNG và BIẾN MẤT)
    private void OnDeath()
    {
        if (isDead) return; // Chỉ chết 1 lần
        
        isDead = true;
        canMove = false;
        StopAllCoroutines(); 
        animator.SetTrigger(dieHash);

        // --- THAY ĐỔI LỚN ---
        // BẬT LẠI TRỌNG LỰC ĐỂ RƠI XUỐNG
        rb.gravityScale = originalGravityScale; // Dùng giá trị đã lưu
        rb.freezeRotation = false; // Cho phép xoay tự do khi rơi
        rb.linearVelocity = new Vector2(0f, 0f); // Dừng ngang, bắt đầu rơi

        // Tắt collider
        var col = GetComponent<Collider2D>();
        if (col) col.enabled = false;

        // Bắt đầu đếm ngược để tự hủy
        StartCoroutine(DestroyAfter(destroyDelay));
    }

    private IEnumerator DestroyAfter(float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy(gameObject);
    }

    void OnDisable()
    {
        if (healthSystem != null)
        {
            healthSystem.OnTakeDamage -= EnterDefenseState;
            healthSystem.OnDied -= OnDeath;
        }
    }
    
    // (Vẽ Gizmos để dễ debug)
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green; // Màu xanh lá cho A
        if (pointA != null) Gizmos.DrawWireSphere(pointA.position, targetThreshold);
        
        Gizmos.color = Color.red; // Màu đỏ cho B
        if (pointB != null) Gizmos.DrawWireSphere(pointB.position, targetThreshold);

        // Vẽ tia raycast
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, transform.position - transform.up * groundCheckDistance);
    }
}