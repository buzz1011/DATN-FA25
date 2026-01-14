using UnityEngine;
// Cinemachine 3 (Unity 6):
using Unity.Cinemachine;
// Nếu bạn dùng Cinemachine 2 thì dùng: using Cinemachine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider2D))]
public class ShakeZoneTrigger : MonoBehaviour
{
    [Header("Nguồn rung (trên con rắn)")]
    public CinemachineImpulseSource impulseSource;

    [Header("Tham chiếu")]
    [Tooltip("Player để check khoảng cách & trigger zone")]
    public Transform player;

    [Tooltip("Con rắn khổng lồ (để tính khoảng cách rung). Có thể để trống nếu không cần.")]
    public Transform worm;

    [Header("Cài đặt rung")]
    [Tooltip("Khoảng thời gian giữa 2 lần rung (giây)")]
    public float shakeInterval = 0.4f;

    [Tooltip("Khoảng cách tối đa còn cảm nhận rung (tính từ player tới worm)")]
    public float maxShakeDistance = 15f;

    [Range(0f, 1f)]
    public float minShakeStrength = 0.2f;

    [Range(0f, 2f)]
    public float maxShakeStrength = 1.0f;

    private bool playerInside = false;
    private float timer;

    void Reset()
    {
        // Đảm bảo collider là trigger
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    void Start()
    {
        timer = shakeInterval;
    }

    void Update()
    {
        if (!playerInside) return;
        if (impulseSource == null) return;

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        timer = shakeInterval;

        // Tính độ mạnh rung
        float amplitude = maxShakeStrength;

        if (player && worm)
        {
            float dist = Vector2.Distance(player.position, worm.position);
            float t = 1f - Mathf.Clamp01(dist / maxShakeDistance);  // 0..1
            amplitude = Mathf.Lerp(minShakeStrength, maxShakeStrength, t);
        }

        impulseSource.GenerateImpulse(amplitude);
        Debug.Log($"[WormShakeZone] Shake! amp = {amplitude}");
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
            Debug.Log("Player ENTER worm shake zone");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
            Debug.Log("Player EXIT worm shake zone");
        }
    }
}
