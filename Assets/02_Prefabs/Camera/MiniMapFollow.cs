using UnityEngine;

public class MiniMapFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target;          // Player

    [Header("Follow Settings")]
    public float followSpeed = 5f;    // Độ mượt khi follow

    [Header("Giới hạn X cho minimap (tâm camera)")]
    public bool useXBounds = false;
    public float minX = -100f;
    public float maxX = 100f;

    [Header("Giới hạn & dead-zone Y")]
    public bool useYBounds = false;
    public float minY = -50f;
    public float maxY = 50f;

    [Tooltip("Player phải lệch Y khỏi camera lớn hơn giá trị này thì minimap mới đổi tầng Y.\n" +
             "Đặt lớn hơn độ cao nhảy, nhỏ hơn khoảng cách giữa các tầng map.")]
    public float verticalDeadZone = 3f;

    private float fixedZ;
    private float currentTargetY; // Y mà minimap đang “khóa” vào

    void Start()
    {
        if (target != null)
        {
            fixedZ = transform.position.z;
            currentTargetY = transform.position.y;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        // ---------- X: luôn follow, có clamp ----------
        float targetX = target.position.x;
        if (useXBounds)
            targetX = Mathf.Clamp(targetX, minX, maxX);

        // ---------- Y: chỉ đổi khi vượt dead-zone ----------
        float desiredY = target.position.y;

        if (useYBounds)
            desiredY = Mathf.Clamp(desiredY, minY, maxY);

        // Nếu player đi đến tầng khác (lệch quá dead-zone) thì cập nhật Y
        if (Mathf.Abs(desiredY - currentTargetY) > verticalDeadZone)
        {
            currentTargetY = desiredY;
        }

        // ---------- Apply vị trí ----------
        Vector3 wantedPos = new Vector3(targetX, currentTargetY, fixedZ);

        transform.position = Vector3.Lerp(
            transform.position,
            wantedPos,
            followSpeed * Time.deltaTime
        );
    }
}
