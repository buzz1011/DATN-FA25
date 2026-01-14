using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class FairyGuideControllerV2 : MonoBehaviour
{
    [Header("Cấu hình Đường đi")]
    public Transform[] waypoints;
    public float moveSpeed = 3f;
    public float stoppingDistance = 0.2f;

    [Header("Tương tác Player")]
    public float waitDistance = 5f;

    private Transform playerTransform;
    private bool isActivated = false;
    private bool isMoving = false;
    private int currentPointIndex = 0;
    
    // Biến mới: Kiểm tra xem Player có đang đứng trong vùng trigger không
    private bool isPlayerNearby = false; 

    private Vector3 initialScale;
    private Vector3 anchorPosition;

    [Header("Hiệu ứng bay")]
    public float bobbingSpeed = 2f;
    public float bobbingAmount = 0.2f;

    [Header("Hiệu ứng kết thúc")]
    public float fadeSpeed = 1.0f;
    private SpriteRenderer spriteRenderer;

    [Header("Debug")]
    public Color pathColor = Color.yellow;

    void Start()
    {
        initialScale = transform.localScale;
        anchorPosition = transform.position;
        
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            Debug.LogError("Cần có SpriteRenderer để thực hiện hiệu ứng mờ dần!");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = true; // Đánh dấu là Player đang ở gần
            playerTransform = other.transform;

            // Kích hoạt lần đầu
            if (!isActivated)
            {
                isActivated = true;
                isMoving = true;
                Debug.Log("Tinh linh: Đã kích hoạt lần đầu!");
            }
        }
    }

    // Thêm hàm này để biết khi nào Player rời khỏi vùng
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = false; // Player đã đi ra xa
        }
    }

    void Update()
    {
        // Cheat code
        if (Input.GetKeyDown(KeyCode.LeftShift)) moveSpeed += 7.0f;
        else if (Input.GetKeyUp(KeyCode.LeftShift)) moveSpeed -= 7.0f;

        // 1. CHƯA KÍCH HOẠT
        if (!isActivated)
        {
            HoverAtPosition(anchorPosition);
            return;
        }

        if (playerTransform == null) return;

        // --- XỬ LÝ KHI ĐẾN ĐIỂM CUỐI CÙNG ---
        if (currentPointIndex >= waypoints.Length)
        {
            HoverAtPosition(anchorPosition);
            FadeAndDestroy(); 
            return;
        }

        // 2. LOGIC TỰ ĐỘNG BAY TIẾP NẾU PLAYER ĐANG Ở TRONG VÙNG
        // Nếu đang dừng (isMoving = false) VÀ Player đang ở trong vùng (isPlayerNearby = true)
        if (!isMoving && isPlayerNearby)
        {
            isMoving = true;
            Debug.Log("Tinh linh: Player đang ở trong vùng, tự động bay tiếp!");
        }

        // 3. ĐANG ĐỢI (Nếu Player chưa đến)
        if (!isMoving)
        {
            HoverAtPosition(anchorPosition);
            return;
        }

        // 4. DÂY XÍCH (Player rớt lại quá xa khi đang bay)
        float distToPlayer = Vector2.Distance(transform.position, playerTransform.position);
        if (distToPlayer > waitDistance)
        {
            HoverCurrentSpot();
            return;
        }

        // 5. DI CHUYỂN
        MoveToWaypoint();
    }

    void FadeAndDestroy()
    {
        if (spriteRenderer != null)
        {
            Color color = spriteRenderer.color;
            color.a -= fadeSpeed * Time.deltaTime;
            spriteRenderer.color = color;

            if (color.a <= 0)
            {
                Destroy(gameObject);
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void HoverAtPosition(Vector3 pivotPos)
    {
        float newY = pivotPos.y + Mathf.Sin(Time.time * bobbingSpeed) * bobbingAmount;
        transform.position = new Vector3(pivotPos.x, newY, pivotPos.z);
    }

    void HoverCurrentSpot()
    {
        float bobbingY = Mathf.Sin(Time.time * bobbingSpeed) * bobbingAmount * 0.05f;
        transform.position += new Vector3(0, bobbingY, 0);
    }

    void MoveToWaypoint()
    {
        Transform targetPoint = waypoints[currentPointIndex];

        Vector3 direction = (targetPoint.position - transform.position).normalized;
        float wave = Mathf.Sin(Time.time * (bobbingSpeed * 1.2f)) * bobbingAmount;
        Vector3 perpendicular = new Vector3(-direction.y, direction.x, 0);
        Vector3 finalMove = (direction + perpendicular * wave).normalized;

        transform.position += finalMove * moveSpeed * Time.deltaTime;

        if (targetPoint.position.x > transform.position.x)
            transform.localScale = new Vector3(Mathf.Abs(initialScale.x), initialScale.y, initialScale.z);
        else
            transform.localScale = new Vector3(-Mathf.Abs(initialScale.x), initialScale.y, initialScale.z);

        if (Vector2.Distance(transform.position, targetPoint.position) < stoppingDistance)
        {
            anchorPosition = targetPoint.position;
            transform.position = targetPoint.position;

            currentPointIndex++;
            
            // Đến trạm: Tạm dừng lại.
            // Ngay lập tức ở frame tiếp theo của Update, nó sẽ kiểm tra biến 'isPlayerNearby'
            // Nếu Player vẫn đứng đó -> Nó set isMoving = true ngay lập tức -> Bay tiếp mượt mà.
            if (currentPointIndex < waypoints.Length)
            {
                isMoving = false; 
            }
        }
    }

    private void OnDrawGizmos()
    {
        if (waypoints == null || waypoints.Length == 0) return;
        Gizmos.color = pathColor;

        if (!Application.isPlaying && waypoints[0] != null)
            Gizmos.DrawLine(transform.position, waypoints[0].position);

        for (int i = 0; i < waypoints.Length - 1; i++)
        {
            if (waypoints[i] != null && waypoints[i + 1] != null)
            {
                Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
                Gizmos.DrawWireSphere(waypoints[i].position, 0.3f);
            }
        }
        if (waypoints[waypoints.Length - 1] != null)
            Gizmos.DrawWireSphere(waypoints[waypoints.Length - 1].position, 0.3f);
    }
}