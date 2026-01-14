using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class RollingRock2D : MonoBehaviour
{
    [Header("Start / Trigger")]
    [Tooltip("Nếu bật, đá sẽ đứng yên (isKinematic=true) tới khi có script gọi Release().")]
    public bool startSleeping = false;

    [Tooltip("Lực đẩy 1 lần khi được Release (nếu muốn đá có cú hích ban đầu). Để (0,0) nếu không cần.")]
    public Vector2 initialImpulse = Vector2.zero;

    [Header("Tự hủy theo thời gian")]
    [Tooltip("Nếu > 0, đá sẽ tự nổ / biến mất sau X giây kể từ lúc Release() (kể cả không đụng gì). Để 0 nếu không dùng.")]
    public float selfDestructAfter = 0f;

    [Header("Player / Wall")]
    public string playerTag = "Player";

    [Tooltip("Layer của tường. Đá nổ kiểu 'đụng tường' khi va chạm với các layer này.")]
    public LayerMask wallLayers;

    [Header("Damage settings")]
    [Tooltip("Sát thương gây cho Player khi đá nổ trúng.")]
    public int damageToPlayer = 20;

    [Header("Explosion VFX")]
    [Tooltip("Prefab VFX nổ (bụi, mảnh đá, ánh sáng...)")]
    public GameObject explodeVfxPrefab;

    [Tooltip("Delay (giây) trước khi hủy viên đá nếu nổ do đụng tường.")]
    public float destroyDelayOnWall = 0.6f;

    [Tooltip("Tốc độ va chạm tối thiểu để cho phép nổ (đụng quá nhẹ thì bỏ qua).")]
    public float minImpactSpeed = 0.5f;

    [Header("Rolling VFX (đuôi đá, không dùng Transform)")]
    [Tooltip("Prefab VFX bụi/lửa khi đá đang lăn.")]
    public GameObject rollingVfxPrefab;

    [Tooltip("Tốc độ tối thiểu để bật VFX lăn.")]
    public float minSpeedForRollingVfx = 0.5f;

    [Tooltip("Khoảng cách phía sau viên đá (theo hướng di chuyển) để đặt VFX.")]
    public float distanceBehind = 0.5f;

    [Tooltip("Đẩy VFX lên/xuống một chút so với tâm viên đá.")]
    public float verticalOffset = -0.1f;

    [Tooltip("Offset Sorting Order so với viên đá. Âm = nằm phía sau.")]
    public int vfxSortingOrderOffset = -1;

    // ==== Private ====
    Rigidbody2D rb;
    SpriteRenderer rockSR;
    GameObject rollingVfxInstance;

    bool hasExploded = false;   // tránh nổ 2 lần
    bool hasReleased = false;   // đã được Release lần đầu chưa
    float releaseTime = 0f;     // thời điểm Release() để tính selfDestructAfter


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rockSR = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        if (startSleeping)
        {
            rb.isKinematic = true;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            hasReleased = false;
        }
        else
        {
            hasReleased = true;
            releaseTime = Time.time;
        }

        // Chưa tạo instance VFX, để khi cần mới tạo
        rollingVfxInstance = null;
    }

    void Update()
    {
        // Tự hủy sau thời gian (nếu có bật selfDestructAfter)
        if (hasReleased && !hasExploded && selfDestructAfter > 0f)
        {
            if (Time.time >= releaseTime + selfDestructAfter)
            {
                Vector2 pos = rb != null ? rb.position : (Vector2)transform.position;
                Explode(pos, destroyInstant: true);
                return;
            }
        }

        // Nếu chưa Release hoặc đã nổ rồi → không cần xử lý VFX lăn
        if (!hasReleased || hasExploded) return;

        HandleRollingVfx();
    }

    // ====== PUBLIC API ======

    /// <summary>
    /// Gọi từ trigger để cho đá bắt đầu rơi/lăn.
    /// </summary>
    public void Release()
    {
        if (hasReleased) return;  // chỉ cho Release 1 lần
        hasReleased = true;
        releaseTime = Time.time;

        if (startSleeping)
        {
            rb.isKinematic = false;
        }

        if (initialImpulse != Vector2.zero)
        {
            rb.AddForce(initialImpulse, ForceMode2D.Impulse);
        }
    }

    // ====== VFX LĂN ======

    void EnsureRollingVfxInstance()
    {
        if (rollingVfxPrefab == null) return;
        if (rollingVfxInstance != null) return;

        rollingVfxInstance = Instantiate(rollingVfxPrefab);

        // Set sorting layer / order để VFX nằm phía sau cục đá
        if (rockSR != null)
        {
            Renderer vfxRenderer = rollingVfxInstance.GetComponent<Renderer>();
            if (vfxRenderer != null)
            {
                vfxRenderer.sortingLayerID = rockSR.sortingLayerID;
                vfxRenderer.sortingOrder = rockSR.sortingOrder + vfxSortingOrderOffset;
            }
        }

        rollingVfxInstance.SetActive(false);
    }

    void HandleRollingVfx()
    {
        if (rollingVfxPrefab == null || rb == null) return;

        float speed = rb.linearVelocity.magnitude;

        // Tốc độ thấp → tắt VFX
        if (speed < minSpeedForRollingVfx)
        {
            if (rollingVfxInstance != null && rollingVfxInstance.activeSelf)
                rollingVfxInstance.SetActive(false);
            return;
        }

        // Đảm bảo đã có instance
        EnsureRollingVfxInstance();
        if (rollingVfxInstance == null) return;

        if (!rollingVfxInstance.activeSelf)
            rollingVfxInstance.SetActive(true);

        // Hướng: theo velocity, nếu gần như đứng yên thì dùng hướng nhìn (flipX)
        Vector2 dir;
        if (rb.linearVelocity.sqrMagnitude > 0.0001f)
        {
            dir = rb.linearVelocity.normalized;
        }
        else if (rockSR != null && rockSR.flipX)
        {
            dir = Vector2.left;
        }
        else
        {
            dir = Vector2.right;
        }

        // Vị trí: phía sau cục đá theo hướng di chuyển + offset Y
        Vector2 pos = rb.position
                      - dir * distanceBehind
                      + Vector2.up * verticalOffset;

        rollingVfxInstance.transform.position = pos;
        rollingVfxInstance.transform.rotation = Quaternion.identity;
    }

    // ====== VA CHẠM & NỔ ======

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (hasExploded) return;

        float impactSpeed = collision.relativeVelocity.magnitude;
        if (impactSpeed < minImpactSpeed) return; // va chạm quá nhẹ

        Collider2D otherCol = collision.collider;
        GameObject other = otherCol.gameObject;

        // 1) Đụng Player → nổ, trừ máu, biến mất ngay
        if (other.CompareTag(playerTag))
        {
            var hp = other.GetComponent<PlayerHealth>();
            if (hp != null)
            {
                // Đổi tên hàm này nếu script HP của bạn khác
                hp.TakeDamage(damageToPlayer);
            }

            Vector2 hitPoint = collision.contacts.Length > 0
                ? collision.contacts[0].point
                : rb.position;

            Explode(hitPoint, destroyInstant: true);
            return;
        }

        // 2) Đụng tường (layer trong wallLayers) → nổ, delay rồi biến mất
        int otherLayer = other.layer;
        bool isWall = (wallLayers.value & (1 << otherLayer)) != 0;
        if (isWall)
        {
            Vector2 hitPoint = collision.contacts.Length > 0
                ? collision.contacts[0].point
                : rb.position;

            Explode(hitPoint, destroyInstant: false);
        }
    }

    void Explode(Vector2 pos, bool destroyInstant)
    {
        if (hasExploded) return;
        hasExploded = true;

        // Hủy/tắt VFX lăn
        if (rollingVfxInstance != null)
        {
            Destroy(rollingVfxInstance);
        }

        // Spawn VFX nổ
        if (explodeVfxPrefab != null)
        {
            Instantiate(explodeVfxPrefab, pos, Quaternion.identity);
        }

        // Tắt va chạm & hình ảnh để coi như đá biến mất
        var col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        var sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.enabled = false;

        // Hủy object
        if (destroyInstant)
        {
            Destroy(gameObject);
        }
        else
        {
            Destroy(gameObject, destroyDelayOnWall);
        }
    }
}
