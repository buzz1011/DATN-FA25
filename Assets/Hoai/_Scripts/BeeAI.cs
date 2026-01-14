using UnityEngine;

public class BeeSwoopAI_V2 : MonoBehaviour
{
    [Header("1. Cài đặt Cơ bản")]
    public float patrolRange = 10f;
    public float moveSpeed = 4f;
    public float detectionRange = 10f;

    [Header("2. Cài đặt Tấn công")]
    public GameObject bulletPrefab;
    public Transform firePoint;

    [Tooltip("Khoảng cách GẦN để bắn (2m)")]
    public float closeRange = 2f;       

    [Tooltip("Khoảng cách XA để rút lui (7m)")]
    public float safeDistance = 7f;     

    [Tooltip("Tốc độ khi rút lui")]
    public float retreatSpeed = 6f;     

    // --- THAY ĐỔI MỚI: Thêm biến hồi chiêu ---
    [Header("3. Cài đặt Hồi chiêu")]
    [Tooltip("Thời gian chờ giữa các lần bắn (2s)")]
    public float attackCooldown = 2f; 
    private float nextAttackTime = 0f; // Thời điểm được phép bắn tiếp theo

    // === THÊM PHẦN SÁT THƯƠNG TIẾP XÚC ===
    [Header("4. Sát thương khi chạm Player")]
    [Tooltip("Sát thương gây ra cho Player mỗi lần tick khi đứng trong người ong")]
    public int contactDamage = 10;

    [Tooltip("Khoảng thời gian giữa 2 lần trừ máu khi Player còn đứng trong vùng va chạm")]
    public float contactDamageInterval = 0.5f;

    private float nextContactDamageTime = 0f;
    // === HẾT PHẦN KHAI BÁO SÁT THƯƠNG ===

    // Thêm trạng thái WAITING
    private enum State { PATROL, CHASING_PLAYER, RETREATING, WAITING }
    
    [Header("Debug Trạng Thái")]
    [SerializeField] private State currentState = State.PATROL;

    private Vector2 startPoint;
    private Vector2 patrolDestination;
    private Transform player;

    void Start()
    {
        startPoint = transform.position;
        PickNewPatrolPoint();
    }

    void Update()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
        if (player == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        float distanceToNest = Vector2.Distance(startPoint, transform.position);

        // Logic thoát chiến đấu: Nếu đi quá xa tổ -> Về tuần tra
        if (currentState != State.PATROL && distanceToNest > detectionRange * 1.5f && distanceToPlayer > detectionRange)
        {
            currentState = State.PATROL;
        }
        // Logic phát hiện: Nếu đang tuần tra mà thấy Player -> Đuổi
        else if (currentState == State.PATROL && distanceToPlayer <= detectionRange)
        {
            currentState = State.CHASING_PLAYER;
        }

        // --- MÁY TRẠNG THÁI (STATE MACHINE) ---
        switch (currentState)
        {
            case State.PATROL:
                HandlePatrol();
                break;

            case State.CHASING_PLAYER:
                // Bay lại gần Player
                transform.position = Vector2.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);
                FlipSprite(player.position);

                // Chỉ bắn khi: Đủ gần (2m) VÀ Đã hồi chiêu xong
                if (distanceToPlayer <= closeRange)
                {
                    if (Time.time >= nextAttackTime)
                    {
                        Shoot(); // Bắn -> Set thời gian hồi chiêu
                        currentState = State.RETREATING; // Chuyển sang lùi
                    }
                }
                break;

            case State.RETREATING:
                // Bay lùi ra xa Player
                Vector2 dirAway = (transform.position - player.position).normalized;
                transform.Translate(dirAway * retreatSpeed * Time.deltaTime);
                FlipSprite(player.position); // Vẫn nhìn Player

                // Nếu đã lùi đủ xa (>= 7m)
                if (distanceToPlayer >= safeDistance)
                {
                    // Kiểm tra xem đã hết 2s chưa?
                    if (Time.time >= nextAttackTime)
                    {
                        // Nếu đã hết giờ -> Tấn công tiếp
                        currentState = State.CHASING_PLAYER;
                    }
                    else
                    {
                        // Nếu CHƯA hết giờ -> Chuyển sang chờ
                        currentState = State.WAITING;
                    }
                }
                break;

            case State.WAITING:
                // --- TRẠNG THÁI CHỜ ---
                // Đứng yên (hoặc bay giữ khoảng cách) và nhìn Player
                FlipSprite(player.position);

                // (Tùy chọn) Nếu Player lao vào quá gần trong lúc đang chờ, thì lùi tiếp
                if (distanceToPlayer < safeDistance * 0.8f)
                {
                    Vector2 evadeDir = (transform.position - player.position).normalized;
                    transform.Translate(evadeDir * (moveSpeed * 0.5f) * Time.deltaTime);
                }

                // Kiểm tra liên tục: Đã hết giờ chưa?
                if (Time.time >= nextAttackTime)
                {
                    currentState = State.CHASING_PLAYER; // Hết giờ -> Lao vào lại
                }
                break;
        }
    }

    void HandlePatrol()
    {
        transform.position = Vector2.MoveTowards(transform.position, patrolDestination, moveSpeed * 0.5f * Time.deltaTime);
        if (Vector2.Distance(transform.position, patrolDestination) < 0.2f)
        {
            PickNewPatrolPoint();
        }
        FlipSprite(patrolDestination);
    }

    void PickNewPatrolPoint()
    {
        patrolDestination = startPoint + Random.insideUnitCircle * patrolRange;
    }

    void Shoot()
    {
        if (bulletPrefab != null && firePoint != null)
        {
            Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        }
        
        // --- THIẾT LẬP THỜI GIAN HỒI CHIÊU ---
        // Lần bắn tiếp theo phải sau 'attackCooldown' (2 giây) tính từ bây giờ
        nextAttackTime = Time.time + attackCooldown;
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
        Gizmos.color = Color.yellow; 
        Gizmos.DrawWireSphere(Application.isPlaying ? startPoint : transform.position, detectionRange);

        Gizmos.color = Color.red; 
        Gizmos.DrawWireSphere(transform.position, closeRange);

        Gizmos.color = Color.blue; 
        Gizmos.DrawWireSphere(transform.position, safeDistance);
    }

    // ====== THÊM PHẦN GÂY SÁT THƯƠNG KHI PLAYER ĐỨNG TRONG ONG ======
    private void OnTriggerStay2D(Collider2D other)
    {
        // Chỉ xử lý với Player
        if (!other.CompareTag("Player"))
            return;

        if (Time.time < nextContactDamageTime)
            return;

        // Tìm PlayerHealth trên Player (hoặc cha)
        PlayerHealth health = other.GetComponent<PlayerHealth>();
        if (health == null)
        {
            health = other.GetComponentInParent<PlayerHealth>();
        }

        if (health != null)
        {
            health.TakeDamage(contactDamage);
            nextContactDamageTime = Time.time + contactDamageInterval;
        }
    }
}
