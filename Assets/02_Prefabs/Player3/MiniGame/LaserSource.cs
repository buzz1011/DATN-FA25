using UnityEngine;
using System.Collections.Generic;
// Cinemachine 3 (Unity 6)
using Unity.Cinemachine;

[RequireComponent(typeof(LineRenderer))]
[DisallowMultipleComponent]
public class LaserSource : MonoBehaviour
{
    [Header("1. Cấu hình Laser")]
    public Transform firePoint;       // Nòng súng
    public float maxDistance = 100f;  // Độ dài tia
    public int maxBounces = 10;       // Số lần nảy
    public LayerMask layerMask;       // Layer Ground + LaserTarget + ...

    [Header("1.1. Giao diện tia (LineRenderer)")]
    [Tooltip("Độ dày đầu tia")]
    [Range(0.01f, 1f)]
    public float startWidth = 0.1f;

    [Tooltip("Độ dày cuối tia")]
    [Range(0.01f, 1f)]
    public float endWidth = 0.1f;

    [Header("1.2. Hiệu ứng bung tia")]
    [Tooltip("Bật = tia sẽ bung dần từ gốc ra thay vì xuất hiện ngay lập tức")]
    public bool useGrowEffect = true;

    [Tooltip("Tốc độ bung tia (đơn vị chiều dài / giây)")]
    public float growSpeed = 40f;

    [Header("2. Điều khiển")]
    public float rotateSpeed = 50f;   // Tốc độ xoay
    public GameObject pressEPrompt;   // UI 'Nhấn E'
    public bool isOn = true;         // Trạng thái laser

    [Header("3. Camera Zoom (Cinemachine)")]
    [Tooltip("Camera Cinemachine sẽ zoom khi điều khiển laser")]
    public CinemachineCamera cineCam;

    [Tooltip("Bật/tắt zoom khi điều khiển laser")]
    public bool enableZoom = true;

    [Tooltip("Size bình thường (zoom mặc định). Nếu <= 0 sẽ auto đọc từ camera lúc Start")]
    public float normalOrthoSize = 0f;

    [Tooltip("Size khi zoom khi điều khiển laser (zoom in/out tuỳ anh set lớn/nhỏ hơn)")]
    public float zoomOrthoSize = 8f;

    [Tooltip("Tốc độ lerp zoom")]
    public float zoomLerpSpeed = 5f;

    [Header("3.1. Dịch camera sang một điểm focus khi zoom")]
    [Tooltip("Điểm camera sẽ focus khi zoom (VD: tạo 1 Empty gần trụ, hơi lệch sang trái)")]
    public Transform zoomFocusTarget;

    private Transform originalFollowTarget;   // Thường là Player
    private LineRenderer lineRenderer;
    private bool isPlayerInRange = false;
    private float currentZAngle = 0f;

    // Cho hiệu ứng bung tia
    private float currentShownLength = 0f;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();

        if (!lineRenderer)
        {
            Debug.LogError("[LaserSource] Không tìm thấy LineRenderer trên " + name);
            return;
        }

        // Setup LineRenderer
        ApplyLineWidth();
        lineRenderer.numCornerVertices = 5;
        lineRenderer.numCapVertices = 5;
        lineRenderer.textureMode = LineTextureMode.Tile;

        lineRenderer.enabled = isOn;
        if (pressEPrompt) pressEPrompt.SetActive(false);

        if (!firePoint)
        {
            Debug.LogError("[LaserSource] Chưa gán firePoint trên " + name);
        }
        else
        {
            currentZAngle = firePoint.localEulerAngles.z;
            Debug.Log("[LaserSource] Start: firePoint = " + firePoint.name + ", góc Z ban đầu = " + currentZAngle);
        }

        // Lưu thông tin camera ban đầu
        if (cineCam)
        {
            if (normalOrthoSize <= 0f)
                normalOrthoSize = cineCam.Lens.OrthographicSize;

            originalFollowTarget = cineCam.Follow;
        }
    }

    void Update()
    {
        if (isPlayerInRange)
        {
            // Bật/Tắt laser
            if (Input.GetKeyDown(KeyCode.E))
            {
                bool newState = !isOn;
                isOn = newState;
                if (lineRenderer) lineRenderer.enabled = isOn;
                Debug.Log("[LaserSource] Nhấn E -> isOn = " + isOn);

                // Reset hiệu ứng bung tia mỗi lần bật lại
                if (isOn)
                    currentShownLength = 0f;

                if (AudioManager.Instance && isOn)
                    AudioManager.Instance.PlaySFX("LaserSwitch");
            }

            // Xoay (W/S hoặc Mũi tên) khi laser đang bật
            if (isOn && firePoint)
            {
                float moveInput = Input.GetAxis("Vertical");
                if (Mathf.Abs(moveInput) > 0.01f)
                {
                    float oldAngle = currentZAngle;
                    currentZAngle += moveInput * rotateSpeed * Time.deltaTime;
                    firePoint.localRotation = Quaternion.Euler(0, 0, currentZAngle);
                    Debug.Log($"[LaserSource] Xoay từ {oldAngle:F2} -> {currentZAngle:F2}");
                }
            }
        }

        if (isOn)
        {
            if (!firePoint)
            {
                Debug.LogError("[LaserSource] isOn nhưng firePoint = null, không thể bắn tia.");
                return;
            }
            CastLaser();
        }
        else
        {
            if (lineRenderer) lineRenderer.positionCount = 0;
            currentShownLength = 0f; // tắt tia thì reset grow
        }

        // Cập nhật zoom + focus camera mỗi frame
        UpdateCameraZoomAndFocus();
    }

    void CastLaser()
    {
        if (!lineRenderer || !firePoint) return;

        // 1. Tính đường đi đầy đủ cho gameplay
        List<Vector3> fullPoints = new List<Vector3>();

        Vector2 origin = firePoint.position;
        Vector2 direction = ((Vector2)firePoint.right).normalized;

        fullPoints.Add(origin);

        bool hitAnyLaserTarget = false;

        for (int i = 0; i < maxBounces; i++)
        {
            Debug.DrawRay(origin, direction * maxDistance, Color.magenta, 0.02f);

            RaycastHit2D hit = Physics2D.Raycast(origin, direction, maxDistance, layerMask);

            if (hit.collider != null)
            {
                Debug.Log($"[LaserSource] Hit {hit.collider.name} (tag = {hit.collider.tag}) at {hit.point}");

                fullPoints.Add(hit.point);

                if (hit.collider.CompareTag("LaserTarget"))
                {
                    // Tìm LaserTarget trên collider, parent, hoặc children
                    LaserTarget target =
                        hit.collider.GetComponent<LaserTarget>() ??
                        hit.collider.GetComponentInParent<LaserTarget>() ??
                        hit.collider.GetComponentInChildren<LaserTarget>();

                    if (target != null)
                    {
                        Debug.Log("[LaserSource] Hit LaserTarget, gọi OnLaserHit() trên " + target.name);
                        hitAnyLaserTarget = true;
                        target.OnLaserHit();
                    }
                    else
                    {
                        Debug.LogWarning("[LaserSource] Tag LaserTarget nhưng KHÔNG tìm thấy component LaserTarget trên " +
                                         hit.collider.name + " (hoặc parent/children).");
                    }

                    // Dừng tia tại LaserTarget
                    break;
                }
                else
                {
                    // PHẢN XẠ – logic cũ
                    Vector2 oldDir = direction;
                    Vector2 reflectedDir = Vector2.Reflect(direction, hit.normal);
                    direction = reflectedDir.normalized;
                    origin = hit.point + (direction * 0.1f);

                    Debug.Log($"[LaserSource] Reflect: oldDir = {oldDir}, newDir = {direction}, newOrigin = {origin}");
                }
            }
            else
            {
                Vector3 endPos = origin + (direction * maxDistance);
                fullPoints.Add(endPos);
                Debug.Log($"[LaserSource] Không trúng collider nào, vẽ thẳng đến {endPos}");
                break;
            }
        }

        if (!hitAnyLaserTarget)
        {
            Debug.Log("[LaserSource] Frame này tia KHÔNG chạm LaserTarget.");
        }

        // 2. Vẽ line với hiệu ứng bung tia
        ApplyGrowEffect(fullPoints);
    }

    private void ApplyGrowEffect(List<Vector3> fullPoints)
    {
        if (fullPoints == null || fullPoints.Count == 0)
        {
            lineRenderer.positionCount = 0;
            return;
        }

        // Không dùng grow effect => vẽ full như cũ
        if (!useGrowEffect)
        {
            lineRenderer.positionCount = fullPoints.Count;
            lineRenderer.SetPositions(fullPoints.ToArray());
            return;
        }

        // Tính tổng chiều dài đường đi
        float totalLength = 0f;
        for (int i = 0; i < fullPoints.Count - 1; i++)
        {
            totalLength += Vector3.Distance(fullPoints[i], fullPoints[i + 1]);
        }

        if (totalLength <= 0.0001f)
        {
            lineRenderer.positionCount = fullPoints.Count;
            lineRenderer.SetPositions(fullPoints.ToArray());
            return;
        }

        // Tăng dần chiều dài hiển thị
        currentShownLength = Mathf.MoveTowards(currentShownLength, totalLength, growSpeed * Time.deltaTime);
        if (currentShownLength > totalLength) currentShownLength = totalLength;

        // Cắt polyline theo currentShownLength
        List<Vector3> renderPoints = new List<Vector3>();
        renderPoints.Add(fullPoints[0]);

        float accumulated = 0f;

        for (int i = 0; i < fullPoints.Count - 1; i++)
        {
            Vector3 a = fullPoints[i];
            Vector3 b = fullPoints[i + 1];
            float segLen = Vector3.Distance(a, b);

            if (currentShownLength <= accumulated)
            {
                break;
            }

            if (currentShownLength >= accumulated + segLen)
            {
                renderPoints.Add(b);
                accumulated += segLen;
            }
            else
            {
                float t = (currentShownLength - accumulated) / segLen;
                Vector3 partialPoint = Vector3.Lerp(a, b, t);
                renderPoints.Add(partialPoint);
                accumulated = currentShownLength;
                break;
            }
        }

        lineRenderer.positionCount = renderPoints.Count;
        lineRenderer.SetPositions(renderPoints.ToArray());
    }

    private void UpdateCameraZoomAndFocus()
    {
        if (!enableZoom || cineCam == null) return;

        // Đang đứng trong vùng + laser đang bật => mode zoom
        bool wantZoom = isPlayerInRange && isOn;

        // 1. Zoom size
        float targetSize = wantZoom ? zoomOrthoSize : normalOrthoSize;
        var lens = cineCam.Lens;
        lens.OrthographicSize = Mathf.Lerp(
            lens.OrthographicSize,
            targetSize,
            zoomLerpSpeed * Time.deltaTime
        );
        cineCam.Lens = lens;

        // 2. Đổi Follow sang điểm zoomFocusTarget khi zoom,
        //    trả về originalFollowTarget khi không zoom.
        if (wantZoom)
        {
            if (zoomFocusTarget != null && cineCam.Follow != zoomFocusTarget)
            {
                cineCam.Follow = zoomFocusTarget;
            }
        }
        else
        {
            if (originalFollowTarget != null && cineCam.Follow != originalFollowTarget)
            {
                cineCam.Follow = originalFollowTarget;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = true;
            if (pressEPrompt) pressEPrompt.SetActive(true);
            Debug.Log("[LaserSource] Player vào vùng điều khiển laser.");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = false;
            if (pressEPrompt) pressEPrompt.SetActive(false);
            Debug.Log("[LaserSource] Player rời vùng điều khiển laser.");
            // Khi rời vùng, UpdateCameraZoomAndFocus sẽ tự đưa camera về normal + Follow lại Player
        }
    }

    private void OnValidate()
    {
        if (!lineRenderer) lineRenderer = GetComponent<LineRenderer>();
        ApplyLineWidth();
    }

    private void ApplyLineWidth()
    {
        if (!lineRenderer) return;
        lineRenderer.startWidth = startWidth;
        lineRenderer.endWidth = endWidth;
    }
}
