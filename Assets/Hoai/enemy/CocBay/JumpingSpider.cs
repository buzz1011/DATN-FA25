using UnityEngine;
using System.Collections;

public class JumpingSpider : MonoBehaviour
{
    [Header("--- Cài Đặt Cơ Bản ---")]
    [Tooltip("Kích thước gốc của quái")]
    public float baseScale = 0.2f; 
    [Tooltip("Tích vào nếu Sprite gốc của quái quay mặt sang TRÁI")]
    public bool spriteFacesLeft = false; 
    [Tooltip("Tốc độ di chuyển khi đuổi theo")]
    public float moveSpeed = 6f;
    [Tooltip("Phạm vi lãnh thổ cố định (tính từ điểm xuất phát)")]
    public float activationRange = 20f; 
    [Tooltip("Phạm vi bắt đầu nhảy tấn công (tính từ vị trí hiện tại của quái)")]
    public float attackRange = 10f;

    [Header("--- Cài Đặt Tấn Công Nhảy ---")]
    [Tooltip("Độ cao xuất hiện trên đầu Player khi tấn công")]
    public float heightAbovePlayer = 5f;
    [Tooltip("Thời gian tàng hình trên không trước khi xuất hiện lại (1s)")]
    public float disappearDuration = 1f;
    [Tooltip("Thời gian khói xuất hiện trước khi cóc hiện hình (0.3s)")]
    public float smokeWarningDuration = 0.3f; 
    [Tooltip("Tốc độ lao xuống đất")]
    public float smashDownSpeed = 25f;
    [Tooltip("Thời gian nghỉ sau khi đáp đất (2s)")]
    public float landingCooldown = 2.0f; 

    // Biến này không còn dùng nữa do lao xuống liền, nhưng để lại tránh lỗi inspector cũ
    // public float hoverDuration = 0.5f; 

    [Header("--- VFX & Prefabs ---")]
    [Tooltip("Prefab hiệu ứng khói (Dùng cho: Ẩn/Hiện)")]
    public GameObject smokeVFX; 
    [Tooltip("Prefab hiệu ứng nổ (Dùng riêng cho: Đáp Đất)")]
    public GameObject groundSmashVFX;
    
    [Header("--- References ---")]
    public Transform player;
    private Rigidbody2D rb;
    private Animator anim;
    
    private SpriteRenderer[] allRenderers; 
    private Collider2D[] allColliders; 
    private Collider2D[] playerColliders;

    // --- Các Biến Trạng Thái ---
    private bool isHidden = true;       
    private bool isActive = false;      
    private bool isAttacking = false;   
    private bool isSmashingDown = false; 
    private bool isCooldown = false;    
    
    private Vector2 lockedTargetPos;
    
    // --- MỚI: Biến lưu vị trí xuất phát cố định ---
    private Vector2 startPos;

    // Animator Hashes
    private int moveHash, jumpStartHash; 

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        allRenderers = GetComponentsInChildren<SpriteRenderer>();
        allColliders = GetComponentsInChildren<Collider2D>();

        moveHash = Animator.StringToHash("isMoving");
        jumpStartHash = Animator.StringToHash("JumpStart");

        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.gravityScale = 3f; 

        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
    }

    void Start()
    {
        // --- MỚI: Lưu vị trí xuất phát ---
        startPos = transform.position;

        // Áp dụng hướng mặt ban đầu
        float initialX = baseScale;
        if (spriteFacesLeft) initialX *= -1f; 
        
        transform.localScale = new Vector3(initialX, baseScale, 1f);
        
        // Ban đầu ẩn thân ngay tại chỗ (offset 0)
        EnterStealthMode(false, 0f); 
    }

    void FixedUpdate()
    {
        if (isSmashingDown)
        {
            CheckGroundHitRaycast();
        }

        if (isAttacking || isSmashingDown || isCooldown) return;

        if (player == null)
        {
            FindPlayer();
            return;
        }

        // 1. Tính khoảng cách từ LÃNH THỔ CỐ ĐỊNH (startPos) đến Player
        float distFromZone = Vector2.Distance(startPos, player.position);

        // --- LOGIC KÍCH HOẠT DỰA TRÊN LÃNH THỔ ---
        if (!isActive)
        {
            // Nếu Player vào trong lãnh thổ -> Kích hoạt
            if (distFromZone <= activationRange)
            {
                AppearSequence();
            }
            return; 
        }
        else
        {
            // Nếu Player ra khỏi lãnh thổ -> Ẩn thân ngay (dù quái đang ở đâu)
            if (distFromZone > activationRange)
            {
                DisappearSequence();
                return;
            }
        }

        // 2. Tính khoảng cách từ QUÁI (hiện tại) đến Player cho việc tấn công/đuổi
        float distToPlayer = Vector2.Distance(transform.position, player.position);

        if (distToPlayer > attackRange)
        {
            ChasePlayer();
        }
        else
        {
            StopMoving();
            StartJumpAttack();
        }
    }

    void CheckGroundHitRaycast()
    {
        RaycastHit2D[] hits = Physics2D.RaycastAll(transform.position, Vector2.down, 1.5f);
        
        foreach (var hit in hits)
        {
            if (hit.collider != null)
            {
                if (hit.collider.CompareTag("Ground") || hit.collider.CompareTag("Player"))
                {
                    PerformLanding(hit.point);
                    return; 
                }
            }
        }
    }

    void PerformLanding(Vector2 hitPoint)
    {
        if (!isSmashingDown) return; 

        isSmashingDown = false;
        rb.linearVelocity = Vector2.zero;
        
        rb.gravityScale = 3f; 

        if (groundSmashVFX != null)
        {
            Instantiate(groundSmashVFX, hitPoint, Quaternion.identity);
        }
        else
        {
            if(smokeVFX != null) Instantiate(smokeVFX, hitPoint, Quaternion.identity);
        }

        StartCoroutine(CooldownRoutine());
    }

    void AppearSequence()
    {
        isActive = true;
        ExitStealthMode(true, 0f); 
    }

    void DisappearSequence()
    {
        isActive = false;
        StopMoving();
        EnterStealthMode(true, 0f); 
        
        // --- CẬP NHẬT: Dịch chuyển về vị trí gốc ngay khi ẩn thân ---
        transform.position = startPos; 
    }

    void ChasePlayer()
    {
        FaceTarget(player.position);
        float dirX = (player.position.x > transform.position.x) ? 1f : -1f;
        rb.linearVelocity = new Vector2(dirX * moveSpeed, rb.linearVelocity.y);
        anim.SetBool(moveHash, true);
    }

    void StartJumpAttack()
    {
        isAttacking = true; 
        FaceTarget(player.position);
        anim.SetTrigger(jumpStartHash); 
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 10f); 
    }

    public void AnimEvent_TriggerStealthJump()
    {
        StartCoroutine(AttackSequenceRoutine());
    }

    IEnumerator AttackSequenceRoutine()
    {
        if (player != null)
        {
            lockedTargetPos = player.position;
        }
        else
        {
            lockedTargetPos = transform.position; 
        }

        EnterStealthMode(true, 3.0f); 
        
        rb.linearVelocity = Vector2.zero;

        yield return new WaitForSeconds(disappearDuration);

        Vector2 targetPos = new Vector2(lockedTargetPos.x, lockedTargetPos.y + heightAbovePlayer);
        transform.position = targetPos;
        
        if (smokeVFX != null) Instantiate(smokeVFX, transform.position, Quaternion.identity);
        
        yield return new WaitForSeconds(smokeWarningDuration);
        
        ExitStealthMode(false, 0f); 
        
        // --- CẬP NHẬT: Lao xuống ngay lập tức, không chờ hoverDuration nữa ---
        isSmashingDown = true; 
        rb.gravityScale = 0; 
        rb.linearVelocity = Vector2.down * smashDownSpeed;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isSmashingDown)
        {
            if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Player"))
            {
                PerformLanding(collision.contacts[0].point);
            }
        }
    }

    IEnumerator CooldownRoutine()
    {
        isCooldown = true;
        isAttacking = false; 
        StopMoving();

        yield return new WaitForSeconds(landingCooldown);

        isCooldown = false; 
    }

    void EnterStealthMode(bool spawnSmoke, float vfxOffset)
    {
        isHidden = true;
        
        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = Vector2.zero;
        }

        if (allRenderers != null)
        {
            foreach (var r in allRenderers) { if(r != null) r.enabled = false; }
        }
        if (allColliders != null)
        {
            foreach (var c in allColliders) { if(c != null) c.enabled = false; }
        }
        
        if (spawnSmoke && smokeVFX != null)
        {
            Vector3 spawnPos = transform.position + Vector3.up * vfxOffset;
            Instantiate(smokeVFX, spawnPos, Quaternion.identity);
        }
    }

    void ExitStealthMode(bool spawnSmoke, float vfxOffset)
    {
        isHidden = false;

        if (rb != null)
        {
            rb.gravityScale = 3f;
        }

        if (allRenderers != null)
        {
            foreach (var r in allRenderers) { if(r != null) r.enabled = true; }
        }
        if (allColliders != null)
        {
            foreach (var c in allColliders) { if(c != null) c.enabled = true; }
        }
        
        if (spawnSmoke && smokeVFX != null)
        {
            Vector3 spawnPos = transform.position + Vector3.up * vfxOffset;
            Instantiate(smokeVFX, spawnPos, Quaternion.identity);
        }
    }

    void ResetAttackState()
    {
        isAttacking = false;
        isSmashingDown = false;
        isCooldown = false;
        if(rb != null) rb.gravityScale = 3f;
        ExitStealthMode(false, 0f); 
    }

    void StopMoving()
    {
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        anim.SetBool(moveHash, false);
    }

    void FaceTarget(Vector2 targetPos)
    {
        float dx = targetPos.x - transform.position.x;
        if (Mathf.Abs(dx) > 0.1f)
        {
            float direction = Mathf.Sign(dx);
            
            if (spriteFacesLeft) direction *= -1f;

            transform.localScale = new Vector3(direction * baseScale, baseScale, 1);
        }
    }

    void FindPlayer()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) 
        {
            player = p.transform;
            playerColliders = p.GetComponentsInChildren<Collider2D>();
        }
    }

    void OnDrawGizmosSelected()
    {
        // --- CẬP NHẬT: Vẽ Gizmos dựa trên vị trí xuất phát (startPos) ---
        Gizmos.color = Color.yellow; 
        Vector3 center = Application.isPlaying ? (Vector3)startPos : transform.position;
        Gizmos.DrawWireSphere(center, activationRange);

        Gizmos.color = Color.red; 
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}