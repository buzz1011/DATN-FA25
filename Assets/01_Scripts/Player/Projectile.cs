// File: Projectile.cs

using UnityEngine;

// ----------------------------------------------------------------------
// Projectile: Đạn người chơi bắn ra
//
// Chức năng:
// - Bay theo hướng được truyền từ PlayerAttack
// - Gây sát thương lên Enemy có HealthSystem
// - Khi chạm mục tiêu → tạo hiệu ứng trúng + chuyển Soul cho Player
// - Tự hủy sau khoảng thời gian tồn tại
//
// KẾT NỐI HỆ THỐNG:
// - PlayerAttack.cs gọi Init(...) để truyền hướng + Owner
// - HealthSystem.cs để gây sát thương
// - EnergyAbsorbManager.cs để hút Soul mỗi hit thành công
// - HitFlashPrefab: hiệu ứng va chạm theo hướng Player
// ----------------------------------------------------------------------

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class Projectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    public float speed = 30f;         // Tốc độ bay của viên đạn
    public float lifetime = 1.5f;     // Thời gian sống nếu không trúng gì
    public int damage = 1;            // Lượng sát thương gây ra
    public string targetTag = "Enemy";// Chỉ tác động lên Enemy

    [Header("Visual FX")]
    public GameObject hitFlashPrefab; // Hiệu ứng nổ ánh sáng khi va chạm

    private Rigidbody2D rb;           
    private float timer;              // Đếm thời gian sống
    private bool hasHit;              // Tránh xử lý trùng khi va nhiều collider
    private EnergyAbsorbManager absorbManager; // Hồi Soul khi trúng Enemy
    private GameObject _owner;        // Player (hoặc AI) bắn viên đạn này
    private Vector2 shootDir;         // Hướng bay được set từ PlayerAttack

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = Vector2.zero;
#else
        rb.velocity = Vector2.zero;
#endif

        rb.gravityScale = 0; // Đạn không bị gravity kéo xuống

        // Collider chỉ trigger, không push enemy
        GetComponent<Collider2D>().isTrigger = true;
    }

    // Hàm này được PlayerAttack gọi NGAY sau khi Instantiate Projectile
    public void Init(Vector2 direction, GameObject owner)
    {
        shootDir = direction.normalized; // Chuẩn hóa hướng
        _owner = owner;                 // Lưu player là người bắn

#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = shootDir * speed;
#else
        rb.velocity = shootDir * speed;
#endif

        absorbManager = owner.GetComponent<EnergyAbsorbManager>();

        // Loại trừ va chạm giữa đạn và Player bắn ra nó
        var ownerCol = owner.GetComponent<Collider2D>();
        var myCol = GetComponent<Collider2D>();
        if (myCol && ownerCol)
            Physics2D.IgnoreCollision(myCol, ownerCol);
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= lifetime)
        {
            SpawnHitFlash(); // Tạo hiệu ứng nổ khi hết thời gian
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (hasHit) return; // Tránh xử lý lại khi trigger nhiều collider
        hasHit = true;

        // Đúng mục tiêu bên Enemy thì gây damage
        if (col.CompareTag(targetTag) && col.TryGetComponent(out HealthSystem health))
        {
            health.TakeDamage(damage, gameObject);

            // Hồi Soul ít nếu đạn do Player bắn
            if (absorbManager)
                absorbManager.AbsorbFromHit(col.transform.position);
        }

        SpawnHitFlash();
        Destroy(gameObject);  // Hủy viên đạn sau khi chạm
    }

    // Tạo hiệu ứng nổ khi đạn chạm hoặc hết lifetime
    private void SpawnHitFlash()
    {
        if (!hitFlashPrefab) return;

        GameObject fx = Instantiate(hitFlashPrefab, transform.position, Quaternion.identity);

        var sr = fx.GetComponent<SpriteRenderer>();

        // Flip theo hướng Player đang facing
        if (_owner && sr)
        {
            bool playerFacingLeft = _owner.transform.localScale.x < 0f;
            sr.flipX = playerFacingLeft;
        }

        Destroy(fx, 0.45f); // Tự hủy sau khi hiệu ứng chạy xong
    }
}
