using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CircleCollider2D))]
public class FleeingStone : MonoBehaviour
{
    [Header("Cấu hình bỏ chạy")]
    public float moveSpeed = 10f;       // Vận tốc chạy
    public float detectionRange = 10f;  // Khoảng cách phát hiện Player
    public float panicJitter = 1.0f;    // Độ lạng lách

    [Header("Giới hạn vùng hoạt động")]
    public float allowedRadius = 15f;   // Bán kính tối đa được phép chạy xa khỏi điểm gốc
    private Vector2 startAnchorPosition; // Vị trí điểm gốc (Tự lấy lúc Start)

    [Header("Vật cản")]
    public LayerMask obstacleLayer;

    private Transform playerTransform;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        // Setup Physics
        rb.gravityScale = 0;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        // Lưu vị trí ban đầu làm "Cọc neo"
        startAnchorPosition = transform.position;
    }

    void FixedUpdate()
    {
        // 1. XỬ LÝ PLAYER SINH RA SAU (LAZY FIND)
        if (playerTransform == null)
        {
            // Cố gắng tìm Player mỗi khung hình vật lý nếu chưa thấy
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null)
            {
                playerTransform = p.transform;
            }
            else
            {
                // Nếu vẫn chưa có Player thì đứng yên, giảm tốc độ về 0
                rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, Vector2.zero, Time.fixedDeltaTime * 2f);
                return; 
            }
        }

        // 2. LOGIC DI CHUYỂN
        float distToPlayer = Vector2.Distance(transform.position, playerTransform.position);

        // Nếu Player lại gần
        if (distToPlayer < detectionRange)
        {
            RunAwayLogic();
        }
        else
        {
            // Player ở xa -> Từ từ trôi về vị trí gốc (hoặc đứng yên tùy bạn)
            ReturnToAnchorLazily();
        }
    }

    void RunAwayLogic()
    {
        Vector2 currentPos = transform.position;
        
        // Hướng trốn chạy cơ bản (Ngược lại hướng Player)
        Vector2 fleeDir = (currentPos - (Vector2)playerTransform.position).normalized;

        // Thêm chút ngẫu nhiên để lạng lách
        Vector2 randomDir = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)) * panicJitter;
        fleeDir += randomDir;

        // --- QUAN TRỌNG: KIỂM TRA GIỚI HẠN VÙNG ---
        float distToAnchor = Vector2.Distance(currentPos, startAnchorPosition);
        
        // Nếu viên đá chạy quá xa điểm gốc
        if (distToAnchor > allowedRadius)
        {
            // Tính hướng quay về trung tâm
            Vector2 returnDir = (startAnchorPosition - currentPos).normalized;
            
            // Pha trộn: 70% muốn quay về, 30% vẫn muốn né Player
            // Điều này giúp nó không bị kẹt cứng ở rìa vòng tròn
            fleeDir = Vector2.Lerp(fleeDir, returnDir, 0.7f);
        }

        fleeDir.Normalize();

        // Né tường (Raycast)
        RaycastHit2D hit = Physics2D.Raycast(currentPos, fleeDir, 1.5f, obstacleLayer);
        if (hit.collider != null)
        {
            fleeDir = Vector2.Reflect(fleeDir, hit.normal);
        }

        // Áp dụng vận tốc
        Vector2 targetVelocity = fleeDir * moveSpeed;
        rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, targetVelocity, Time.fixedDeltaTime * 5f);
    }

    void ReturnToAnchorLazily()
    {
        // Khi không có Player, nếu đá đang ở quá xa điểm gốc, cho nó trôi nhẹ về
        float dist = Vector2.Distance(transform.position, startAnchorPosition);
        if (dist > 1f)
        {
            Vector2 dir = (startAnchorPosition - (Vector2)transform.position).normalized;
            rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, dir * (moveSpeed * 0.3f), Time.fixedDeltaTime);
        }
        else
        {
            // Đã về gần chỗ cũ thì đứng lại
            rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, Vector2.zero, Time.fixedDeltaTime * 2f);
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Vẽ phạm vi phát hiện Player (Đỏ)
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        // Vẽ phạm vi hoạt động cho phép (Xanh lá) - Chỉ đúng khi game chạy vì startAnchorPosition được set lúc Start
        if (Application.isPlaying)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(startAnchorPosition, allowedRadius);
        }
        else
        {
            // Lúc chưa chạy game thì vẽ tạm quanh vị trí đặt
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, allowedRadius);
        }
    }
}