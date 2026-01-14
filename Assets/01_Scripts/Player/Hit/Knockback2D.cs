// File: Knockback2D.cs
// ----------------------------------------------------------------------
// QUẢN LÝ HIỆU ỨNG KNOCKBACK / SHOVE (ĐẨY LÙI)
// - Không sử dụng AddForce() → Không gây rung / unpredictable physics
// - Di chuyển trực tiếp vị trí → cảm giác combat chính xác, có kiểm soát
// - Chạy được trong Hit Stop nhờ dùng "unscaled time"
//
// KẾT NỐI HỆ THỐNG:
// - HealthSystem.cs -> Gọi ApplyFromPoint khi Enemy bị đánh trúng
// - HitFeedback.cs -> Cho biết hitStop để sync chuyển động
// - Rigidbody2D -> Đảm bảo tương tác vật lý vẫn giữ nguyên force khác
//
// ƯU ĐIỂM:
// Không ảnh hưởng trọng lực và vận tốc hiện tại
// Knockback chính xác theo AnimationCurve (độ nảy)
// Dễ chỉnh hướng: từ Player, từ vị trí đánh, theo localScale
// Không bug khi hit nhiều đòn liên tục — coroutine quản lý đúng cách
// ----------------------------------------------------------------------

using UnityEngine;
using System.Collections;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D))]
public class Knockback2D : MonoBehaviour
{
    [Header("Shove (đẩy trực tiếp, không dùng lực)")]
    [Tooltip("Vector knockback WORLD SPACE.\nX = đẩy ngang, Y = hất lên/đè xuống.")]
    public Vector2 shoveVector = new Vector2(0.8f, 0f);

    [Tooltip("Thời gian dịch chuyển khi KHÔNG có hit-stop (giây: unscaled time).")]
    public float shoveDurationNoStop = 0.06f;

    [Tooltip("Đường cong tăng tốc giúp knockback có cảm giác bật lại thay vì đi đều.")]
    public AnimationCurve shoveCurve =
        AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("Facing")]
    [Tooltip("TRUE = lấy hướng từ localScale.x (âm = trái, dương = phải).")]
    public bool useLocalScaleForFacing = true;

    [Header("Write Mode")]
    [Tooltip("TRUE = transform.position (ổn định nhất).\nFALSE = rb.position (ưu tiên nếu sync physics).")]
    public bool writeTransform = true;

    private Rigidbody2D rb;
    private HitFeedback hitFx;   // Để đồng bộ thời gian shove với hit-stop
    private Coroutine shoveCo;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        TryGetComponent(out hitFx);
    }

    // ------------------------------------------------------
    // API 1: Gọi khi biết hướng đẩy rõ ràng từ attack
    // ------------------------------------------------------
    public void Apply(float directionSign)
    {
        if (!gameObject.activeInHierarchy) return;

        // Chuẩn hóa hướng: fallback nếu directionSign == 0
        float dir = Mathf.Sign(directionSign);
        if (dir == 0f) dir = 1f;

        // Lấy thời gian HitStop từ HitFeedback để knockback ăn theo HitStop
        float stopDur = (hitFx != null) ? Mathf.Max(0f, hitFx.hitStop) : 0f;

        if (shoveCo != null) StopCoroutine(shoveCo);
        shoveCo = StartCoroutine(CoShove(dir, stopDur));
    }

    // ------------------------------------------------------
    // API 2: Knockback theo hướng nhân vật đang facing
    // Ví dụ: Enemy bị player chém -> enemy bị đẩy về sau
    // ------------------------------------------------------
    public void ApplyByFacing()
    {
        float sign =
            useLocalScaleForFacing ?
            Mathf.Sign(Mathf.Approximately(transform.localScale.x, 0f) ?
                       1f : transform.localScale.x)
            :
            1f;

        Apply(sign);
    }

    // ------------------------------------------------------
    // API 3: Knockback dựa theo vị trí va chạm
    // attackPoint.x < target.x => đẩy về phải
    // ------------------------------------------------------
    public void ApplyFromPoint(Vector2 attackPoint)
    {
        float sign = Mathf.Sign(transform.position.x - attackPoint.x);
        if (Mathf.Approximately(sign, 0f)) sign = 1f;
        Apply(sign);
    }

    // ------------------------------------------------------
    // COROUTINE chính di chuyển vật thể Knockback
    // ------------------------------------------------------
    private IEnumerator CoShove(float dir, float hitStopDuration)
    {
        Vector2 start = rb.position;
        Vector2 end = start + new Vector2(shoveVector.x * dir, shoveVector.y);

        // Chặn xoay không mong muốn nhưng giữ linearVelocity để jump / grav hoạt động
        if (rb) rb.angularVelocity = 0f;

        // Thời gian ưu tiên HitStop nếu có → tạo tác động đồng bộ
        float dur = hitStopDuration > 0f ? hitStopDuration : shoveDurationNoStop;

        // Knockback tức thời nếu thời gian gần 0
        if (dur <= 0f)
        {
            if (writeTransform) transform.position = end;
            else rb.position = end;
            shoveCo = null;
            yield break;
        }

        // Knockback tween theo AnimationCurve
        float t = 0f;
        while (t < dur)
        {
            t += Time.unscaledDeltaTime; // Chạy ngay cả khi Time.timeScale = 0
            float k = Mathf.Clamp01(t / dur);
            float curveK = shoveCurve.Evaluate(k);

            Vector2 p = Vector2.LerpUnclamped(start, end, curveK);
            if (writeTransform) transform.position = p;
            else rb.position = p;

            yield return null;
        }

        // Chốt vị trí cuối cùng cho chính xác
        if (writeTransform) transform.position = end;
        else rb.position = end;

        shoveCo = null;
    }
}
