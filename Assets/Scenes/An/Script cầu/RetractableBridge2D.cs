using System.Collections;
using UnityEngine;
using UnityEngine.Events;

// KHÔNG dùng "using System.Numerics;"
public class RetractableBridge2D : MonoBehaviour
{
    public enum MotionMode { ScriptLerp, Animator }

    [Header("Motion mode")]
    [Tooltip("ScriptLerp: cầu trượt bằng code.\nAnimator: cầu trượt theo clip (đã Record).")]
    public MotionMode motionMode = MotionMode.Animator;

    [Header("Moving piece")]
    public Transform deck;                                     // Transform mặt cầu
    public UnityEngine.Vector2 retractLocalOffset = new UnityEngine.Vector2(-6f, 0f); // ScriptLerp
    public float retractTime = 1.0f;                           // ScriptLerp
    public float extendTime = 1.0f;                            // ScriptLerp
    public AnimationCurve ease = AnimationCurve.EaseInOut(0, 0, 1, 1); // ScriptLerp

    [Header("Collision")]
    public Collider2D[] solidColliders;                        // KÉO tất cả collider sàn vào đây
    public bool disableCollidersAtEnd = true;                  // ScriptLerp: tắt gần cuối hành trình
    [Range(0f, 1f)] public float collidersDisableAt = 0.9f;     // ScriptLerp: mốc tắt

    [Header("State")]
    public bool startExtended = true;                          // ban đầu mở (đi được)

    [Header("Collider Options")]
    public bool alwaysDisableColliders = false;
    public bool instantDisableOnRetract = true;
    public bool autoEnableCollidersOnExtend = true;
    public float enableDelayOnExtend = 0.9f;

    [Header("Animation (Animator mode)")]
    public Animator deckAnimator;
    public string triggerRetract = "Retract";
    public string triggerExtend = "Extend";

    [Header("Events")]
    public UnityEvent onRetracted;
    public UnityEvent onExtended;

    // ⭐ Thêm delay time
    [Header("Delay Before Action")]
    [Tooltip("Thời gian delay trước khi cầu bắt đầu rút/mở")]
    public float delayTime = 4f;

    Vector3 _startLocalPos, _endLocalPos;
    Coroutine _moveCo;
    Coroutine _enableCo;
    bool _isExtended;

    void Awake()
    {
        if (!deck) deck = transform;

        _startLocalPos = deck.localPosition;
        _endLocalPos = _startLocalPos + (Vector3)retractLocalOffset;

        _isExtended = startExtended;

        if (motionMode == MotionMode.ScriptLerp)
            deck.localPosition = _isExtended ? _startLocalPos : _endLocalPos;

        ApplyInitialColliders();
    }

    void ApplyInitialColliders()
    {
        if (alwaysDisableColliders) { SetColliders(false); return; }
        SetColliders(_isExtended);
    }

    public bool IsExtended => _isExtended;

    // === API — Toggle có delay ===
    public void Toggle()
    {
        if (_moveCo != null) return;

        if (delayTime > 0f)
        {
            StartCoroutine(DelayRoutine(!_isExtended));
            return;
        }

        if (_isExtended) Retract();
        else Extend();
    }

    IEnumerator DelayRoutine(bool extendAfterDelay)
    {
        yield return new WaitForSeconds(delayTime);
        if (extendAfterDelay) Extend();
        else Retract();
    }

    public void Retract()
    {
        if (!_isExtended || _moveCo != null) return;

        if (instantDisableOnRetract) SetColliders(false);
        if (_enableCo != null) { StopCoroutine(_enableCo); _enableCo = null; }

        if (motionMode == MotionMode.ScriptLerp)
        {
            _moveCo = StartCoroutine(Move(_startLocalPos, _endLocalPos, retractTime, finalExtended: false));
        }
        else
        {
            if (deckAnimator) deckAnimator.SetTrigger(triggerRetract);
            _isExtended = false;
        }
    }

    public void Extend()
    {
        if (_isExtended || _moveCo != null) return;

        if (motionMode == MotionMode.ScriptLerp)
        {
            _moveCo = StartCoroutine(Move(_endLocalPos, _startLocalPos, extendTime, finalExtended: true));
        }
        else
        {
            if (deckAnimator) deckAnimator.SetTrigger(triggerExtend);
            _isExtended = true;

            if (autoEnableCollidersOnExtend && !alwaysDisableColliders)
            {
                if (_enableCo != null) StopCoroutine(_enableCo);
                _enableCo = StartCoroutine(EnableCollidersAfterDelay(enableDelayOnExtend));
            }
        }
    }

    // === ScriptLerp ===
    IEnumerator Move(Vector3 from, Vector3 to, float time, bool finalExtended)
    {
        float t = 0f;
        bool collidersDisabled = instantDisableOnRetract;

        while (t < time)
        {
            t += Time.deltaTime;
            float k = ease.Evaluate(Mathf.Clamp01(t / time));
            deck.localPosition = Vector3.LerpUnclamped(from, to, k);

            if (!finalExtended && disableCollidersAtEnd && !collidersDisabled && k >= collidersDisableAt)
            {
                SetColliders(false);
                collidersDisabled = true;
            }

            yield return null;
        }

        deck.localPosition = to;

        if (finalExtended) SetColliders(true);
        else SetColliders(false);

        _moveCo = null;

        if (finalExtended) onExtended?.Invoke();
        else onRetracted?.Invoke();
    }

    IEnumerator EnableCollidersAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        SetColliders(true);
        onExtended?.Invoke();
        _enableCo = null;
    }

    void SetColliders(bool enabled)
    {
        if (alwaysDisableColliders) enabled = false;

        if (solidColliders == null) return;
        foreach (var c in solidColliders)
            if (c) c.enabled = enabled;
    }

    // Animation Events
    public void AE_RetractDisableColliders() => SetColliders(false);
    public void AE_RetractComplete() => onRetracted?.Invoke();
    public void AE_ExtendEnableColliders() => SetColliders(true);
    public void AE_ExtendComplete()
    {
        SetColliders(true);
        onExtended?.Invoke();
    }
}
