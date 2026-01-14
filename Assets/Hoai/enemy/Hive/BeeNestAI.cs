using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))] // Đảm bảo luôn có Rigidbody2D
public class BeeNestAI : MonoBehaviour
{
    [Header("1. Cài đặt Xuất hiện (Swoop)")]
    public float swoopDistance = 5f; 
    public float swoopSpeed = 5f;    
    private bool hasSwooped = false; 

    [Header("2. Cài đặt Cơ bản")]
    public float patrolRange = 10f;  
    public float moveSpeed = 4f;
    public float detectionRange = 20f; 

    [Header("3. Cài đặt Môi trường (QUAN TRỌNG)")]
    public LayerMask obstacleLayer; // Chọn Layer "Ground" vào đây để ong né tường
    public float checkRadius = 0.5f; // Bán kính kiểm tra va chạm của con ong

    [Header("4. Cài đặt Tấn công")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 2f;      
    private float nextFireTime = 0f;

    [Header("Mục tiêu")]
    private Transform player;
    private Vector2 nestBasePosition; 
    private Vector2 patrolTarget;
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        // Cài đặt Kinematic để KHÔNG bị Player đẩy, KHÔNG chịu trọng lực
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    void Start()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        StartCoroutine(SwoopDownRoutine());
    }

    IEnumerator SwoopDownRoutine()
    {
        Vector2 startPos = transform.position;
        Vector2 targetPos = startPos + (Vector2.down * swoopDistance);

        // Kiểm tra xem điểm hạ cánh có bị kẹt trong tường không
        // Nếu kẹt thì dừng ngay tại chỗ va chạm
        RaycastHit2D hit = Physics2D.Raycast(startPos, Vector2.down, swoopDistance, obstacleLayer);
        if (hit.collider != null)
        {
            targetPos = hit.point + (Vector2.up * 1f); // Dừng cách mặt đất 1 chút
        }

        while (Vector2.Distance(transform.position, targetPos) > 0.1f)
        {
            transform.position = Vector2.MoveTowards(transform.position, targetPos, swoopSpeed * Time.deltaTime);
            yield return null; 
        }

        nestBasePosition = transform.position;
        hasSwooped = true;
        
        PickNewPatrolPoint();
    }

    void Update()
    {
        if (!hasSwooped) return;

        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
            else return;
        }

        float distToPlayer = Vector2.Distance(transform.position, player.position);

        // --- LOGIC CHIẾN ĐẤU ---
        if (distToPlayer <= detectionRange)
        {
            FlipSprite(player.position);

            if (Time.time >= nextFireTime)
            {
                Shoot();
            }
        }
        
        HandlePatrol();
    }

    void HandlePatrol()
    {
        transform.position = Vector2.MoveTowards(transform.position, patrolTarget, moveSpeed * Time.deltaTime);

        if (player == null || Vector2.Distance(transform.position, player.position) > detectionRange)
        {
            FlipSprite(patrolTarget);
        }

        if (Vector2.Distance(transform.position, patrolTarget) < 0.2f)
        {
            PickNewPatrolPoint();
        }
    }

    // --- HÀM CHỌN ĐIỂM THÔNG MINH (TRÁNH TƯỜNG) ---
    void PickNewPatrolPoint()
    {
        // Thử tìm tối đa 10 lần để lấy được 1 điểm không nằm trong tường
        for (int i = 0; i < 10; i++)
        {
            Vector2 randomPoint = nestBasePosition + Random.insideUnitCircle * patrolRange;

            // Kiểm tra xem điểm này có chạm vào Layer Ground không
            if (!Physics2D.OverlapCircle(randomPoint, checkRadius, obstacleLayer))
            {
                patrolTarget = randomPoint; // Điểm này sạch -> Chọn luôn
                return;
            }
        }
        
        // Nếu xui quá cả 10 lần đều trúng tường -> Đứng yên tại chỗ hoặc về tổ
        patrolTarget = nestBasePosition;
    }

    void Shoot()
    {
        if (bulletPrefab != null && firePoint != null)
        {
            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
            
            Vector2 dir = (player.position - firePoint.position).normalized;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            bullet.transform.rotation = Quaternion.Euler(0, 0, angle);
        }

        nextFireTime = Time.time + fireRate;
    }

    void FlipSprite(Vector2 target)
    {
        if (target.x > transform.position.x)
            transform.localScale = new Vector3(-1, 1, 1); 
        else
            transform.localScale = new Vector3(1, 1, 1);  
    }

    void OnDrawGizmosSelected()
    {
        if (!hasSwooped)
        {
            Gizmos.color = Color.white;
            Gizmos.DrawLine(transform.position, transform.position + Vector3.down * swoopDistance);
        }

        Gizmos.color = Color.red;
        Vector3 center = hasSwooped ? (Vector3)nestBasePosition : (transform.position + Vector3.down * swoopDistance);
        Gizmos.DrawWireSphere(center, detectionRange);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(center, patrolRange);
    }
}