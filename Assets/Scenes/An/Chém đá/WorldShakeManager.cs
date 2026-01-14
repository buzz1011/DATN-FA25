using UnityEngine;

//
// GẮN LÊN: 1 GameObject rỗng, ví dụ: "WorldShakeManager".
// Script này KHÔNG biết gì về camera, chỉ biết rung 1 Transform bạn chỉ định.
//
// CÁCH DÙNG:
//  - Tạo 1 GameObject rỗng: WorldShakeManager.
//  - Gắn script này.
//  - Gán "target" = MapRoot (object cha chứa cả map, player, enemy...).
//  - Ở chỗ nào cần run (vd: đá bể) → gọi:
//        WorldShakeManager.Instance.Shake(duration, strength);
//
public class WorldShakeManager : MonoBehaviour
{
    public static WorldShakeManager Instance { get; private set; }

    [Header("Mục tiêu để rung (KHÔNG phải camera)")]
    [Tooltip("Transform sẽ bị rung (vd: MapRoot). Nếu để trống sẽ dùng chính object này.")]
    public Transform target;

    [Header("Giá trị mặc định")]
    [Tooltip("Thời gian rung mặc định nếu không truyền tham số (giây).")]
    public float defaultDuration = 0.2f;

    [Tooltip("Độ mạnh rung mặc định.")]
    public float defaultStrength = 0.15f;

    // Biến nội bộ
    Vector3 _baseLocalPos;   // vị trí gốc (local) của target
    float _timeLeft;         // thời gian rung còn lại
    float _strength;         // độ mạnh hiện tại

    private void Awake()
    {
        // Singleton đơn giản
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (target == null)
            target = transform;

        _baseLocalPos = target.localPosition;
    }

    /// <summary>
    /// Gọi từ script khác để rung.
    /// duration/strength <= 0 → dùng giá trị mặc định.
    /// </summary>
    public void Shake(float duration, float strength)
    {
        if (target == null)
            return;

        if (duration <= 0f) duration = defaultDuration;
        if (strength <= 0f) strength = defaultStrength;

        // Nếu đang rung, ưu tiên giữ giá trị lớn hơn
        _timeLeft = Mathf.Max(_timeLeft, duration);
        _strength = Mathf.Max(_strength, strength);
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        if (_timeLeft > 0f)
        {
            _timeLeft -= Time.deltaTime;

            // Random offset nhỏ quanh vị trí gốc
            Vector2 offset = Random.insideUnitCircle * _strength;
            target.localPosition = _baseLocalPos + new Vector3(offset.x, offset.y, 0f);

            // Hết rung → trả lại vị trí gốc
            if (_timeLeft <= 0f)
            {
                target.localPosition = _baseLocalPos;
            }
        }
        else
        {
            // Khi không rung, cập nhật basePos theo chuyển động bình thường (map vẫn có thể di chuyển)
            _baseLocalPos = target.localPosition;
        }
    }
}
