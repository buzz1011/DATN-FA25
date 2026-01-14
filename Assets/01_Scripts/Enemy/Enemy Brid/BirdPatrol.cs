using UnityEngine;

public class BirdPatrol : MonoBehaviour
{
    // Rigidbody để điều khiển chuyển động
    public Rigidbody2D rb;
    // Animator để chuyển animation
    public Animator anim;

    // Hai điểm tuần tra
    public Transform leftPoint;
    public Transform rightPoint;

    [Header("Tốc độ bay")]
    public float patrolSpeed = 2f;

    [Header("Độ lượn sóng khi bay (dao động trục Y)")]
    public float glide = 1f;

    [Header("Độ biến thiên độ cao tối đa")]
    public float heightVariation = 1.2f;

    [Header("Mức tăng độ biến thiên mỗi lần đổi hướng")]
    public float madnessGrowth = 0.15f;

    Vector2 targetPos;   // Mục tiêu tuần tra hiện tại
    bool facingRight = true;

    Vector3 lastPos;
    float debugTimer;

    void Start()
    {
        // Chọn bắt đầu phía gần nhất
        float distLeft = Vector2.Distance(transform.position, leftPoint.position);
        float distRight = Vector2.Distance(transform.position, rightPoint.position);

        targetPos = distLeft < distRight ? leftPoint.position : rightPoint.position;
        transform.position = targetPos;

        UpdateFlip(); // Cập nhật hướng ban đầu
        lastPos = transform.position;
    }

    void Update()
    {
        PatrolMovement();
        DebugPath();
    }

    void PatrolMovement()
    {
        anim.SetBool("Fly", true);

        // Lượn sóng theo hình sin
        float baseY = Mathf.Lerp(leftPoint.position.y, rightPoint.position.y, 0.5f);
        float waveY = Mathf.Sin(Time.time * 2.8f) * glide;
        float finalY = Mathf.Clamp(baseY + waveY, baseY - heightVariation, baseY + heightVariation);

        // Di chuyển đến target theo trục X, và rướn nhẹ theo trục Y
        Vector2 velocity = new Vector2(
            Mathf.Sign(targetPos.x - transform.position.x) * patrolSpeed,
            (finalY - transform.position.y) * 2.5f
        );

        rb.linearVelocity = velocity;

        // Nếu đến nơi => đổi hướng
        if (Mathf.Abs(transform.position.x - targetPos.x) < 0.4f)
        {
            rb.linearVelocity = Vector2.zero;

            targetPos = (targetPos == (Vector2)leftPoint.position)
                        ? rightPoint.position
                        : leftPoint.position;

            // Tăng hoang dã mỗi lần đổi hướng
            heightVariation += madnessGrowth;

            UpdateFlip();
        }

        // Không cho chim bị xoay sai trục (giữ hướng luôn thẳng trong 2D)
        transform.rotation = Quaternion.identity;
    }

    void DebugPath()
    {
        debugTimer += Time.deltaTime;

        // Vẽ đường đi để dễ debug
        if (debugTimer >= 0.08f)
        {
            Debug.DrawLine(lastPos, transform.position, Color.yellow, 3f);
            lastPos = transform.position;
            debugTimer = 0;
        }
    }

    // Update hướng chim bay theo targetPos
    void UpdateFlip()
    {
        bool goRight = targetPos.x > transform.position.x;

        // Flip theo scale.X = -1 là hướng phải trong sprite của bạn
        if (goRight && !facingRight)
        {
            facingRight = true;
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else if (!goRight && facingRight)
        {
            facingRight = false;
            transform.localScale = new Vector3(1, 1, 1);
        }
    }

    // Trả về point tuần tra cho Attack sử dụng
    public Vector2 GetCurrentPatrolPoint()
    {
        return targetPos;
    }

    // Cho Attack gọi khi chim kết thúc bay lên và reset lại tuần tra
    public void ReturnToPatrol(Vector2 newPos)
    {
        transform.position = newPos;
        rb.linearVelocity = Vector2.zero;
        UpdateFlip();
    }

    public float GetPatrolY()
    {
        return Mathf.Lerp(leftPoint.position.y, rightPoint.position.y, 0.5f);
    }
}
