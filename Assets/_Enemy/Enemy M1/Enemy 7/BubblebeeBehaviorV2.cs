using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CircleCollider2D))]
public class BubblebeeAttackV2 : MonoBehaviour
{
    [Header("1. Cài đặt Tuần tra (Patrol)")]
    public float patrolSpeed = 2f;
    public float patrolRadius = 5f;

    [Header("2. Cài đặt Truy đuổi (Chase)")]
    public float chaseSpeed = 4f;
    public float detectionRadius = 8f;

    [Header("3. Cài đặt Tấn công (Dash & Retreat)")]
    public float dashTriggerDistance = 3f;
    public float dashSpeed = 12f;
    public float dashDuration = 0.4f;
    [Space(10)]
    public float retreatSpeed = 6f;
    public float retreatDuration = 0.8f;
    public float attackCooldown = 1.5f;

    // --- THÊM MỚI: Cài đặt Phòng thủ ---
    [Header("4. Cài đặt Phòng thủ (Defense)")]
    [Tooltip("Thời gian phình to khi bị đánh trúng")]
    public float bloatDuration = 0.7f;
    // --- Kết thúc thêm mới ---

    // --- Trạng thái ---
    public enum State { PATROL, CHASE, DASHING, RETREATING, COOLDOWN }
    [Header("Debug Trạng Thái")]
    public State currentState = State.PATROL;

    // --- Biến nội bộ ---
    private Rigidbody2D rb;
    private Transform playerTransform;
    private Vector2 anchorPoint;
    private Vector2 currentPatrolTarget;
    private Animator anim;
    private int bloatedHash;
    private int speedHash;
    private float nextAttackTime = 0f;
    
    // --- THÊM MỚI ---
    private bool isDefending = false; // Cờ báo hiệu đang phình to
    private string originalTag;       // Lưu tag gốc
    // --- Kết thúc thêm mới ---

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        anchorPoint = transform.position;
        
        GetComponent<CircleCollider2D>().isTrigger = true;
        GetComponent<CircleCollider2D>().radius = detectionRadius;

        anim = GetComponentInChildren<Animator>();
        if (anim)
        {
            bloatedHash = Animator.StringToHash("IsBloated");
            speedHash = Animator.StringToHash("Speed");
        }

        // --- THÊM MỚI ---
        originalTag = gameObject.tag; // Lưu tag gốc khi bắt đầu
        // --- Kết thúc thêm mới ---

        currentState = State.PATROL;
        PickNewPatrolPoint();
    }

    void FixedUpdate()
    {
        // --- THÊM MỚI: Ưu tiên trạng thái phòng thủ ---
        // Nếu đang phình to, dừng mọi hoạt động
        if (isDefending)
        {
            rb.linearVelocity = Vector2.zero; 
            return;
        }
        // --- Kết thúc thêm mới ---

        switch (currentState)
        {
            case State.PATROL:
                HandlePatrol();
                break;
            case State.CHASE:
                HandleChase();
                break;
            case State.COOLDOWN:
                HandleCooldownBehavior();
                break;
            // DASHING và RETREATING được xử lý bởi Coroutine
        }

        if (anim) anim.SetFloat(speedHash, rb.linearVelocity.magnitude);
        FlipSprite();
    }

    // ================= HÀM HÀNH VI CHÍNH =================

    void HandlePatrol()
    {
        // (Không thay đổi)
        SetBloated(false); 
        if (Vector2.Distance(transform.position, currentPatrolTarget) < 0.5f) PickNewPatrolPoint();
        MoveSmoothlyTowards(currentPatrolTarget, patrolSpeed);
        if (Vector2.Distance(anchorPoint, transform.position) > patrolRadius)
             rb.AddForce((anchorPoint - (Vector2)transform.position).normalized * 2f);
    }

    void HandleChase()
    {
        // (Không thay đổi)
        if (!playerTransform) { BackToPatrol(); return; }
        SetBloated(false); 

        float distance = Vector2.Distance(transform.position, playerTransform.position);
        if (distance <= dashTriggerDistance && Time.time >= nextAttackTime)
        {
            StartCoroutine(AttackRoutine()); 
        }
        else
        {
            MoveSmoothlyTowards(playerTransform.position, chaseSpeed);
        }
    }

    void HandleCooldownBehavior()
    {
        // (Không thay đổi)
         if (!playerTransform) { BackToPatrol(); return; }
         SetBloated(false); 

         float distance = Vector2.Distance(transform.position, playerTransform.position);
         Vector2 targetPos = playerTransform.position;
         if (distance < dashTriggerDistance * 1.2f) 
         {
             Vector2 dirAway = (transform.position - playerTransform.position).normalized;
             targetPos = (Vector2)playerTransform.position + dirAway * (dashTriggerDistance * 1.5f);
         }
         MoveSmoothlyTowards(targetPos, patrolSpeed * 1.5f); 

         if (Time.time >= nextAttackTime) currentState = State.CHASE;
     }

    // ================= COROUTINE TẤN CÔNG (ĐÃ SỬA) =================

    IEnumerator AttackRoutine()
    {
        // --- GIAI ĐOẠN 1: LAO VÀO (DASH) ---
        currentState = State.DASHING;
        
        // --- YÊU CẦU 1: XÓA PHÌNH TO KHI TẤN CÔNG ---
        // SetBloated(true); // <-- ĐÃ XÓA
        
        Vector2 dashDirection = (playerTransform.position - transform.position).normalized;
        float timer = 0f;
        while (timer < dashDuration && currentState == State.DASHING)
        {
            rb.linearVelocity = dashDirection * dashSpeed; 
            timer += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        if (currentState == State.DASHING)
        {
            StartCoroutine(RetreatRoutine());
        }
    }

    IEnumerator RetreatRoutine()
    {
        // (Không thay đổi)
        currentState = State.RETREATING;
        SetBloated(false); // Đã tắt phình to
        
        float timer = 0f;
        while (timer < retreatDuration)
        {
            if (playerTransform != null)
            {
                Vector2 retreatDir = (transform.position - playerTransform.position).normalized;
                MoveSmoothlyTowards((Vector2)transform.position + retreatDir * 5f, retreatSpeed);
            }
            timer += Time.deltaTime;
            yield return null;
        }

        currentState = State.COOLDOWN;
        nextAttackTime = Time.time + attackCooldown;
    }

    // ================= HÀM PHÒNG THỦ (MỚI) =================

    /// <summary>
    /// Hàm này được gọi từ script Health (ví dụ: EnemyHealth.cs)
    /// khi Player đánh trúng con chuồn chuồn này.
    /// </summary>
    public void TriggerDefensiveBloat()
    {
        // YÊU CẦU 5: Ngoại lệ
        // Nếu đang tấn công (DASHING) hoặc đang lùi (RETREATING)
        // hoặc đã đang phình to (isDefending) -> thì không làm gì cả.
        if (currentState == State.DASHING || currentState == State.RETREATING || isDefending)
        {
            return; 
        }

        // Dừng mọi hành động hiện tại (như đuổi theo, tuần tra)
        StopAllCoroutines(); 
        
        // Cập nhật trạng thái
        isDefending = true;
        currentState = State.COOLDOWN; // Chuyển sang cooldown để nó chờ 1 chút
        nextAttackTime = Time.time + attackCooldown; // Reset hồi chiêu tấn công

        // Bắt đầu Coroutine phình to
        StartCoroutine(DefenseBloatRoutine());
    }

    /// <summary>
    /// Coroutine xử lý phình to, tắt tag, và trở lại bình thường
    /// </summary>
    IEnumerator DefenseBloatRoutine()
    {
        // YÊU CẦU 2: Phình to
        SetBloated(true);
        
        // YÊU CẦU 3: Tắt tag "Enemy"
        gameObject.tag = "Untagged"; // Hoặc bất cứ tag nào không phải "Enemy"

        // YÊU CẦU 4: Chờ
        yield return new WaitForSeconds(bloatDuration); // Dùng biến 0.7s

        // Trở lại bình thường
        SetBloated(false);
        gameObject.tag = originalTag; // Trả lại tag gốc
        isDefending = false;          // Cho phép di chuyển trở lại
        
        // Trạng thái đã được set thành COOLDOWN, 
        // nên FixedUpdate sẽ tự động xử lý phần còn lại.
    }


    // ================= XỬ LÝ VA CHẠM & HỖ TRỢ =================

    void OnCollisionEnter2D(Collision2D collision)
    {
        // (Không thay đổi)
        if (currentState == State.DASHING && collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Đã húc trúng Player! Gây damage tại đây.");
            // collision.gameObject.GetComponent<PlayerHealth>()?.TakeDamage(10);
            
            StopAllCoroutines(); 
            StartCoroutine(RetreatRoutine()); 
        }
    }

    void MoveSmoothlyTowards(Vector2 target, float speed)
    {
        // (Không thay đổi)
        Vector2 dir = (target - (Vector2)transform.position).normalized;
        Vector2 force = (dir * speed - rb.linearVelocity) * 5f; 
        rb.AddForce(force);
    }

    void SetBloated(bool state) { if (anim) anim.SetBool(bloatedHash, state); }
    void BackToPatrol() { currentState = State.PATROL; StopAllCoroutines(); SetBloated(false); }
    void PickNewPatrolPoint() { currentPatrolTarget = anchorPoint + Random.insideUnitCircle * patrolRadius; }
    
    void FlipSprite() {
        // (Không thay đổi)
        if (Mathf.Abs(rb.linearVelocity.x) > 0.1f)
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x) * Mathf.Sign(rb.linearVelocity.x), transform.localScale.y, transform.localScale.z);
    }

    void OnTriggerEnter2D(Collider2D other) { if (other.CompareTag("Player")) { playerTransform = other.transform; if (currentState == State.PATROL) currentState = State.CHASE; } }
    void OnTriggerExit2D(Collider2D other) { if (other.CompareTag("Player")) { playerTransform = null; BackToPatrol(); } }

    void OnDrawGizmosSelected() {
        // (Không thay đổi)
        Gizmos.color = Color.yellow; Gizmos.DrawWireSphere(transform.position, detectionRadius);
        Gizmos.color = Color.red; Gizmos.DrawWireSphere(transform.position, dashTriggerDistance);
    }
}