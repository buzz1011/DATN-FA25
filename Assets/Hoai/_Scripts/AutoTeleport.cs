using System.Collections;
using UnityEngine;

public class AutoTeleport : MonoBehaviour
{
    [Header("--- CÀI ĐẶT DỊCH CHUYỂN ---")]
    public Transform destinationPoint; // Điểm đến
    public float fadeDuration = 0.5f;  // Thời gian tối/sáng
    public float blackScreenHoldTime = 0.5f; // Thời gian giữ đen

    [Header("--- UI FADE ---")]
    public CanvasGroup fadeCanvasGroup; // Kéo Panel đen vào đây

    private bool isTeleporting = false;

    // Dùng Trigger để tự động bắt sự kiện khi chạm vào
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Nếu vật chạm vào là Player và chưa đang dịch chuyển
        if (other.CompareTag("Player") && !isTeleporting)
        {
            StartCoroutine(TeleportSequence(other.transform));
        }
    }

    IEnumerator TeleportSequence(Transform playerTransform)
    {
        isTeleporting = true;

        // 1. Làm tối màn hình (Fade In)
        // Trong lúc này người chơi vẫn đi lại được bình thường
        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            fadeCanvasGroup.alpha = Mathf.Lerp(0f, 1f, timer / fadeDuration);
            yield return null;
        }
        fadeCanvasGroup.alpha = 1f;

        // 2. Dịch chuyển vị trí
        if (destinationPoint != null)
        {
            playerTransform.position = destinationPoint.position;
        }

        // 3. Chờ (Load map giả)
        yield return new WaitForSeconds(blackScreenHoldTime);

        // 4. Làm sáng màn hình (Fade Out)
        timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            fadeCanvasGroup.alpha = Mathf.Lerp(1f, 0f, timer / fadeDuration);
            yield return null;
        }
        fadeCanvasGroup.alpha = 0f;

        // Nghỉ một chút để tránh bị kích hoạt lại ngay lập tức nếu đứng quá sát mép
        yield return new WaitForSeconds(0.2f); 
        isTeleporting = false;
    }
}