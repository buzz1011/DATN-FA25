using UnityEngine;

//
// Gắn script này lên cục đá.
// Yêu cầu có Rigidbody2D + Collider2D.
// Nên để Rigidbody2D.bodyType = Kinematic (đá tự di chuyển, không bị Gravity kéo).
//
[RequireComponent(typeof(Rigidbody2D))]
public class RockMoveLeftRight : MonoBehaviour
{
    [Header("Khoảng di chuyển trái - phải")]
    [Tooltip("Đá sẽ di chuyển từ vị trí ban đầu sang trái phải trong khoảng này (tính theo đơn vị world).")]
    public float moveDistance = 3f;

    [Header("Tốc độ di chuyển (đơn vị / giây)")]
    public float speed = 2f;

    [Header("Đứng chờ ở 2 đầu (giây)")]
    [Tooltip("Đá sẽ dừng lại ở mỗi đầu trong từng này giây rồi mới quay đầu.")]
    public float waitAtEdge = 0.5f;

    [Header("Hướng đi ban đầu")]
    [Tooltip("True = đi sang phải trước, False = đi sang trái trước.")]
    public bool startMoveRight = true;

    // --- Biến nội bộ ---
    Rigidbody2D _rb;
    Vector2 _startPos;   // vị trí ban đầu của đá
    int _dir;            // +1 = phải, -1 = trái
    float _waitTimer;    // đếm thời gian chờ ở đầu

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();

        // Lưu vị trí ban đầu
        _startPos = _rb.position;

        // Hướng di chuyển ban đầu
        _dir = startMoveRight ? 1 : -1;
    }

    private void FixedUpdate()
    {
        // Nếu đang trong thời gian chờ ở đầu thì không di chuyển
        if (_waitTimer > 0f)
        {
            _waitTimer -= Time.fixedDeltaTime;

            // Giữ vận tốc X = 0 để đá không bị trôi
            _rb.linearVelocity = new Vector2(0f, _rb.linearVelocity.y);
            return;
        }

        // Tính vị trí X mục tiêu ở bên trái hoặc phải
        float targetX = _startPos.x + _dir * moveDistance;

        // Tính X mới mỗi frame (MoveTowards cho di chuyển mượt)
        float newX = Mathf.MoveTowards(_rb.position.x, targetX, speed * Time.fixedDeltaTime);

        // Giữ nguyên Y hiện tại, chỉ thay đổi X
        Vector2 newPos = new Vector2(newX, _rb.position.y);

        // Di chuyển bằng MovePosition (hợp với Rigidbody2D + va chạm)
        _rb.MovePosition(newPos);

        // Nếu gần chạm tới đầu (targetX) → đổi hướng + chờ
        if (Mathf.Abs(newX - targetX) < 0.01f)
        {
            // Đổi hướng: +1 <-> -1
            _dir *= -1;

            // Set thời gian chờ
            _waitTimer = waitAtEdge;
        }
    }

    // Vẽ Gizmos để nhìn trong Scene cho rõ đá sẽ chạy tới đâu
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        // Lấy vị trí tâm để vẽ (khi đang Play thì dùng startPos, còn không thì dùng transform.position)
        Vector3 center = Application.isPlaying ? (Vector3)_startPos : transform.position;

        Vector3 left = center + Vector3.left * moveDistance;
        Vector3 right = center + Vector3.right * moveDistance;

        Gizmos.DrawLine(left, right);
        Gizmos.DrawSphere(left, 0.05f);
        Gizmos.DrawSphere(right, 0.05f);
    }
}
