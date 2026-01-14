using UnityEngine;

public class MovingRock : MonoBehaviour
{
    [Header("Cài đặt di chuyển")]
    public float moveDistance = 1.5f;   // khoảng cách di chuyển lên/xuống
    public float speed = 2f;            // tốc độ di chuyển
    public bool startUp = true;         // bắt đầu đi lên hay xuống

    private Vector3 startPos;
    private bool movingUp;

    void Start()
    {
        startPos = transform.position;

        // Thiết lập hướng ban đầu dựa trên vị trí (x) để xen kẽ
        // Nếu x chẵn thì đảo hướng so với startUp
        movingUp = (Mathf.FloorToInt(transform.position.x) % 2 == 0) ? startUp : !startUp;

        // (Tuỳ chọn) lệch pha nhẹ cho chuyển động tự nhiên hơn
        transform.position += Vector3.up * Random.Range(-moveDistance / 2f, moveDistance / 2f);
    }

    void Update()
    {
        float step = speed * Time.deltaTime;

        if (movingUp)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                startPos + Vector3.up * moveDistance,
                step
            );

            if (Vector3.Distance(transform.position, startPos + Vector3.up * moveDistance) < 0.01f)
                movingUp = false;
        }
        else
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                startPos - Vector3.up * moveDistance,
                step
            );

            if (Vector3.Distance(transform.position, startPos - Vector3.up * moveDistance) < 0.01f)
                movingUp = true;
        }
    }
}
