using UnityEngine;
// Nếu dùng Cinemachine 3 (Unity 6 mới): giữ dòng dưới
using Unity.Cinemachine;
// Nếu dùng Cinemachine 2 (cũ): comment dòng trên, dùng dòng dưới
// using Cinemachine;

using System.Collections;

[DisallowMultipleComponent]
public class LaserTarget : MonoBehaviour
{
    [Header("1. Cài đặt Cổng")]
    public Animator gateAnimator;
    public string openTrigger = "Open";
    public float chargeTime = 1.0f;

    [Header("2. Hiệu ứng Visual (chỉ áp dụng lên coreRenderer)")]
    public SpriteRenderer coreRenderer;
    public Color inactiveColor = Color.white;
    public Color chargingColor = Color.red;
    public Color openColor = Color.green;

    [Tooltip("Bật = cho phép đổi màu khi đang charge (inactive -> charging)")]
    public bool useChargeColor = true;

    [Tooltip("Bật = khi kích hoạt xong sẽ đổi sang openColor trước khi fade")]
    public bool useOpenColor = true;

    [Header("3. Rung Camera (Cinemachine Impulse)")]
    public CinemachineImpulseSource impulseSource;
    public float shakeForce = 1.5f;

    [Header("4. Fade sau khi kích hoạt (chỉ coreRenderer)")]
    [Tooltip("Bật = sau khi mở cổng xong, coreRenderer sẽ từ từ mờ rồi xóa. Tắt = xóa ngay lập tức.")]
    public bool fadeOnOpen = true;

    [Tooltip("Thời gian fade mờ (giây)")]
    public float fadeDuration = 0.6f;

    // ==============================
    // BIẾN NỘI BỘ
    // ==============================

    private float currentCharge = 0f;
    private bool isHitThisFrame = false;
    private bool isOpened = false;

    void Start()
    {
        if (coreRenderer)
            coreRenderer.color = inactiveColor;
        else
            Debug.LogWarning("[LaserTarget] coreRenderer chưa gán trên " + name);
    }

    void Update()
    {
        if (isOpened) return;

        if (isHitThisFrame)
        {
            currentCharge += Time.deltaTime;
            float progress = Mathf.Clamp01(currentCharge / chargeTime);

            // Đổi màu khi đang charge nếu được phép
            if (coreRenderer && useChargeColor)
                coreRenderer.color = Color.Lerp(inactiveColor, chargingColor, progress);

            if (currentCharge >= chargeTime)
            {
                ActivateGate();
            }
        }
        else
        {
            if (currentCharge > 0f)
            {
                currentCharge -= Time.deltaTime * 2f;
                if (currentCharge < 0f) currentCharge = 0f;

                float progress = Mathf.Clamp01(currentCharge / chargeTime);
                if (coreRenderer && useChargeColor)
                    coreRenderer.color = Color.Lerp(inactiveColor, chargingColor, progress);
            }
        }

        // Reset mỗi frame – bắt buộc phải có tia chạm lại frame sau
        isHitThisFrame = false;
    }

    /// <summary>Được gọi bởi LaserSource khi raycast trúng collider LaserTarget.</summary>
    public void OnLaserHit()
    {
        if (isOpened) return;

        isHitThisFrame = true;
        // Debug.Log($"[LaserTarget] OnLaserHit... Charge: {currentCharge}");
    }

    private void ActivateGate()
    {
        // Kiểm tra lại lần nữa để tránh gọi 2 lần
        if (isOpened) return;
        isOpened = true;
        currentCharge = chargeTime;

        // 1. Mở cổng
        if (gateAnimator)
        {
            gateAnimator.SetTrigger(openTrigger);
            if (AudioManager.Instance) AudioManager.Instance.PlaySFX("GateOpen");
        }

        // 2. Rung camera
        if (impulseSource)
            impulseSource.GenerateImpulseWithForce(shakeForce);

        // 3. Xử lý Visual Core (Quan trọng: Đổi màu -> Fade/Xóa)
        if (coreRenderer)
        {
            // Đổi sang màu mở (xanh) trước
            if (useOpenColor)
                coreRenderer.color = openColor;

            // Kiểm tra: Fade hay xóa luôn?
            if (fadeOnOpen)
            {
                StartCoroutine(FadeAndDestroyRoutine());
            }
            else
            {
                // Nếu không fade thì xóa ngay lập tức
                DestroyCoreImmediate();
            }
        }
    }

    private void DestroyCoreImmediate()
    {
        if (!coreRenderer) return;
        
        Debug.Log("[LaserTarget] Xóa coreRenderer ngay lập tức (không fade).");
        // Tắt renderer trước cho biến mất ngay tức thì
        coreRenderer.enabled = false;
        Destroy(coreRenderer.gameObject);
    }

    private IEnumerator FadeAndDestroyRoutine()
    {
        if (!coreRenderer) yield break;

        Debug.Log("[LaserTarget] Bắt đầu fade coreRenderer...");

        Color baseColor = coreRenderer.color;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            // Kiểm tra null trong vòng lặp phòng trường hợp object bị xóa bên ngoài
            if (!coreRenderer) yield break;

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);
            // Lerp Alpha từ 1 về 0
            float alpha = Mathf.Lerp(1f, 0f, t);

            Color c = baseColor;
            c.a = alpha;
            coreRenderer.color = c;

            yield return null;
        }

        // Đảm bảo visual biến mất hoàn toàn trước khi Destroy
        if (coreRenderer)
        {
            coreRenderer.enabled = false;
            Destroy(coreRenderer.gameObject);
            Debug.Log("[LaserTarget] Đã fade xong và xóa object.");
        }
    }

    private void OnValidate()
    {
        if (chargeTime < 0.1f) chargeTime = 0.1f;
        if (fadeDuration < 0.05f) fadeDuration = 0.05f;
    }
}