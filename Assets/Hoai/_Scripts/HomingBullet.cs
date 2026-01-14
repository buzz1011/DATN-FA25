using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class HomingBullet : MonoBehaviour
{
    [Header("Cài đặt Đạn")]
    public float speed = 2f;            // Vận tốc 2f
    public float lifeTime = 2f;         // Tồn tại 2s (nếu không trúng gì)

    [Header("Hiệu ứng & Sát thương")]
    [Tooltip("Prefab hiệu ứng nổ (VFX) khi chạm bất cứ thứ gì")]
    public GameObject hitVFX;
    public int damage = 10;             // Sát thương (nếu trúng Player)

    private Transform target;
    private bool hasHit = false; // Cờ để đảm bảo chỉ nổ 1 lần

    void Start()
    {
        // 1. Tự hủy sau lifeTime giây nếu không trúng gì (để dọn dẹp)
        Destroy(gameObject, lifeTime);

        // (Có thể cache Player 1 lần ở đây nếu muốn)
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            target = player.transform;
        }
    }

    void Update()
    {
        // Nếu Player thay đổi (respawn, v.v...) thì có thể cập nhật lại mỗi frame
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
            }
        }

        // Nếu đã trúng rồi thì không di chuyển nữa (tránh lỗi frame cuối)
        if (hasHit) return;

        // 3. Logic đuổi theo Player
        if (target != null)
        {
            // Di chuyển từ vị trí hiện tại đến vị trí Player
            transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

            // (Tùy chọn) Xoay đầu đạn về phía Player
            Vector2 dir = target.position - transform.position;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }
        else
        {
            // Nếu Player chết hoặc biến mất, đạn bay thẳng theo hướng hiện tại (trục X local)
            transform.Translate(Vector2.right * speed * Time.deltaTime);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Bỏ qua Enemy (để không tự nổ vào quái) và BoundCam
        if (other.CompareTag("Enemy")) return;
        if (other.name.Contains("BoundCam")) return;

        // Đảm bảo chỉ xử lý va chạm 1 lần duy nhất
        if (hasHit) return;
        hasHit = true;

        // === TRỪ MÁU PLAYER NẾU TRÚNG PLAYER ===
        if (other.CompareTag("Player"))
        {
            // Tìm PlayerHealth trên Player hoặc trên cha của nó
            PlayerHealth health = other.GetComponent<PlayerHealth>();
            if (health == null)
            {
                health = other.GetComponentInParent<PlayerHealth>();
            }

            if (health != null)
            {
                health.TakeDamage(damage);
            }
        }

        // Spawn VFX nổ
        if (hitVFX != null)
        {
            Instantiate(hitVFX, transform.position, Quaternion.identity);
        }

        // Hủy viên đạn
        Destroy(gameObject);
    }
}
