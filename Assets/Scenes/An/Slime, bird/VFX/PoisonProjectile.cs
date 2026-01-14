using UnityEngine;

//
// Script gắn lên đạn độc (PF_PoisonProjectile).
// Nhiệm vụ:
//  - Bay theo quỹ đạo cong (parabol): có vận tốc ngang + vận tốc lên ban đầu,
//    sau đó bị Gravity kéo rơi xuống.
//  - Khi va chạm (OnTriggerEnter2D):
//      + Tạo ra vũng độc (slimePoolPrefab) tại vị trí va chạm
//  - Tự hủy sau lifeTime giây cho an toàn
//

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class PoisonProjectile : MonoBehaviour
{
    [Header("Bay theo đường cong")]
    [Tooltip("Tốc độ bay ngang của đạn.")]
    public float horizontalSpeed = 5f;

    [Tooltip("Vận tốc đi lên ban đầu (cao hơn thì cung cong cao hơn).")]
    public float initialUpSpeed = 5f;

    [Tooltip("Thời gian tồn tại tối đa của đạn (phòng khi không trúng gì).")]
    public float lifeTime = 3f;

    [Header("Vũng độc tạo ra khi va chạm")]
    [Tooltip("Prefab vũng độc dưới đất (đã gắn PoisonSlimePool).")]
    public GameObject slimePoolPrefab;

    [Header("Tag & Ignore")]
    [Tooltip("Tag của Player (nếu sau này muốn check riêng).")]
    public string playerTag = "Player";

    [Tooltip("Tag của enemy để bỏ qua va chạm (ví dụ chính con slime).")]
    public string ignoreTag = "Enemy";

    Rigidbody2D _rb;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        // Tự hủy sau lifeTime giây nếu không trúng gì
        Destroy(gameObject, lifeTime);
    }

    /// <summary>
    /// Gọi hàm này ngay sau khi Instantiate để cho đạn bay theo hướng cong.
    /// dir chỉ dùng để lấy chiều trái/phải (dir.x).
    /// </summary>
    public void Launch(Vector2 dir)
    {
        if (_rb == null) _rb = GetComponent<Rigidbody2D>();

        // Xác định bắn sang phải (sign = 1) hay trái (sign = -1)
        float sign = (dir.x >= 0f) ? 1f : -1f;

        // Vận tốc ban đầu: ngang + lên trên
        Vector2 v0 = new Vector2(horizontalSpeed * sign, initialUpSpeed);
        _rb.linearVelocity = v0;

        // Lật sprite theo hướng bay (nếu đạn có sprite)
        if (sign < 0f)
        {
            var s = transform.localScale;
            s.x = -Mathf.Abs(s.x);
            transform.localScale = s;
        }
        else
        {
            var s = transform.localScale;
            s.x = Mathf.Abs(s.x);
            transform.localScale = s;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Bỏ qua va chạm với chính con slime (hoặc enemy khác có cùng tag)
        if (!string.IsNullOrEmpty(ignoreTag) && other.CompareTag(ignoreTag))
            return;

        // Khi đụng cái gì đó -> tạo vũng độc dưới chân
        if (slimePoolPrefab != null)
        {
            Instantiate(slimePoolPrefab, transform.position, Quaternion.identity);
        }

        // Sau khi tạo vũng, hủy đạn
        Destroy(gameObject);
    }
}
