// File: HitFeedback.cs
// ----------------------------------------------------------------------
// QUẢN LÝ TOÀN BỘ HIỆU ỨNG TRÚNG ĐÒN
//
// Mục tiêu:
// - Hiển thị phản hồi khi enemy / player trúng đòn:
//   + White Flash -> nhấn mạnh lực tác động
//   + Alpha Blink -> trạng thái bất tử (Invulnerable / I-Frame)
//   + HitStop -> dừng game ngắn để tạo cảm giác impact
//
// Kết nối với hệ thống khác:
// - HealthSystem.cs → gọi .Play() khi TakeDamage()
// - Animator / Movement → chịu ảnh hưởng HitStop (TimeScale = 0)
// - LayerManager → đổi Layer sang "PlayerIFrame" khi bất tử
//
// Lợi ích cho gameplay:
// cảm giác combat mạnh, sắc nét
// tránh ăn damage liên tục (lock attack spam)
// tối ưu performance: không tạo object mới liên tục
// ----------------------------------------------------------------------

using UnityEngine;
using System;
using System.Collections;
using UnityEngine.Events;

public class HitFeedback : MonoBehaviour
{
    [Header("Sprite Targets")]
    public SpriteRenderer[] spriteRenderers;   // Tất cả sprite cần thay đổi màu
    public bool includeInactiveChildren = true;// Tìm sprite cả trong object disable

    [Header("White Flash (impact)")]
    public float whiteFlashSeconds = 0.10f; // Duy trì flash trắng trong bao lâu
    public int whiteFlashFrames = 3;        // Nếu không dùng time → flash theo số frame
    [ColorUsage(false, true)] public Color whiteFlashColor = new Color(2f, 2f, 2f, 1f); // >1 giúp flash sáng mạnh

    [Header("Alpha Blink (Simplified)")]
    public float blinkFrequency = 10f;
    public float blinkMinAlpha = 0.3f; // Mờ nhất khi blink
    public float blinkMaxAlpha = 1f;   // Hiện rõ nhất

    [Header("Color Intensity (RGB only)")]
    [Tooltip("Điều chỉnh độ sáng màu khi flash. 1 = thường, >1 = sáng mạnh")]
    [Range(0.5f, 3f)] public float colorIntensity = 1f;

    [Header("I-Frames (realtime)")]
    // Trạng thái bất tử không ăn damage tiếp
    public float invulnerableTime = 0.9f;
    public bool refreshInvulnOnHit = false;
    public float hardCapSeconds = 3f;
    public string defaultLayer = "Player";
    public string invulnerableLayer = "PlayerIFrame";

    [Header("Hit Stop (realtime)")]
    // Dừng game trong chốc lát → tạo cảm giác lực đánh
    public float hitStop = 0.08f;

    [Header("Re-hit While Invuln")]
    // Cho phép bị hit stop nhưng không mất máu khi đang invuln
    public bool allowHitStopWhileInvuln = true;
    public float rehitStopDuration = 0.04f;
    public float whiteFlashSecondsWhileInvuln = 0.04f;
    public bool retriggerBlinkWhileInvuln = false;

    [Header("Events")]
    public UnityEvent OnHitTrigger;

    [Header("Shader Color Property")]
    public string colorPropertyName = "_Color"; // property shader cần thay đổi

    // ----------------- STATIC GLOBAL HITSTOP -----------------
    public static event Action<float> OnHitStopBegin;
    public static event Action OnHitStopEnd;
    static int _hitStopCount;
    static float _savedTimeScale = 1f;
    public static float HitStopEndTimeUnscaled { get; private set; }
    public static float HitStopRemainingUnscaled => Mathf.Max(0f, HitStopEndTimeUnscaled - Time.unscaledTime);

    // ----------------- PRIVATE RUNTIME FIELDS -----------------
    int _colorId;
    MaterialPropertyBlock _mpb;
    Color[] _orig;
    bool _isInvuln;
    float _invulnEnd;
    Coroutine _co;
    int _ownedStopTickets = 0;

    void Awake()
    {
        // Lấy tất cả sprite để áp hiệu ứng
        if (spriteRenderers == null || spriteRenderers.Length == 0)
            spriteRenderers = GetComponentsInChildren<SpriteRenderer>(includeInactiveChildren);

        // Lưu màu gốc để reset lại chính xác
        _orig = new Color[spriteRenderers.Length];
        for (int i = 0; i < spriteRenderers.Length; i++)
            _orig[i] = spriteRenderers[i] ? spriteRenderers[i].color : Color.white;

        // Chuẩn bị để set màu không clone material
        _mpb = new MaterialPropertyBlock();
        _colorId = Shader.PropertyToID(colorPropertyName);
    }

    // ----------------- API ĐƯỢC HealthSystem GỌI -----------------
    public void Play()
    {
        if (!gameObject.activeInHierarchy) return;
        OnHitTrigger?.Invoke(); // báo cho Animation/AI biết là đã bị hit

        float now = Time.unscaledTime;
        float newEnd = now + invulnerableTime;
        float hardEnd = now + hardCapSeconds;

        // Nếu đang bất tử thì chỉ flash nhỏ + hitstop ngắn
        if (_isInvuln)
        {
            if (refreshInvulnOnHit) _invulnEnd = Mathf.Min(newEnd, hardEnd);

            if (allowHitStopWhileInvuln)
                StartCoroutine(CoHitStop(rehitStopDuration > 0f ? rehitStopDuration : hitStop));

            if (whiteFlashSecondsWhileInvuln > 0f)
                StartCoroutine(CoMicroWhiteFlash(whiteFlashSecondsWhileInvuln));

            if (retriggerBlinkWhileInvuln && _co == null)
                _co = StartCoroutine(CoAlphaBlinkUntil(_invulnEnd));

            return;
        }

        // Bắt đầu trạng thái Invuln
        _isInvuln = true;
        _invulnEnd = Mathf.Min(newEnd, hardEnd);
        gameObject.layer = LayerMask.NameToLayer(invulnerableLayer);

        if (_co != null) StopCoroutine(_co);
        _co = StartCoroutine(CoWhiteThenAlphaBlink());
    }

    // 1) Flash trắng → 2) Nhấp nháy alpha → Reset invuln
    IEnumerator CoWhiteThenAlphaBlink()
    {
        float end = _invulnEnd;

        // Flash trắng RGB * cường độ sáng
        ApplyColorAll(whiteFlashColor, colorIntensity);

        if (hitStop > 0f) StartCoroutine(CoHitStop(hitStop));

        // Chờ đúng thời gian flash
        if (whiteFlashSeconds > 0f)
            yield return new WaitForSecondsRealtime(Mathf.Max(whiteFlashSeconds, hitStop));
        else
            for (int i = 0; i < Mathf.Max(1, whiteFlashFrames); i++) yield return null;

        RestoreOriginalAll();
        yield return null;

        // Bắt đầu nhấp nháy alpha đến khi hết invuln
        yield return CoAlphaBlinkUntil(end);

        EndInvuln();
    }

    // Nhấp nháy alpha = dấu hiệu không ăn damage
    IEnumerator CoAlphaBlinkUntil(float end)
    {
        float a0 = Mathf.Min(blinkMinAlpha, blinkMaxAlpha);
        float a1 = Mathf.Max(blinkMinAlpha, blinkMaxAlpha);
        float freq = blinkFrequency * 2f * Mathf.PI;
        float t0 = Time.unscaledTime;

        while (Time.unscaledTime < end)
        {
            float t = Time.unscaledTime - t0;
            float alpha = Mathf.Lerp(a0, a1, (Mathf.Sin(t * freq) * 0.5f) + 0.5f);
            ApplyAlphaAll(alpha);
            yield return null;
        }
    }

    IEnumerator CoMicroWhiteFlash(float seconds)
    {
        ApplyColorAll(whiteFlashColor, colorIntensity);
        yield return new WaitForSecondsRealtime(seconds);
        RestoreOriginalAll();
    }

    // ----------------- RENDER COLOR TOOLS -----------------
    void SetSpriteColor(SpriteRenderer sr, Color c)
    {
        sr.GetPropertyBlock(_mpb);
        _mpb.SetColor(_colorId, c);
        sr.SetPropertyBlock(_mpb);
    }

    void ApplyColorAll(Color c, float intensity)
    {
        c.r *= intensity;
        c.g *= intensity;
        c.b *= intensity;
        foreach (var sr in spriteRenderers) SetSpriteColor(sr, c);
    }

    void ApplyAlphaAll(float a)
    {
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            Color baseC = _orig[i]; baseC.a = a;
            SetSpriteColor(spriteRenderers[i], baseC);
        }
    }

    void RestoreOriginalAll()
    {
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            if (spriteRenderers[i])
            {
                spriteRenderers[i].SetPropertyBlock(null);
                spriteRenderers[i].color = _orig[i]; // reset về màu gốc
            }
        }
    }

    // Khi hết bất tử → đổi Layer về mặc định
    void EndInvuln()
    {
        _isInvuln = false;
        if (_co != null) StopCoroutine(_co);
        RestoreOriginalAll();
        gameObject.layer = LayerMask.NameToLayer(defaultLayer);
    }

    // ----------------- GLOBAL HIT STOP SYSTEM -----------------
    IEnumerator CoHitStop(float dur)
    {
        if (_hitStopCount == 0)
        {
            _savedTimeScale = Time.timeScale;
            Time.timeScale = 0;
            HitStopEndTimeUnscaled = Time.unscaledTime + dur;
            OnHitStopBegin?.Invoke(dur);
        }

        _hitStopCount++;
        _ownedStopTickets++;

        yield return new WaitForSecondsRealtime(dur);

        _hitStopCount--;
        _ownedStopTickets = Mathf.Max(0, _ownedStopTickets - 1);

        if (_hitStopCount <= 0)
        {
            Time.timeScale = _savedTimeScale;
            OnHitStopEnd?.Invoke();
        }
    }

    public bool IsInvulnerable() => _isInvuln;

    void OnDisable()
    {
        if (_isInvuln) EndInvuln();

        if (_ownedStopTickets > 0)
        {
            _hitStopCount -= _ownedStopTickets;
            _ownedStopTickets = 0;
            if (_hitStopCount <= 0)
                Time.timeScale = _savedTimeScale;
        }
    }
}
