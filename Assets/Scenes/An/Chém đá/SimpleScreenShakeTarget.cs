using UnityEngine;

//
// GẮN LÊN: 1 GameObject rỗng, ví dụ "ScreenShakeRoot".
//
// Ý TƯỞNG:
//  - Bạn chọn 1 Transform làm "target" để rung (vd: parent chứa Camera chính).
//  - Script này KHÔNG cần gắn trên camera, KHÔNG cần Cinemachine.
//  - Script khác (tường bể, boss, parry...) chỉ cần gọi:
//        SimpleScreenShakeTarget.Instance.Shake(time, strength);
//

public class SimpleScreenShakeTarget : MonoBehaviour
{
    public static SimpleScreenShakeTarget Instance { get; private set; }

    [Header("Mục tiêu để rung")]
    [Tooltip("Transform sẽ bị rung (vd: parent của Camera). Nếu trống sẽ dùng chính object này.")]
    public Transform target;

    [Header("Giá trị mặc định")]
    [Tooltip("Thời gian rung mặc định nếu không truyền vào (giây).")]
    public float defaultDuration = 0.2f;

    [Tooltip("Độ mạnh rung mặc định.")]
    public float defaultStrength = 0.15f;

    Vector3 _baseLocalPos;
    float _timeLeft;
    float _strength;

    private void Awake()
    {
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
    /// Gọi từ chỗ khác để rung màn hình.
    /// duration/strength <= 0 thì dùng giá trị mặc định.
    /// </summary>
    public void Shake(float duration, float strength)
    {
        if (target == null)
            return;

        if (duration <= 0f) duration = defaultDuration;
        if (strength <= 0f) strength = defaultStrength;

        // Nếu đang rung rồi, lấy giá trị lớn hơn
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

            // Random offset quanh vị trí gốc
            Vector2 offset = Random.insideUnitCircle * _strength;
            target.localPosition = _baseLocalPos + new Vector3(offset.x, offset.y, 0f);

            if (_timeLeft <= 0f)
            {
                target.localPosition = _baseLocalPos;
            }
        }
        else
        {
            // Nếu không rung, cập nhật lại basePos (phòng khi object target bị di chuyển do camera follow)
            _baseLocalPos = target.localPosition;
        }
    }
}
