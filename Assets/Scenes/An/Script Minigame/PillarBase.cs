using System;
using UnityEngine;

public abstract class PillarBase : MonoBehaviour
{
    [Header("Visual/SFX (optional)")]
    public Animator animator;
    public string animActivateTrigger = "Activate";
    public AudioSource sfxActivate;

    [Header("Tint (optional) - thân trụ")]
    public SpriteRenderer tintTarget;
    public Color activatedTint = new Color(0.5f, 1f, 1f, 1f);
    public bool tintOnActivate = true;

    [Header("Bulb")]
    [Tooltip("SpriteRenderer của bóng đèn nhỏ (child). Nếu để trống, script sẽ tự tìm child tên 'Bulb'.")]
    public SpriteRenderer bulbRenderer;

    [Tooltip("Để trống 2 ô sprite này nếu bạn chỉ muốn ĐỔI MÀU (không đổi sprite).")]
    public Sprite bulbOffSprite; // optional
    public Sprite bulbOnSprite;  // optional

    [Tooltip("Màu bulb khi CHƯA kích hoạt (đỏ) & ĐÃ kích hoạt (xanh).")]
    public Color bulbOffColor = new Color(1f, 0.2f, 0.2f, 1f);
    public Color bulbOnColor  = new Color(0.2f, 0.9f, 0.4f, 1f);

    [Header("State (read-only)")]
    public bool activated = false;

    public event Action<PillarBase> OnActivated;

    void Reset()            { TryAutoWireBulb(); }
    void OnValidate()       { TryAutoWireBulb(); ApplyVisualByState(); }
    void Start()            { ApplyVisualByState(); }

    protected void ActivateOnce()
    {
        if (activated) return;
        activated = true;

        if (animator && !string.IsNullOrEmpty(animActivateTrigger))
            animator.SetTrigger(animActivateTrigger);

        if (sfxActivate) sfxActivate.Play();

        if (tintOnActivate && tintTarget)
            tintTarget.color = activatedTint;

        // Ưu tiên: có sprite thì đổi sprite; không có thì chỉ đổi màu.
        if (bulbRenderer)
        {
            if (bulbOnSprite) bulbRenderer.sprite = bulbOnSprite;
            bulbRenderer.color = bulbOnColor;
        }

        OnActivated?.Invoke(this);
        OnAfterActivated();
    }

    protected virtual void OnAfterActivated() { }

    void ApplyVisualByState()
    {
        if (!bulbRenderer) return;

        if (activated)
        {
            if (bulbOnSprite) bulbRenderer.sprite = bulbOnSprite;
            bulbRenderer.color = bulbOnColor;
        }
        else
        {
            if (bulbOffSprite) bulbRenderer.sprite = bulbOffSprite;
            bulbRenderer.color = bulbOffColor;
        }
    }

    void TryAutoWireBulb()
    {
        if (bulbRenderer) return;
        // Tìm đúng child tên "Bulb" trước; nếu không có, lấy SpriteRenderer con đầu tiên khác root
        var rends = GetComponentsInChildren<SpriteRenderer>(true);
        foreach (var r in rends)
        {
            if (r.gameObject == this.gameObject) continue; // bỏ root
            if (r.name.Equals("Bulb", StringComparison.OrdinalIgnoreCase))
            {
                bulbRenderer = r;
                return;
            }
        }
        foreach (var r in rends)
        {
            if (r.gameObject == this.gameObject) continue;
            bulbRenderer = r; // fallback
            return;
        }
    }

    // ===== Dev tools (test nhanh trong Editor) =====
    [ContextMenu("Dev/Force Activate")]
    void DevForceActivate()
    {
        ActivateOnce();
        ApplyVisualByState();
    }

    [ContextMenu("Dev/Reset To Inactive")]
    void DevResetInactive()
    {
        activated = false;
        ApplyVisualByState();
    }

    [ContextMenu("Dev/Apply Visuals Now")]
    void DevApplyVisuals() => ApplyVisualByState();
}
