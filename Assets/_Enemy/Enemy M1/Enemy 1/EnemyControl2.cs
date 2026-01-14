using UnityEngine;
using System.Collections;

public class EnemyControl2 : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float speed = 2f;

    [Header("Dash Attack & Retreat")]
    [SerializeField] private float dashRange = 2f;
    [SerializeField] private float preDashDelay = 0.5f;
    [SerializeField] private float dashSpeed = 10f;
    [SerializeField] private float dashDuration = 0.3f;
    [SerializeField] private float retreatSpeed = 3f;
    [SerializeField] private float retreatDuration = 0.5f;
    [SerializeField] private float postDashDelay = 0.5f;
    [SerializeField] private float dashCooldown = 2f;

    [Header("Stabilization")] // NEW
    [SerializeField] private float facingThreshold = 0.5f; // NEW: Player phải lệch ra quá 0.5m mới quay mặt

    [Header("Defense State")]
    [SerializeField] private float defenseDuration = 3f;

    [Header("Player Detect & Chase")]
    public Transform player;
    public float detectRange = 5f;
    public float stopChaseRange = 7f;

    // Components
    private Rigidbody2D rb;
    private Animator animator;
    private EnemyHealth healthSystem;

    // State
    private bool canMove = true;
    private bool isChasing = false;
    private bool isAttackingSeq = false;
    private float lastDashTime;
    private Transform currentTarget;

    // Animator Hashes
    private int khienTankHash;
    private int dieHash;

    public int damage = 1;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        healthSystem = GetComponent<EnemyHealth>();

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.simulated = true;
        rb.gravityScale = Mathf.Max(rb.gravityScale, 1f);
        rb.freezeRotation = true;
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
        currentTarget = (pointA != null) ? pointA : transform;
        khienTankHash = Animator.StringToHash("khien");
        dieHash = Animator.StringToHash("die");

        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p) player = p.transform;
        }
    }

    void FixedUpdate()
    {
        if (!canMove || isAttackingSeq)
        {
            if (!isAttackingSeq) HoldHorizontalOnly();
            return;
        }

        if (CanChasePlayer())
        {
            float distToPlayer = Vector2.Distance(transform.position, player.position);

            if (distToPlayer <= dashRange && Time.time >= lastDashTime + dashCooldown)
            {
                StartCoroutine(DashAndRetreatRoutine());
            }
            else
            {
                ChasePlayer();
            }
        }
        else
        {
            isChasing = false;
            PatrolByVelocity();
        }
    }

    // ==========================
    // LOGIC COMBO
    // ==========================
    private IEnumerator DashAndRetreatRoutine()
    {
        isAttackingSeq = true;
        lastDashTime = Time.time;

        if (player == null)
        {
            isAttackingSeq = false;
            yield break;
        }

        // --- PHASE 0: PREPARE (Dừng & Ngắm) ---
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        
        // Chỉ quay mặt nếu player lệch ra khỏi vùng an toàn
        float dx = player.position.x - rb.position.x;
        if (Mathf.Abs(dx) > facingThreshold) 
        {
            FlipToDirection(Mathf.Sign(dx));
        }
        
        yield return new WaitForSeconds(preDashDelay); 

        // --- PHASE 1: DASH (ỦI TỚI) ---
        if (player != null)
        {
             dx = player.position.x - rb.position.x;
             
             // Cập nhật hướng ủi
             float dir = Mathf.Sign(dx);

             // Chỉ quay mặt animation nếu khoảng cách đủ lớn
             if (Mathf.Abs(dx) > facingThreshold)
             {
                 FlipToDirection(dir);
             }
             
             // Vẫn ủi theo hướng dir dù dx nhỏ (để đảm bảo trúng)
             rb.linearVelocity = new Vector2(dir * dashSpeed, rb.linearVelocity.y);
        }

        yield return new WaitForSeconds(dashDuration);

        // --- PHASE 2: BRAKE ---
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        yield return new WaitForSeconds(0.1f); 

        // --- PHASE 3: RETREAT ---
        if (player != null)
        {
            dx = player.position.x - rb.position.x; // Tính lại dx
            
            // Tính hướng lùi (ngược với hướng player đang đứng so với quái)
            // Nếu Player ở bên phải (dx > 0) -> Lùi về trái (retreatDir = -1)
            float retreatDir = (dx > 0) ? -1f : 1f;

            // Mặt hướng về player -> Flip theo sign(dx)
            // Nhưng chỉ flip nếu dx đủ lớn
            if (Mathf.Abs(dx) > facingThreshold)
            {
                 FlipToDirection(Mathf.Sign(dx)); 
            }
            
            rb.linearVelocity = new Vector2(retreatDir * retreatSpeed, rb.linearVelocity.y);
        }
        
        yield return new WaitForSeconds(retreatDuration);

        // --- PHASE 4: RECOVERY ---
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        yield return new WaitForSeconds(postDashDelay);

        isAttackingSeq = false;
    }

    private void FlipToDirection(float dir)
    {
        float targetScaleX = (dir > 0f) ? -1f : 1f;
        if (!Mathf.Approximately(transform.localScale.x, targetScaleX))
        {
            transform.localScale = new Vector3(targetScaleX, transform.localScale.y, transform.localScale.z);
        }
    }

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

    // ==========================
    // PATROL
    // ==========================
    private void PatrolByVelocity()
    {
        if (pointA == null || pointB == null) return;

        var target = currentTarget != null ? currentTarget : pointA;
        float dx = target.position.x - rb.position.x;
        float dir = Mathf.Sign(dx);

        FlipToDirection(dir);
        rb.linearVelocity = new Vector2(speed * dir, rb.linearVelocity.y);

        if (Mathf.Abs(dx) < 0.1f)
            currentTarget = (target == pointA) ? pointB : pointA;
    }

    // ==========================
    // CHASE
    // ==========================
    private bool CanChasePlayer()
    {
        if (player == null) return false;
        float dist = Vector2.Distance(transform.position, player.position);

        if (isChasing)
        {
            if (dist > stopChaseRange) return false;
            return true;
        }
        else
        {
            if (dist <= detectRange)
            {
                isChasing = true;
                return true;
            }
            return false;
        }
    }

    private void ChasePlayer()
    {
        if (player == null) return;

        float dx = player.position.x - rb.position.x;
        
        // --- FIX LỖI QUAY MẶT LIÊN TỤC ---
        // Chỉ quay mặt nếu khoảng cách ngang > facingThreshold (0.5m)
        if (Mathf.Abs(dx) > facingThreshold)
        {
            float dir = Mathf.Sign(dx);
            FlipToDirection(dir);
            rb.linearVelocity = new Vector2(speed * dir, rb.linearVelocity.y);
        }
        else
        {
            // Nếu player ở quá gần trục X (như đang nhảy trên đầu)
            // Giữ nguyên hướng mặt cũ, nhưng vẫn di chuyển nhẹ về phía player hoặc đứng yên
            // Ở đây tôi chọn logic: Nếu quá gần thì coi như đã áp sát, di chuyển theo hướng cũ hoặc đứng yên
            // Để đơn giản: Vẫn di chuyển nhưng KHÔNG gọi hàm FlipToDirection
            float dir = Mathf.Sign(dx);
            rb.linearVelocity = new Vector2(speed * dir, rb.linearVelocity.y);
        }
    }

    private void HoldHorizontalOnly()
    {
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
    }

    // ==========================
    // DEFENSE & DEATH
    // ==========================
    private void EnterDefenseState()
    {
        if (!canMove) return;
        StartCoroutine(DefenseRoutine());
    }

    private IEnumerator DefenseRoutine()
    {
        canMove = false;
        if (healthSystem) healthSystem.isDefending = true;
        animator.SetBool(khienTankHash, true);
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        yield return new WaitForSeconds(defenseDuration);

        if (healthSystem != null && healthSystem.currentHearts > 0)
        {
            animator.SetBool(khienTankHash, false);
            canMove = true;
            healthSystem.isDefending = false;
        }
    }

    private void OnDeath()
    {
        canMove = false;
        isChasing = false;
        StopAllCoroutines();
        animator.SetTrigger(dieHash);

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.simulated = true;
        rb.gravityScale = Mathf.Max(rb.gravityScale, 1f);
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            var playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
                playerHealth.TakeDamage(damage);
        }
    }

    void OnDisable()
    {
        if (healthSystem != null)
        {
            healthSystem.OnTakeDamage -= EnterDefenseState;
            healthSystem.OnDied -= OnDeath;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, stopChaseRange);
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, dashRange);
    }
}