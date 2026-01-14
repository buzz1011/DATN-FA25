using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Pillar2_AutoRise : PillarBase
{
    [Header("Rise settings")]
    public Transform movingPart;   // phần thân trụ di chuyển (child)
    public Collider2D detectZone;  // trigger ở ROOT (đứng yên)
    public float startBelowDistance = 3f;

    [Tooltip("Thời gian trồi (bỏ qua nếu bật useSpeed)")]
    public float riseDuration = 1.2f;
    public AnimationCurve curve = AnimationCurve.EaseInOut(0,0,1,1);
    public string playerTag = "Player";

    [Header("Timing (optional)")]
    public float startDelay = 0.3f;     // dừng 1 nhịp trước khi trồi
    public bool useSpeed = false;       // dùng tốc độ thay vì thời gian
    public float riseSpeed = 0.8f;      // units/second (khi useSpeed = true)

    [Header("Settle at top (optional)")]
    [Tooltip("Độ nhún/đàn hồi nhỏ khi chạm đỉnh (đơn vị thế giới)")]
    public float settleOvershoot = 0.12f;
    public float settleDuration = 0.35f;

    [Header("FX (optional)")]
    public ParticleSystem dustFX;       // bụi đất khi trồi
    public bool dustWhileRising = true;
    public AudioSource sfxStart;        // âm 'rầm' lúc bắt đầu
    public AudioSource sfxStop;         // âm 'cạch' khi vào chỗ

    [Header("Extra VFX (optional)")]
    [Tooltip("Prefab effect (Particle System, VFX...) sẽ spawn khi trụ trồi xong.")]
    public GameObject vfxPrefab;
    [Tooltip("Nếu để trống thì spawn ngay vị trí movingPart (đầu trụ).")]
    public Transform vfxSpawnPoint;
    [Tooltip("Tự hủy VFX sau thời gian này (<=0 thì không destroy).")]
    public float vfxLifeTime = 1.5f;
    [Tooltip("True = VFX sẽ làm con của trụ.")]
    public bool parentVfxToPillar = true;

    Vector3 _topPos;
    bool _rising;

    void Awake()
    {
        if (!movingPart) movingPart = transform;
        if (!detectZone) detectZone = GetComponent<Collider2D>();
        detectZone.isTrigger = true;

        if (!tintTarget) tintTarget = GetComponentInChildren<SpriteRenderer>();

        _topPos = movingPart.position; // đặt sẵn vị trí đỉnh trong Editor
        movingPart.position = _topPos + Vector3.down * startBelowDistance;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (_rising || activated) return;
        if (other.CompareTag(playerTag)) StartCoroutine(CoRiseAndActivate());
    }

    IEnumerator CoRiseAndActivate()
    {
        _rising = true;

        // Delay nhẹ để "lấy đà"
        if (startDelay > 0f) yield return new WaitForSeconds(startDelay);

        if (sfxStart) sfxStart.Play();
        if (dustWhileRising && dustFX) dustFX.Play();

        Vector3 start = movingPart.position, end = _topPos;

        float dur = riseDuration;
        if (useSpeed) dur = Vector3.Distance(start, end) / Mathf.Max(0.01f, riseSpeed);

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.01f, dur);
            movingPart.position = Vector3.LerpUnclamped(start, end, curve.Evaluate(t));
            yield return null;
        }
        movingPart.position = end;

        // Nhún nhẹ (overshoot) rồi về chỗ
        if (settleOvershoot > 0f && settleDuration > 0f)
        {
            float half = Mathf.Max(0.01f, settleDuration) * 0.5f;
            Vector3 over = end + Vector3.up * settleOvershoot;

            // lên nhẹ
            float k = 0f;
            while (k < 1f)
            {
                k += Time.deltaTime / half;
                movingPart.position = Vector3.LerpUnclamped(end, over, Mathf.SmoothStep(0f, 1f, k));
                yield return null;
            }
            // hạ về đỉnh
            k = 0f;
            while (k < 1f)
            {
                k += Time.deltaTime / half;
                movingPart.position = Vector3.LerpUnclamped(over, end, Mathf.SmoothStep(0f, 1f, k));
                yield return null;
            }
            movingPart.position = end;
        }

        if (dustFX) dustFX.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        if (sfxStop) sfxStop.Play();

        // ➜ THÊM: spawn VFX khi trụ đã trồi xong
        PlayVfx();

        ActivateOnce(); // tự kích hoạt (đổi bulb xanh, gửi sự kiện cho cửa hầm)
    }

    void PlayVfx()
    {
        AudioManager.Instance.PlaySFX("Success");

        if (!vfxPrefab) return;

        Vector3 pos;

        if (vfxSpawnPoint)
        {
            pos = vfxSpawnPoint.position;
        }
        else if (movingPart)
        {
            pos = movingPart.position;
        }
        else
        {
            pos = transform.position;
        }

        var fx = Instantiate(vfxPrefab, pos, Quaternion.identity);

        if (parentVfxToPillar && fx != null)
        {
            // parent theo movingPart nếu có, còn không thì theo root
            fx.transform.SetParent(movingPart ? movingPart : transform);
        }

        if (vfxLifeTime > 0f)
        {
            Destroy(fx, vfxLifeTime);
        }
    }

    void OnDrawGizmosSelected()
    {
        var top = (movingPart ? movingPart.position : transform.position);
        var bottom = top + Vector3.down * startBelowDistance;
        Gizmos.color = Color.green; Gizmos.DrawWireSphere(top, 0.12f);
        Gizmos.color = Color.red;   Gizmos.DrawWireSphere(bottom, 0.12f);
        Gizmos.DrawLine(top, bottom);
    }
}
