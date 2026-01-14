using System.Collections;
using UnityEngine;
using UnityEngine.Rendering; // Dùng cho Volume (Post-processing)

[DisallowMultipleComponent]
public class PlayerPoisonByLayer : MonoBehaviour
{
    // ==========================================
    // CÁC BIẾN CẤU HÌNH (GIỮ NGUYÊN LOGIC CŨ)
    // ==========================================

    [Header("Layer của hitbox/đạn/vùng độc")]
    public LayerMask poisonLayer;

    [Header("Poison DoT")]
    public float damagePerTick = 2f;
    public float tickInterval = 1f;
    public float duration = 5f;

    [Header("Behavior")]
    public bool refreshOnRehit = true;
    public bool tickImmediately = true;
    public bool respectInvincible = true;

    [Header("Visual (Character)")]
    public SpriteRenderer targetRenderer;
    public Color baseTint = new Color(0.4f, 1f, 0.4f, 1f); // Xanh lá nhẹ
    public Color peakTint = new Color(0.8f, 1f, 0.8f, 1f); // Xanh sáng chói (khi giật)
    public GameObject poisonVFX;

    [Header("Visual (Full Screen)")]
    public CanvasGroup screenOverlayGroup; // Kéo UI Panel (Image xanh lá) vào đây
    public Volume poisonVolume;            // Kéo Post Process Volume vào đây

    [Header("Full Screen Settings")]
    [Range(0f, 1f)] public float screenBaseIntensity = 0.08f; // Mức nền khi đang bị độc
    [Range(0f, 1f)] public float screenPeakIntensity = 0.35f; // Mức đỉnh khi "giật" (Tăng lên để giật mạnh hơn)
    public float screenFadeIn = 0.15f;
    public float screenFadeOut = 0.2f;

    [Header("Pulse Settings (Hiệu ứng Bo Giật)")]
    [Tooltip("Thời gian giữ màu sáng nhất trước khi mờ dần (QUAN TRỌNG: Để thấp ~0.05-0.1 để tạo cảm giác giật cục)")]
    public float tickPulseHold = 0.08f; 
    [Tooltip("Thời gian mờ dần về màu nền")]
    public float tickPulseDecay = 0.25f;

    public bool useUnscaledTime = true;

    // ==========================================
    // CÁC BIẾN PRIVATE
    // ==========================================
    private PlayerHealth hp; // Đảm bảo bạn có script PlayerHealth
    private Coroutine poisonRoutine;
    private Color originalColor;
    private Coroutine screenFadeRoutine;
    private Coroutine tickPulseRoutine;
    private bool screenOn;

    // ==========================================
    // KHỞI TẠO (AWAKE)
    // ==========================================
    void Awake()
    {
        hp = GetComponent<PlayerHealth>();
        
        // Tự tìm SpriteRenderer nếu chưa gán
        if (targetRenderer == null) targetRenderer = GetComponentInChildren<SpriteRenderer>();
        if (targetRenderer != null) originalColor = targetRenderer.color;

        if (poisonVFX != null) poisonVFX.SetActive(false);

        // Reset màn hình về 0
        ApplyScreenIntensity(0f);
        if (screenOverlayGroup != null)
        {
            screenOverlayGroup.blocksRaycasts = false;
            screenOverlayGroup.interactable = false;
            screenOverlayGroup.gameObject.SetActive(false);
        }
        if (poisonVolume != null) poisonVolume.weight = 0f;
    }

    // ==========================================
    // XỬ LÝ VA CHẠM (TRIGGER / COLLISION)
    // ==========================================
    private void OnTriggerEnter2D(Collider2D other) 
    { 
        if (IsInLayerMask(other.gameObject.layer, poisonLayer)) ApplyPoison(); 
    }
    
    private void OnCollisionEnter2D(Collision2D col) 
    { 
        if (IsInLayerMask(col.collider.gameObject.layer, poisonLayer)) ApplyPoison(); 
    }

    // ==========================================
    // LOGIC TRÚNG ĐỘC (CORE LOGIC)
    // ==========================================
    private void ApplyPoison()
    {
        if (hp == null) return; 
        // Logic kiểm tra chết tùy thuộc script PlayerHealth của bạn, tạm thời check null
        
        if (poisonRoutine != null)
        {
            if (!refreshOnRehit) return;
            StopCoroutine(poisonRoutine);
        }
        poisonRoutine = StartCoroutine(PoisonRoutine());
    }

    private IEnumerator PoisonRoutine()
    {
        SetVisual(true); // Bật hiệu ứng hình ảnh
        
        float timeLeft = Mathf.Max(0f, duration);
        
        if (tickImmediately) PoisonTick(); // Gây dmg ngay lập tức

        while (timeLeft > 0f)
        {
            if (hp == null) break; // Check chết ở đây nếu cần

            // Chờ đến lần tick tiếp theo
            yield return new WaitForSeconds(Mathf.Max(0.05f, tickInterval));
            
            timeLeft -= tickInterval;
            
            if (timeLeft > 0f) PoisonTick();
        }

        SetVisual(false); // Tắt hiệu ứng
        poisonRoutine = null;
    }

    private void PoisonTick()
    {
        if (hp == null) return;
        
        // Gây sát thương (Dựa trên script Health cũ của bạn)
        hp.TakeDamageDOT(damagePerTick, respectInvincible);
        
        // Kích hoạt hiệu ứng giật màn hình
        TriggerTickPulse();
    }

    // ==========================================
    // QUẢN LÝ VISUAL (BẬT/TẮT CHUNG)
    // ==========================================
    private void SetVisual(bool on)
    {
        if (poisonVFX != null) poisonVFX.SetActive(on);
        
        // Khi bật độc: đổi màu nhân vật sang xanh (baseTint)
        // Khi tắt: trả về màu gốc
        if (targetRenderer != null) targetRenderer.color = on ? baseTint : originalColor;
        
        SetScreen(on);
    }

    private void SetScreen(bool on)
    {
        if (screenOn == on) return;
        screenOn = on;

        if (on && screenOverlayGroup != null) screenOverlayGroup.gameObject.SetActive(true);

        if (screenFadeRoutine != null) StopCoroutine(screenFadeRoutine);
        
        // Fade in hoặc Fade out màn hình xanh
        screenFadeRoutine = StartCoroutine(on ? FadeTo(screenBaseIntensity, screenFadeIn) : FadeTo(0f, screenFadeOut));

        if (!on)
        {
            // Tắt pulse khi hết độc
            if (tickPulseRoutine != null) StopCoroutine(tickPulseRoutine);
            tickPulseRoutine = null;
            if (targetRenderer != null) targetRenderer.color = originalColor;
        }
    }

    private IEnumerator FadeTo(float target, float fadeTime)
    {
        float start = GetScreenIntensity();
        float t = 0f; 
        float d = Mathf.Max(0.001f, fadeTime);

        while (t < d)
        {
            t += DeltaTime();
            float a = Mathf.Clamp01(t / d);
            ApplyScreenIntensity(Mathf.Lerp(start, target, a));
            yield return null;
        }
        ApplyScreenIntensity(target);

        if (target == 0f && screenOverlayGroup != null) screenOverlayGroup.gameObject.SetActive(false);
        screenFadeRoutine = null;
    }

    // ==========================================
    // LOGIC BO GIẬT (PULSE EFFECT) - ĐÃ SỬA ĐỔI
    // ==========================================
    private void TriggerTickPulse()
    {
        if (!screenOn) return;
        
        // Stop coroutine cũ để giật cái mới ngay lập tức
        if (tickPulseRoutine != null) StopCoroutine(tickPulseRoutine);
        tickPulseRoutine = StartCoroutine(TickPulseRoutine());
    }

    private IEnumerator TickPulseRoutine()
    {
        // 1. SHOCK: Đẩy lên mức cao nhất NGAY LẬP TỨC (Không Fade)
        float shockIntensity = Mathf.Max(screenBaseIntensity, screenPeakIntensity);
        ApplyScreenIntensity(shockIntensity);

        if (targetRenderer != null) targetRenderer.color = peakTint; // Nhân vật sáng lên

        // 2. HOLD: Giữ nguyên trong khoảnh khắc cực ngắn (tạo cảm giác khựng/giật)
        float holdTimer = 0f;
        while (holdTimer < tickPulseHold && screenOn)
        {
            holdTimer += DeltaTime();
            yield return null;
        }

        // 3. DECAY: Từ từ giảm về mức nền (Base)
        float t = 0f;
        float d = Mathf.Max(0.01f, tickPulseDecay);

        while (t < d && screenOn)
        {
            t += DeltaTime();
            float a = Mathf.Clamp01(t / d);

            // Lerp màn hình từ Đỉnh về Nền
            ApplyScreenIntensity(Mathf.Lerp(shockIntensity, screenBaseIntensity, a));

            // Lerp màu nhân vật từ Đỉnh về Nền
            if (targetRenderer != null)
            {
                targetRenderer.color = Color.Lerp(peakTint, baseTint, a);
            }

            yield return null;
        }

        // 4. KẾT THÚC: Chốt lại giá trị nền để chắc chắn không bị lệch
        if (screenOn)
        {
            ApplyScreenIntensity(screenBaseIntensity);
            if (targetRenderer != null) targetRenderer.color = baseTint;
        }
        
        tickPulseRoutine = null;
    }

    // ==========================================
    // CÁC HÀM TIỆN ÍCH (HELPER)
    // ==========================================
    private void ApplyScreenIntensity(float v)
    {
        v = Mathf.Clamp01(v);
        if (screenOverlayGroup != null) screenOverlayGroup.alpha = v;
        if (poisonVolume != null) poisonVolume.weight = v;
    }

    private float GetScreenIntensity()
    {
        if (poisonVolume != null) return poisonVolume.weight;
        if (screenOverlayGroup != null) return screenOverlayGroup.alpha;
        return 0f;
    }

    private float DeltaTime() => useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;

    private bool IsInLayerMask(int layer, LayerMask mask)
    {
        return (mask.value & (1 << layer)) != 0;
    }
}