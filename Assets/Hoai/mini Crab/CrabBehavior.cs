using UnityEngine;
using System.Collections;

public class CrabBehavior : MonoBehaviour
{
    [Header("Settings")]
    public float moveSpeed = 3f;
    public float patrolRange = 20f;
    public float attackRange = 4f;
    public float defenseDuration = 4f; // Đã chỉnh thành 4s theo yêu cầu
    
    // Biến này để chờ animation đấm chạy xong rồi mới thủ (ví dụ đấm mất 0.5s)
    public float attackAnimDuration = 0.5f; 

    [Header("References")]
    public Transform player;
    private Rigidbody2D rb;
    private Animator anim;
    private Vector2 startPos;

    // States
    private bool isBusy = false; // Biến này thay cho isDefending, dùng để khóa cua khi đang Combo (Đấm + Thủ)
    private int moveHash, attackHash, defenseHash;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        
        moveHash = Animator.StringToHash("isMoving");
        attackHash = Animator.StringToHash("Attack");
        defenseHash = Animator.StringToHash("Defense");

        // Cài đặt vật lý "Không thể đẩy"
        rb.mass = 10000f; 
        rb.linearDamping = 10f; 
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    void Start()
    {
        startPos = transform.position;
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
    }

    void FixedUpdate()
    {
        // Nếu đang bận (Đang đấm hoặc Đang thủ) -> Dừng mọi tính toán khác
        if (isBusy) return; 

        if (player == null) return;

        float distPlayerToNest = Vector2.Distance(startPos, player.position);
        float distCrabToPlayer = Vector2.Distance(transform.position, player.position);
        
        // --- LOGIC HÀNH VI ---
        if (distPlayerToNest <= patrolRange)
        {
            // Trong phạm vi tấn công
            if (distCrabToPlayer < attackRange)
            {
                // QUAN TRỌNG: Luôn quay mặt về phía Player
                FaceTarget(player.position);

                // Tấn công ngay (Hàm tấn công sẽ tự lo liệu việc chờ đợi và phòng thủ)
                StartCoroutine(AttackAndDefendRoutine());
            }
            // Ngoài phạm vi tấn công -> Đuổi
            else
            {
                MoveTo(player.position);
            }
        }
        else
        {
            // Player đi xa -> Quay về tuần tra
            DoPatrol();
        }
    }

    // --- CÁC HÀNH ĐỘNG ---

    void DoPatrol()
    {
        float x = startPos.x + Mathf.PingPong(Time.time * moveSpeed, patrolRange) - (patrolRange / 2);
        MoveTo(new Vector2(x, startPos.y));
    }

    void MoveTo(Vector2 target)
    {
        // Mở khóa di chuyển
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        Vector2 dir = (target - (Vector2)transform.position).normalized;
        rb.linearVelocity = new Vector2(dir.x * moveSpeed, rb.linearVelocity.y);
        
        anim.SetBool(moveHash, true);
        
        FaceTarget(target);
    }

    void FaceTarget(Vector2 target)
    {
        float dx = target.x - transform.position.x;
        if (Mathf.Abs(dx) > 0.1f)
        {
            transform.localScale = new Vector3(-Mathf.Sign(dx), 1, 1);
        }
    }

    void StopMoving()
    {
        // Khóa cứng vị trí
        rb.linearVelocity = Vector2.zero;
        rb.constraints = RigidbodyConstraints2D.FreezeAll;
        anim.SetBool(moveHash, false);
    }

    // --- LOGIC MỚI: ĐẤM XONG -> THỦ LUÔN ---
    IEnumerator AttackAndDefendRoutine()
    {
        isBusy = true; // Khóa AI lại
        StopMoving();  // Đứng yên

        // 1. TẤN CÔNG
        if(player != null) FaceTarget(player.position);
        anim.SetTrigger(attackHash);

        // Chờ cho animation đấm chạy xong (khoảng 0.5s hoặc tuỳ bạn chỉnh)
        // Nếu không chờ, nó sẽ chuyển sang thủ ngay lập tức làm mất động tác đấm
        yield return new WaitForSeconds(attackAnimDuration);

        // 2. PHÒNG THỦ (4s)
        anim.SetBool(defenseHash, true);
        yield return new WaitForSeconds(defenseDuration);

        // 3. KẾT THÚC
        anim.SetBool(defenseHash, false);
        
        // Mở khóa constraints để chuẩn bị di chuyển tiếp
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        isBusy = false; // Mở khóa AI
    }

    // Đã xóa bỏ hàm OnCollisionEnter2D theo yêu cầu

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Vector3 center = Application.isPlaying ? (Vector3)startPos : transform.position;
        Gizmos.DrawWireSphere(center, patrolRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}