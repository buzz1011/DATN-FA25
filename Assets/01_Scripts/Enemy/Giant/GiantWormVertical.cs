using UnityEngine;

// Nếu Cinemachine 3 (Unity 6) chỉ dùng ở script khác, nên ở đây không cần
// using Unity.Cinemachine;

[DisallowMultipleComponent]
public class GiantWormVertical : MonoBehaviour
{
    [Header("=== Điểm giới hạn theo trục Y ===")]
    public Transform bottomPoint;
    public Transform topPoint;

    [Header("=== Cài đặt di chuyển ===")]
    public float moveSpeed = 2f;
    public bool startFromBottom = true;
    public bool loopUpDown = true;

    [Header("=== Cài đặt xoay ===")]
    public float upRotationZ = -90f;
    public float downRotationZ = 90f;
    public float rotationSpeed = 5f;

    private bool movingUp;

    void Start()
    {
        if (!bottomPoint || !topPoint)
        {
            Debug.LogWarning("GiantWormVertical: Chưa gán bottomPoint hoặc topPoint!");
            enabled = false;
            return;
        }

        // Đặt vị trí bắt đầu (giữ nguyên X/Z, chỉ đổi Y)
        Vector3 pos = transform.position;
        pos.y = startFromBottom ? bottomPoint.position.y : topPoint.position.y;
        transform.position = pos;

        movingUp = startFromBottom;

        // Xoay ban đầu đúng hướng
        float startRotZ = movingUp ? upRotationZ : downRotationZ;
        transform.rotation = Quaternion.Euler(0f, 0f, startRotZ);

        var rb = GetComponent<Rigidbody2D>();
        if (rb) rb.freezeRotation = true;
    }

    void Update()
    {
        if (!bottomPoint || !topPoint) return;

        // 1. Di chuyển lên / xuống
        float targetY = movingUp ? topPoint.position.y : bottomPoint.position.y;
        Vector3 current = transform.position;
        Vector3 targetPos = new Vector3(current.x, targetY, current.z);

        transform.position = Vector3.MoveTowards(
            current,
            targetPos,
            moveSpeed * Time.deltaTime
        );

        // 2. Xoay theo hướng
        float targetRotZ = movingUp ? upRotationZ : downRotationZ;
        Quaternion targetRot = Quaternion.Euler(0f, 0f, targetRotZ);
        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            targetRot,
            rotationSpeed * Time.deltaTime
        );

        // 3. Đổi hướng khi chạm mốc
        if (Mathf.Abs(transform.position.y - targetY) <= 0.01f)
        {
            if (!loopUpDown)
            {
                enabled = false;
                return;
            }

            movingUp = !movingUp;
        }
    }

    void OnDrawGizmosSelected()
    {
        if (bottomPoint && topPoint)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(bottomPoint.position, topPoint.position);
            Gizmos.DrawWireSphere(bottomPoint.position, 0.3f);
            Gizmos.DrawWireSphere(topPoint.position, 0.3f);
        }
    }
}
