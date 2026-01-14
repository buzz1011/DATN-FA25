using UnityEngine;
using System.Collections;

public class BoarEnemy : MonoBehaviour
{
    [Header("Settings")]
    public float baseScale = 0.4f;    // Kích thước gốc
    public bool spriteFacesLeft = true; // --- MỚI: Tích vào nếu sprite gốc quay mặt sang trái ---
    public float moveSpeed = 4f;
    public float dashSpeed = 15f;     // Tốc độ khi húc
    public float dashDistance = 5f;   // Khoảng cách húc
    public float stopDistance = 3f;   // Gần 3m thì dừng
    public float activationRange = 10f; // Phạm vi kích hoạt (đuổi theo)
    public float cooldownTime = 1f;   // Thời gian nghỉ sau khi húc

    [Header("Patrol Settings")]
    public float patrolRange = 10f;   // Phạm vi tuần tra quanh điểm xuất phát
    public float patrolSpeed = 2f;    // Tốc độ đi tuần (thường chậm hơn đuổi)
    public float patrolWaitTime = 2f; // Thời gian nghỉ tại mỗi điểm tuần tra

    [Header("Ghost Trail Settings")]
    public SpriteRenderer ghostSpriteSource; // Kéo thả Sprite cụ thể muốn làm tàn ảnh vào đây
    public float ghostSpawnRate = 0.05f;
    public float ghostFadeSpeed = 2f;
    public float ghostOffsetY = 0.2f; // --- MỚI: Chỉnh độ cao của tàn ảnh ---
    public Color ghostColor = new Color(1, 1, 1, 0.5f);

    [Header("References")]
    public Transform player;
    private Rigidbody2D rb;
    private Animator anim;
    
    // Biến nội bộ (không cần hiện Inspector)
    private SpriteRenderer sr; 

    // State Variables
    private Vector2 startPos;
    private Vector2 patrolTarget;
    private float patrolTimer;
    private bool isChasing = false;
    private bool isDashing = false;
    private bool isCooldown = false;
    private Coroutine failsafeCoroutine;

    // Animator Hashes
    private int moveHash, chargeHash;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        
        anim = GetComponent<Animator>();
        if (anim == null) anim = GetComponentInChildren<Animator>();

        if (ghostSpriteSource == null)
        {
            ghostSpriteSource = GetComponent<SpriteRenderer>();
            if (ghostSpriteSource == null) ghostSpriteSource = GetComponentInChildren<SpriteRenderer>();
        }
        sr = ghostSpriteSource; 

        if (ghostSpriteSource == null) Debug.LogError("LỖI: Chưa gán SpriteRenderer cho Ghost Trail!");

        moveHash = Animator.StringToHash("isMoving");
        chargeHash = Animator.StringToHash("Charge");
        
        if (rb != null)
        {
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
    }

    void OnEnable()
    {
        isChasing = false;
        isDashing = false;
        isCooldown = false;
        if(rb != null) rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }

    void Start()
    {
        startPos = transform.position;
        // Đặt scale ban đầu dựa trên hướng
        float directionMultiplier = spriteFacesLeft ? -1f : 1f;
        // Nếu sprite quay trái, muốn mặc định quay phải thì nhân -1 (hoặc tùy logic game)
        // Ở đây ta cứ để mặc định là dương, FaceTarget sẽ lo phần còn lại
        transform.localScale = new Vector3(baseScale, baseScale, 1f);
        
        PickNewPatrolTarget();
    }

    void FixedUpdate()
    {
        if (isDashing || isCooldown) return;

        if (player == null)
        {
            FindPlayer();
            PatrolLogic(); 
            return;
        }

        float distFromZoneCenter = Vector2.Distance(startPos, player.position);
        
        if (distFromZoneCenter > activationRange)
        {
            isChasing = false;
            PatrolLogic();
            return;
        }

        isChasing = true;
        float distToPlayer = Vector2.Distance(transform.position, player.position);

        FaceTarget(player.position); 

        if (distToPlayer > stopDistance)
        {
            MoveTo(player.position, moveSpeed);
        }
        else
        {
            StopMoving();
            StartAttack();
        }
    }

    // --- LOGIC TUẦN TRA ---
    void PatrolLogic()
    {
        float distToTargetX = Mathf.Abs(transform.position.x - patrolTarget.x);

        if (distToTargetX < 0.2f)
        {
            StopMoving();
            patrolTimer -= Time.deltaTime;

            if (patrolTimer <= 0)
            {
                PickNewPatrolTarget();
            }
        }
        else
        {
            FaceTarget(patrolTarget);
            MoveTo(patrolTarget, patrolSpeed);
        }
    }

    void PickNewPatrolTarget()
    {
        float randomX = Random.Range(-patrolRange, patrolRange);
        patrolTarget = new Vector2(startPos.x + randomX, transform.position.y);
        patrolTimer = patrolWaitTime; 
    }

    // --- DI CHUYỂN ---
    void MoveTo(Vector2 target, float speed)
    {
        if (rb == null) return;
        
        float dirX = (target.x > transform.position.x) ? 1f : -1f;
        rb.linearVelocity = new Vector2(dirX * speed, rb.linearVelocity.y);
        
        if (anim != null) anim.SetBool(moveHash, true);
    }

    void StopMoving()
    {
        if (rb != null) rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        if (anim != null) anim.SetBool(moveHash, false);
    }

    // --- SỬA LỖI QUAY MẶT TẠI ĐÂY ---
    void FaceTarget(Vector2 targetPos)
    {
        float dx = targetPos.x - transform.position.x;
        if (Mathf.Abs(dx) > 0.1f)
        {
            // Nếu spriteFacesLeft = true -> Nhân thêm -1 để đảo chiều Scale
            float multiplier = spriteFacesLeft ? -1f : 1f;
            transform.localScale = new Vector3(Mathf.Sign(dx) * baseScale * multiplier, baseScale, 1);
        }
    }

    void FindPlayer()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    // --- TẤN CÔNG ---
    void StartAttack()
    {
        if (isCooldown) return;

        isCooldown = true;
        StopMoving();
        
        if (anim != null) anim.SetTrigger(chargeHash);

        if (failsafeCoroutine != null) StopCoroutine(failsafeCoroutine);
        failsafeCoroutine = StartCoroutine(AttackFailsafe());
    }

    IEnumerator AttackFailsafe()
    {
        yield return new WaitForSeconds(2.0f);
        if (!isDashing && isCooldown)
        {
            Debug.LogWarning("Failsafe: Animation Event missed! Resetting Cooldown.");
            isCooldown = false; 
            isDashing = false;
        }
    }

    public void TriggerDash()
    {
        if (failsafeCoroutine != null) StopCoroutine(failsafeCoroutine);
        StartCoroutine(DashRoutine());
    }

    IEnumerator DashRoutine()
    {
        isDashing = true;
        isCooldown = true;

        // Tính toán hướng dựa trên Scale hiện tại và biến spriteFacesLeft
        // Nếu sprite quay trái (flipped), Scale đang âm -> Sign là -1. Nhưng hướng mặt là Phải -> Cần +1.
        // => Nhân thêm -1 nếu spriteFacesLeft = true
        float multiplier = spriteFacesLeft ? -1f : 1f;
        float direction = Mathf.Sign(transform.localScale.x) * multiplier;
        
        Vector2 dashDir = new Vector2(direction, 0).normalized; 
        
        // Ưu tiên hướng chính xác tới Player nếu có
        if (player != null)
        {
            float dirX = (player.position.x > transform.position.x) ? 1f : -1f;
            dashDir = new Vector2(dirX, 0);
        }

        Coroutine ghostCoroutine = null;
        if (ghostSpriteSource != null)
        {
            ghostCoroutine = StartCoroutine(SpawnGhosts());
        }

        float elapsedTime = 0;
        float dashDuration = dashDistance / dashSpeed;

        while (elapsedTime < dashDuration)
        {
            if (rb != null) rb.linearVelocity = new Vector2(dashDir.x * dashSpeed, rb.linearVelocity.y);
            
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        if (rb != null) rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        
        if (ghostCoroutine != null) StopCoroutine(ghostCoroutine);
        
        isDashing = false;
        
        yield return new WaitForSeconds(cooldownTime);

        isCooldown = false; 
    }

    IEnumerator SpawnGhosts()
    {
        if (ghostSpriteSource == null) yield break;

        while (isDashing)
        {
            if (ghostSpriteSource == null) break;

            GameObject ghostObj = new GameObject("GhostTrail");
            
            // --- CẬP NHẬT: Thêm Offset Y để nâng tàn ảnh lên ---
            Vector3 spawnPos = ghostSpriteSource.transform.position;
            spawnPos.y += ghostOffsetY; 
            ghostObj.transform.position = spawnPos;

            ghostObj.transform.rotation = ghostSpriteSource.transform.rotation;
            ghostObj.transform.localScale = transform.localScale; 
            
            SpriteRenderer ghostSr = ghostObj.AddComponent<SpriteRenderer>();
            
            ghostSr.sprite = ghostSpriteSource.sprite;
            ghostSr.color = ghostColor;
            ghostSr.sortingLayerID = ghostSpriteSource.sortingLayerID;
            ghostSr.sortingOrder = ghostSpriteSource.sortingOrder - 1; 

            StartCoroutine(FadeAndDestroyGhost(ghostObj, ghostSr));
            yield return new WaitForSeconds(ghostSpawnRate);
        }
    }

    IEnumerator FadeAndDestroyGhost(GameObject obj, SpriteRenderer ghostSr)
    {
        Color color = ghostSr.color;
        while (color.a > 0)
        {
            color.a -= ghostFadeSpeed * Time.deltaTime;
            ghostSr.color = color;
            yield return null;
        }
        if (obj != null) Destroy(obj);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Vector3 center = Application.isPlaying ? (Vector3)startPos : transform.position;
        Gizmos.DrawWireSphere(center, activationRange); 

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(new Vector3(center.x - patrolRange, center.y, 0), new Vector3(center.x + patrolRange, center.y, 0));

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, stopDistance);
    }
}