using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider2D))]
public class FireDamageZone : MonoBehaviour
{
    [Header("Player Detect")]
    [Tooltip("Tag của Player (mặc định là 'Player')")]
    public string playerTag = "Player";

    [Header("Sát thương ngay lập tức khi chạm lửa")]
    [Tooltip("Sát thương trừ ngay khi Player chạm vào lửa.")]
    public int hitDamage = 10;

    [Tooltip("Chỉ trừ hitDamage 1 lần khi mới bước vào, không trừ liên tục trong vùng.")]
    public bool damageOnceOnEnter = true;

    [Header("Hiệu ứng cháy theo thời gian (dùng PlayerPoisonEffect)")]
    [Tooltip("Có áp dụng hiệu ứng cháy (DoT) hay không.")]
    public bool applyBurn = true;

    [Tooltip("Thời gian cháy (giây).")]
    public float burnDuration = 3f;

    [Tooltip("Mỗi nhịp cháy trừ bao nhiêu máu.")]
    public int burnDamagePerTick = 3;

    [Tooltip("Khoảng thời gian giữa 2 lần trừ máu (giây).")]
    public float burnTickInterval = 0.5f;

    [Header("Thời gian tồn tại của vùng lửa")]
    [Tooltip("Bật = mỗi lần vùng lửa được bật (SetActive(true)) sẽ tự tắt sau lifeTime giây.")]
    public bool useLifeTime = false;

    [Tooltip("Sau bao nhiêu giây thì tự tắt vùng lửa.")]
    public float lifeTime = 1.0f;

    Collider2D _col;
    Coroutine _lifeRoutine;

    void Awake()
    {
        _col = GetComponent<Collider2D>();
        _col.isTrigger = true; // nhớ để Trigger
    }

    void OnEnable()
    {
        // Mỗi lần lửa được bật lên sẽ đếm ngược lại từ đầu
        if (useLifeTime)
        {
            if (_lifeRoutine != null)
                StopCoroutine(_lifeRoutine);

            _lifeRoutine = StartCoroutine(Co_LifeTime());
        }
    }

    void OnDisable()
    {
        if (_lifeRoutine != null)
        {
            StopCoroutine(_lifeRoutine);
            _lifeRoutine = null;
        }
    }

    IEnumerator Co_LifeTime()
    {
        yield return new WaitForSeconds(lifeTime);

        // Hết thời gian tồn tại -> tự tắt vùng lửa
        gameObject.SetActive(false);
        _lifeRoutine = null;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Chỉ xử lý nếu là Player
        if (!other.CompareTag(playerTag))
            return;

        // 1) Trừ máu ngay khi chạm lửa
        var health = other.GetComponent<PlayerHealth>();
        if (health == null)
            health = other.GetComponentInParent<PlayerHealth>();

        if (health != null && hitDamage > 0)
        {
            health.TakeDamage(hitDamage);
        }

        // 2) Gọi hiệu ứng cháy (DoT) dùng PlayerPoisonEffect
        if (applyBurn)
        {
            var burn = other.GetComponent<PlayerPoisonEffect>();
            if (burn == null)
                burn = other.GetComponentInParent<PlayerPoisonEffect>();

            if (burn != null)
            {
                burn.ApplyPoison(burnDuration, burnDamagePerTick, burnTickInterval);
            }
        }
    }
}
