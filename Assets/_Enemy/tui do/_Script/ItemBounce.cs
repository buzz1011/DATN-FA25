using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class ItemBounce : MonoBehaviour
{
    [Header("Lực bắn")]
    public float minForce = 15f;
    public float maxForce = 20f;
    public float torqueForce = 10f;

    [Header("Cảm giác rơi")]
    [Tooltip("Tăng số này để vật rơi nhanh hơn (Mặc định trọng lực là 1)")]
    public float fallMultiplier = 3.5f; 
    public float lowJumpMultiplier = 2f; 

    [Header("Hover Sau Khi Chạm Đất")]
    [Tooltip("Layer của nền/đất. Rất quan trọng!")]
    public LayerMask groundMask;

    [Tooltip("Biên độ lơ lửng")]
    public float hoverAmplitude = 0.08f;
    [Tooltip("Tốc độ lơ lửng")]
    public float hoverSpeed = 2.5f;
    [Tooltip("Vận tốc Y nhỏ hơn mức này mới tính là đáp đất")]
    public float landVelocityThreshold = 0.1f;

    // --- FIX: THÊM BIẾN NÀY ---
    [Header("Sửa lỗi không nảy")]
    [Tooltip("Thời gian (giây) bỏ qua check mặt đất lúc đầu để item kịp bay lên")]
    public float initialIgnoreGroundTime = 0.3f; 
    private float _timerSinceSpawn = 0f;
    // --------------------------

    private Rigidbody2D rb;
    private bool hasLanded = false;
    private Vector3 hoverBasePos;
    private Coroutine hoverCo;
    private Collider2D mainCol;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCol = GetComponent<Collider2D>();
    }

    void OnEnable()
    {
        hasLanded = false;
        StopHoverIfAny();
        
        // --- FIX: Reset timer mỗi lần enable ---
        _timerSinceSpawn = 0f; 
        // ---------------------------------------

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.simulated = true;

#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = Vector2.zero;
#else
        rb.velocity = Vector2.zero;
#endif
        rb.angularVelocity = 0f;
        rb.gravityScale = 1f;

        SetupColliders();
        BounceUp();
    }

    void FixedUpdate()
    {
        if (hasLanded) return;

        // --- FIX: Cập nhật timer ---
        _timerSinceSpawn += Time.fixedDeltaTime;

        // Lấy vận tốc Y
#if UNITY_6000_0_OR_NEWER
        float velocityY = rb.linearVelocity.y;
#else
        float velocityY = rb.velocity.y;
#endif

        // Xử lý Gravity (Rơi nhanh)
        if (velocityY < 0)
        {
            rb.gravityScale = fallMultiplier;
        }
        else
        {
            rb.gravityScale = 1f;
        }

        // --- FIX QUAN TRỌNG NHẤT ---
        // Chỉ kiểm tra tiếp đất nếu đã qua "thời gian an toàn" (initialIgnoreGroundTime)
        if (_timerSinceSpawn > initialIgnoreGroundTime)
        {
            // Logic cũ của bạn: Chạm đất VÀ vận tốc Y nhỏ
            if (IsTouchingGround() && velocityY <= landVelocityThreshold)
            {
                LandAndHover();
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Cũng áp dụng logic thời gian an toàn cho Collision
        if (hasLanded || _timerSinceSpawn <= initialIgnoreGroundTime) return;

        if (groundMask.value != 0)
        {
            if (((1 << collision.gameObject.layer) & groundMask.value) != 0)
                LandAndHover();
        }
        else
        {
            if (!collision.collider.CompareTag("Player"))
                LandAndHover();
        }
    }

    // Các hàm bên dưới giữ nguyên logic cũ của bạn
    bool IsTouchingGround()
    {
        if (groundMask.value == 0) return false;
        return rb.IsTouchingLayers(groundMask);
    }

    void LandAndHover()
    {
        if (hasLanded) return;
        hasLanded = true;

        rb.gravityScale = 0f;
        rb.angularVelocity = 0f;

#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = Vector2.zero;
#else
        rb.velocity = Vector2.zero;
#endif
        rb.bodyType = RigidbodyType2D.Kinematic;

        hoverBasePos = transform.position;
        hoverCo = StartCoroutine(HoverRoutine());
    }

    IEnumerator HoverRoutine()
    {
        float t = 0f;
        while (true)
        {
            if (mainCol != null && !mainCol.enabled) yield break;

            t += Time.deltaTime * hoverSpeed;
            Vector3 pos = hoverBasePos;
            pos.y += Mathf.Sin(t) * hoverAmplitude;
            transform.position = pos;
            yield return null;
        }
    }

    void StopHoverIfAny()
    {
        if (hoverCo != null)
        {
            StopCoroutine(hoverCo);
            hoverCo = null;
        }
    }

    void SetupColliders()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Collider2D playerCol = (player != null) ? player.GetComponent<Collider2D>() : null;
        Collider2D[] myColliders = GetComponents<Collider2D>();

        foreach (var col in myColliders)
        {
            if (col.isTrigger) continue;
            if (playerCol != null)
            {
                Physics2D.IgnoreCollision(col, playerCol, true);
            }
        }
    }

    void BounceUp()
    {
        float dirX = Random.Range(-0.5f, 0.5f); // Tăng góc ngẫu nhiên X lên xíu cho sinh động
        float dirY = 1f;

        Vector2 forceDir = new Vector2(dirX, dirY).normalized;
        float force = Random.Range(minForce, maxForce);

        rb.AddForce(forceDir * force, ForceMode2D.Impulse);

        float torque = Random.Range(-torqueForce, torqueForce);
        rb.AddTorque(torque, ForceMode2D.Impulse);
    }
}