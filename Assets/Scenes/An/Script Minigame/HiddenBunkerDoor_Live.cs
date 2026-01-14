using System.Collections;
using UnityEngine;

public class HiddenBunkerDoor_Live_MultiFX : MonoBehaviour
{
    [Header("Listen to these pillars (need all active to open)")]
    public PillarBase pillar1;
    public PillarBase pillar2;
    public PillarBase pillar3;
    [Range(1,3)] public int requiredCount = 3;

    [Header("Movement")]
    public float startBelowDistance = 3f;
    public float openDuration = 1.25f;
    public float closeDuration = 0.9f;
    public AnimationCurve openCurve = AnimationCurve.EaseInOut(0,0,1,1);
    public AnimationCurve closeCurve = AnimationCurve.EaseInOut(0,0,1,1);

    [Header("FX: Particle (arrays)")]
    [Tooltip("Các particle nổ 1 lần khi BẮT ĐẦU mở")]
    public ParticleSystem[] burstsOnOpen;
    [Tooltip("Các particle nổ 1 lần khi BẮT ĐẦU đóng")]
    public ParticleSystem[] burstsOnClose;
    [Tooltip("Các particle loop trong suốt QUÁ TRÌNH mở")]
    public ParticleSystem[] loopsWhileOpening;
    [Tooltip("Các particle loop trong suốt QUÁ TRÌNH đóng (tuỳ chọn)")]
    public ParticleSystem[] loopsWhileClosing;

    [Header("FX: Audio (arrays)")]
    public AudioSource[] sfxOnOpen;
    public AudioSource[] sfxOnClose;

    [Header("FX Timing (optional)")]
    [Tooltip("Trễ thời gian phát FX khi BẮT ĐẦU mở (giây). 0 = phát ngay.")]
    public float openFxDelay = 0f;
    [Tooltip("Trễ thời gian phát FX khi BẮT ĐẦU đóng (giây). 0 = phát ngay.")]
    public float closeFxDelay = 0f;

    [Header("Enable on Open (optional)")]
    public GameObject[] enableOnOpen;

    Vector3 _openPos, _closedPos;
    bool _isOpen = false;
    bool _animating = false;

    void Awake()
    {
        _openPos   = transform.position;
        _closedPos = _openPos + Vector3.down * startBelowDistance;

        // Start đóng (giấu xuống)
        transform.position = _closedPos;
        SetEnableOnOpen(false);

        // Tắt hết particle auto-play
        StopParticles(burstsOnOpen,  true);
        StopParticles(burstsOnClose, true);
        StopParticles(loopsWhileOpening, true);
        StopParticles(loopsWhileClosing, true);
    }

    void Update()
    {
        int active = 0;
        if (pillar1 && pillar1.activated) active++;
        if (pillar2 && pillar2.activated) active++;
        if (pillar3 && pillar3.activated) active++;

        bool wantOpen = active >= requiredCount;

        if (!_animating && wantOpen != _isOpen)
        {
            StopAllCoroutines();
            StartCoroutine(CoMove(wantOpen));
        }
    }

    IEnumerator CoMove(bool opening)
    {
        _animating = true;

        Vector3 from = transform.position;
        Vector3 to   = opening ? _openPos : _closedPos;
        float   dur  = Mathf.Max(0.01f, opening ? openDuration : closeDuration);
        var     cv   = opening ? openCurve : closeCurve;

        // FX lúc BẮT ĐẦU (chỉ setup / start coroutine, không delay movement)
        if (opening)
        {
            // Nếu đang có loop của đóng thì tắt
            StopParticles(loopsWhileClosing, false);

            if (openFxDelay > 0f)
            {
                // FX mở sẽ được phát trễ theo openFxDelay
                StartCoroutine(CoPlayOpenFXDelayed());
            }
            else
            {
                PlayOpenFXNow();
            }
        }
        else
        {
            StopParticles(loopsWhileOpening, false);

            if (closeFxDelay > 0f)
            {
                StartCoroutine(CoPlayCloseFXDelayed());
            }
            else
            {
                PlayCloseFXNow();
            }
        }

        // Move
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / dur;
            transform.position = Vector3.LerpUnclamped(from, to, cv.Evaluate(t));
            yield return null;
        }
        transform.position = to;

        // Kết thúc pha
        _isOpen = opening;
        SetEnableOnOpen(_isOpen);

        // Khi mở xong, dừng loop mở; khi đóng xong, dừng loop đóng (cho hạt tàn dần)
        if (opening) StopParticles(loopsWhileOpening, false);
        else         StopParticles(loopsWhileClosing, false);

        if (opening)
        {
            if (QuestManager.Instance != null)
                QuestManager.Instance.SetQuest("New Quest", "Tìm đường đến cổng và tiêu diệt quái vật Vharos.");
        }

        _animating = false;
    }

    // ========= FX helpers & delay =========

    IEnumerator CoPlayOpenFXDelayed()
    {
        if (openFxDelay > 0f)
            yield return new WaitForSeconds(openFxDelay);

        PlayOpenFXNow();
    }

    void PlayOpenFXNow()
    {
        PlayAudios(sfxOnOpen);
        PlayParticles(burstsOnOpen);
        PlayParticles(loopsWhileOpening);
    }

    IEnumerator CoPlayCloseFXDelayed()
    {
        if (closeFxDelay > 0f)
            yield return new WaitForSeconds(closeFxDelay);

        PlayCloseFXNow();
    }

    void PlayCloseFXNow()
    {
        PlayAudios(sfxOnClose);
        PlayParticles(burstsOnClose);
        PlayParticles(loopsWhileClosing);
    }

    void SetEnableOnOpen(bool on)
    {
        if (enableOnOpen == null) return;
        foreach (var go in enableOnOpen) if (go) go.SetActive(on);
    }

    // === Helpers ===
    void PlayParticles(ParticleSystem[] list)
    {
        if (list == null) return;
        foreach (var ps in list)
        {
            if (!ps) continue;
            var main = ps.main; main.playOnAwake = false;
            ps.Play();
        }
    }

    void StopParticles(ParticleSystem[] list, bool clear)
    {
        if (list == null) return;
        foreach (var ps in list)
        {
            if (!ps) continue;
            var main = ps.main; main.playOnAwake = false;
            ps.Stop(true, clear ? ParticleSystemStopBehavior.StopEmittingAndClear
                                : ParticleSystemStopBehavior.StopEmitting);
        }
    }

    void PlayAudios(AudioSource[] list)
    {
        if (list == null) return;
        foreach (var a in list) { if (a) a.Play(); }
    }

    void OnDrawGizmosSelected()
    {
        Vector3 openPos = Application.isPlaying ? _openPos : transform.position;
        Vector3 closedPos = openPos + Vector3.down * startBelowDistance;
        Gizmos.color = Color.green; Gizmos.DrawWireSphere(openPos, 0.12f);
        Gizmos.color = Color.red;   Gizmos.DrawWireSphere(closedPos, 0.12f);
        Gizmos.DrawLine(openPos, closedPos);
    }
}
