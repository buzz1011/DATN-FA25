using UnityEngine;
using System.Collections;
using FirstGearGames.SmoothCameraShaker;

public class LavaRiseController : MonoBehaviour
{
    [Header("Lava Rising Settings")]
    public Transform targetPoint;      // điểm lava sẽ dâng tới
    public float riseSpeed = 2f;       // tốc độ dâng
    private bool isRising = false;

    [Header("Camera Shake (Smooth Camera Shaker)")]
    public CameraShaker shaker;        // kéo object có CameraShaker (thường MainCamera) vào đây
    public ShakeData risingShakeData;  // kéo ShakeData “LavaRumble” vào đây
    [Min(0.02f)] public float shakeInterval = 0.25f;

    private Coroutine shakeRoutine;

    public void StartRising()
    {
        if (targetPoint == null)
        {
            Debug.LogError("❌ targetPoint chưa được gán trong Inspector!");
            return;
        }

        Debug.Log("🔥 Lava bắt đầu dâng lên!");
        isRising = true;

        // bắt đầu rung
        if (shakeRoutine == null && shaker != null && risingShakeData != null)
            shakeRoutine = StartCoroutine(RumbleWhileRising());
    }

    void Update()
    {
        if (!isRising) return;

        // 🔒 GIỮ Z = 120
        Vector3 targetPos = new Vector3(
            targetPoint.position.x,
            targetPoint.position.y,
            120f      // khóa trục Z
        );

        // Di chuyển lava lên targetPoint nhưng Z luôn bị khóa
        Vector3 newPos = Vector3.MoveTowards(
            transform.position,
            targetPos,
            riseSpeed * Time.deltaTime
        );

        // Gán lại position đã bị khóa Z
        transform.position = new Vector3(newPos.x, newPos.y, 120f);

        // Khi chạm tới chiều cao targetPoint → dừng
        if (Mathf.Abs(transform.position.y - targetPoint.position.y) < 0.05f)
        {
            isRising = false;
            Debug.Log("🔥 Lava đã dâng tới targetPoint!");

            // dừng rung
            if (shakeRoutine != null)
            {
                StopCoroutine(shakeRoutine);
                shakeRoutine = null;
            }
        }
    }

    IEnumerator RumbleWhileRising()
    {
        while (isRising)
        {
            shaker.Shake(risingShakeData);
            yield return new WaitForSeconds(shakeInterval);
        }

        shakeRoutine = null;
    }
}
