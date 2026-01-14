using UnityEngine;

public class FloatingRock : MonoBehaviour
{
    private Rigidbody2D rb;
    public float floatStrength = 10f;   // lực đẩy lên
    public float damping = 2f;          // độ giảm dao động
    public float waveSpeed = 2f;        // tốc độ lắc lư

    private bool isFloating = false;
    private float baseY;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Lava"))
        {
            isFloating = true;
            baseY = transform.position.y;
            rb.gravityScale = 0.5f; // giảm trọng lực để dễ nổi
        }
    }

    void FixedUpdate()
    {
        if (isFloating)
        {
            float newY = baseY + Mathf.Sin(Time.time * waveSpeed) * 0.1f;
            Vector2 pos = rb.position;
            pos.y = Mathf.Lerp(pos.y, newY, Time.fixedDeltaTime * damping);
            rb.MovePosition(pos);
        }
    }
}
