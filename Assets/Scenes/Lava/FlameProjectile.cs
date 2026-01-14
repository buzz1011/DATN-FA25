using UnityEngine;

public class FlameProjectile : MonoBehaviour
{
    public float speed = 5f;
    public int damage = 1;
    public float maxDistance = 0.07f;  // Đạn sẽ bay 7cm
    public float targetZ = -61f;       // Z mục tiêu muốn chạy đến
    public float zSpeed = 3f;          // Tốc độ thay đổi Z

    private Vector3 startPos;
    private Vector2 direction;

    void Start()
    {
        startPos = transform.position;

        // Hướng bắn
        direction = transform.right;
    }

    void Update()
    {
        // 1. Di chuyển theo hướng bắn
        transform.Translate(direction * speed * Time.deltaTime, Space.World);

        // 2. Tăng dần Z từ 0 → -61
        Vector3 pos = transform.position;
        pos.z = Mathf.Lerp(pos.z, targetZ, Time.deltaTime * zSpeed);
        transform.position = pos;

        // 3. Tự hủy khi đi hết khoảng cách
        if (Vector3.Distance(startPos, transform.position) >= maxDistance)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerHealth hp = collision.GetComponent<PlayerHealth>();
            if (hp != null)
                hp.TakeDamage(damage);

            Destroy(gameObject); // Khi trúng player thì biến mất
        }
    }
}
