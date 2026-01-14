using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class FallingPlatform : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Thời gian chờ trước khi đá rơi khi đứng lên trên (giây).")]
    public float fallDelay = 2f;
    [Tooltip("Tốc độ rơi (trọng lực).")]
    public float gravityScale = 3f;
    [Tooltip("Lực đẩy lên khi bị đụng từ dưới.")]
    public float pushUpForce = 5f;
    [Tooltip("Thời gian tự hủy sau khi rơi (nếu không chạm vào đâu).")]
    public float destroyDelay = 5f;
    
    // [MỚI] Thời gian ân hạn 0.5s sau khi bắt đầu rơi
    [Tooltip("Thời gian ân hạn (giây) sau khi rơi. Trong thời gian này, va chạm không phá hủy đá.")]
    public float destructionGracePeriod = 0.5f;

    private Rigidbody2D rb;
    
    private bool isTriggered = false; // Đã kích hoạt
    private bool canBeDestroyed = false; // Sẵn sàng bị phá hủy (sau khi hết ân hạn)

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // KỊCH BẢN 1: KÍCH HOẠT RƠI (Chỉ chạy 1 lần)
        if (!isTriggered && collision.gameObject.CompareTag("Player"))
        {
            Vector2 normal = collision.contacts[0].normal;

            // 1a: Player đứng LÊN TRÊN
            if (normal.y < -0.5f)
            {
                StartCoroutine(FallRoutine(fallDelay));
            }
            // 1b: Player đụng TỪ DƯỚI LÊN
            else if (normal.y > 0.5f)
            {
                StartCoroutine(FallRoutine(0f, true));
            }
        }
        
        // KỊCH BẢN 2: PHÁ HỦY KHI VA CHẠM
        // Điều kiện: Đã sẵn sàng bị phá hủy VÀ va chạm KHÔNG PHẢI là Player
        else if (canBeDestroyed && !collision.gameObject.CompareTag("Player"))
        {
            // Va chạm với bất cứ thứ gì khác (Đất, Tường, Kẻ thù...)
            Destroy(gameObject);
        }
        
        // Nếu va chạm với Player sau khi đã rơi (canBeDestroyed = true)
        // thì không làm gì cả. Player có thể nhảy lên cục đá đang rơi.
    }

    private IEnumerator FallRoutine(float delay, bool pushUp = false)
    {
        // 1. Đánh dấu là đã kích hoạt (để không chạy lại coroutine)
        isTriggered = true; 

        if (delay > 0)
        {
            yield return new WaitForSeconds(delay);
        }

        // 2. Bắt đầu RƠI
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = gravityScale;

        if (pushUp)
        {
            rb.AddForce(Vector2.up * pushUpForce, ForceMode2D.Impulse);
        }
        
        // 3. [MỚI] Chờ hết "thời gian ân hạn"
        // Trong 0.5s này, 'canBeDestroyed' vẫn là false
        // nên va chạm với Player sẽ không phá hủy nó.
        yield return new WaitForSeconds(destructionGracePeriod);

        // 4. [MỚI] Hết ân hạn, BẬT cờ "có thể bị phá hủy"
        canBeDestroyed = true; 
        
        // 5. Hẹn giờ tự hủy dự phòng (nếu rơi xuống vực)
        Destroy(gameObject, destroyDelay);
    }
}