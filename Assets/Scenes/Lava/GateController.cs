using UnityEngine;

public class GateController : MonoBehaviour
{
    private Rigidbody2D rb;
    private Vector3 startPosition;
    private bool hasFallen = false;
    private bool isLifting = false;
    public float liftSpeed = 2f; // tốc độ kéo cửa lên

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position;
    }

    void Update()
    {
        // Nếu đang kéo lên (sau khi boss chết)
        if (isLifting)
        {
            transform.position = Vector3.MoveTowards(transform.position, startPosition, liftSpeed * Time.deltaTime);
        }
    }

    // Gọi khi player chạm điểm trigger
    public void DropGate()
    {
        if (!hasFallen)
        {
            rb.bodyType = RigidbodyType2D.Dynamic; // đổi sang dynamic cho rớt
            hasFallen = true;
        }
    }

    // Gọi khi boss chết
    public void LiftGate()
    {
        rb.bodyType = RigidbodyType2D.Kinematic; // khóa lại
        isLifting = true; // bắt đầu kéo lên
    }
}
