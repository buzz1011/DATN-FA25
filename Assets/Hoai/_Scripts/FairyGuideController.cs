using UnityEngine;
using System.Collections; // Cần cái này để dùng Coroutine

[RequireComponent(typeof(SpriteRenderer))] // Đảm bảo GameObject có SpriteRenderer
public class FairyGuideController : MonoBehaviour
{
    [Header("Cấu hình Đường đi")]
    public Transform[] waypoints;
    public float moveSpeed = 3f;
    public float stoppingDistance = 0.1f;

    [Header("Tương tác Player")]
    public float waitDistance = 5f;
    
    private Transform playerTransform; 
    private bool isActivated = false;
    private int currentPointIndex = 0;
    
    // --- THÊM MỚI ---
    private bool isFinished = false; // Biến kiểm tra xem đã đến đích cuối chưa
    private SpriteRenderer spriteRenderer; // Để chỉnh độ mờ
    // ----------------

    private Vector3 initialScale;
    private Vector3 startPosition; 

    [Header("Hiệu ứng bay")]
    public float bobbingSpeed = 2f;
    public float bobbingAmount = 0.2f;

    [Header("Debug")]
    public Color pathColor = Color.yellow;

    void Start()
    {
        initialScale = transform.localScale;
        startPosition = transform.position; 
        
        // Lấy component SpriteRenderer để sau này chỉnh màu
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActivated && other.CompareTag("Player"))
        {
            isActivated = true;
            playerTransform = other.transform;
            Debug.Log("Tinh linh kích hoạt!");
        }
    }

    void Update()
    {
        // 1. TRẠNG THÁI CHƯA KÍCH HOẠT
        if (!isActivated)
        {
            HoverAtPosition(startPosition);
            return; 
        }

        // --- KIỂM TRA ĐÍCH ĐẾN ---
        // Nếu đã đi hết các điểm
        if (currentPointIndex >= waypoints.Length)
        {
            // Nếu chưa chạy hiệu ứng biến mất thì chạy nó
            if (!isFinished)
            {
                StartCoroutine(DisappearRoutine());
            }
            
            // Trong lúc chờ biến mất, cho nó đứng nhấp nhô tại điểm cuối cho đẹp
            if (waypoints.Length > 0)
            {
                HoverAtPosition(waypoints[waypoints.Length - 1].position);
            }
            return;
        }

        if (playerTransform == null) return;

        // 2. TRẠNG THÁI ĐỢI PLAYER
        float distToPlayer = Vector2.Distance(transform.position, playerTransform.position);
        if (distToPlayer > waitDistance)
        {
            float bobbingY = Mathf.Sin(Time.time * bobbingSpeed) * bobbingAmount * 0.05f;
            transform.position += new Vector3(0, bobbingY, 0);
            return;
        }

        // 3. TRẠNG THÁI DI CHUYỂN
        MoveToWaypoint();
    }

    // --- HÀM MỚI: Xử lý biến mất ---
    IEnumerator DisappearRoutine()
    {
        isFinished = true; // Đánh dấu là đã xong để không gọi lại hàm này nữa

        Debug.Log("Đã đến đích! Chờ 2 giây...");
        
        // Bước 1: Chờ 2 giây
        yield return new WaitForSeconds(2f);

        Debug.Log("Bắt đầu mờ dần...");

        // Bước 2: Mờ dần trong 1 giây
        float duration = 1f;
        float timer = 0f;
        Color startColor = spriteRenderer.color; // Lấy màu hiện tại

        while (timer < duration)
        {
            timer += Time.deltaTime;
            // Tính độ trong suốt (Alpha) giảm dần từ màu gốc về 0
            float newAlpha = Mathf.Lerp(startColor.a, 0f, timer / duration);
            
            // Gán màu mới
            spriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, newAlpha);
            
            yield return null; // Chờ frame tiếp theo
        }

        // Đảm bảo alpha về đúng bằng 0 khi kết thúc
        spriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, 0f);
        
        // Tùy chọn: Tắt script này đi để đỡ tốn tài nguyên (GameObject vẫn còn đó)
        // this.enabled = false; 
    }

    void HoverAtPosition(Vector3 pivotPos)
    {
        float newY = pivotPos.y + Mathf.Sin(Time.time * bobbingSpeed) * bobbingAmount;
        transform.position = new Vector3(pivotPos.x, newY, pivotPos.z);
    }

    void MoveToWaypoint()
    {
        Transform targetPoint = waypoints[currentPointIndex];

        float bobbingY = Mathf.Sin(Time.time * bobbingSpeed) * bobbingAmount;
        Vector3 direction = (targetPoint.position - transform.position).normalized;
        float wave = Mathf.Sin(Time.time * (bobbingSpeed * 1.2f)) * bobbingAmount;
        Vector3 perpendicular = new Vector3(-direction.y, direction.x, 0);
        Vector3 freeFlyOffset = perpendicular * wave; 
        Vector3 finalMove = (direction + freeFlyOffset).normalized;

        transform.position += finalMove * moveSpeed * Time.deltaTime;

        if (targetPoint.position.x > transform.position.x)
            transform.localScale = new Vector3(Mathf.Abs(initialScale.x), initialScale.y, initialScale.z);
        else
            transform.localScale = new Vector3(-Mathf.Abs(initialScale.x), initialScale.y, initialScale.z);

        if (Vector2.Distance(transform.position, targetPoint.position) < stoppingDistance)
        {
            currentPointIndex++;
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
            if (waypoints[i] != null && waypoints[i+1] != null)
            {
                Gizmos.DrawLine(waypoints[i].position, waypoints[i+1].position);
                Gizmos.DrawWireSphere(waypoints[i].position, 0.3f);
            }
        }
        if(waypoints[waypoints.Length - 1] != null)
            Gizmos.DrawWireSphere(waypoints[waypoints.Length - 1].position, 0.3f);
    }
}