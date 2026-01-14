using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SceneTransitionManager : MonoBehaviour
{
    [Header("UI Overlay")]
    public CanvasGroup transitionOverlay;
    [Tooltip("Tốc độ mở màn hình (fade sáng)")]
    public float fadeSpeed = 1.5f;
    [Tooltip("Thời gian chờ trước khi bắt đầu mở")]
    public float delayBeforeFade = 0.2f;

    void Awake()
    {
        // Đảm bảo object không bị xóa khi chuyển scene
        if (transitionOverlay != null)
        {
            transitionOverlay.alpha = 1f; // Bắt đầu đen
            transitionOverlay.blocksRaycasts = true;
        }
    }

    void Start()
    {
        if (transitionOverlay != null)
            StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        yield return new WaitForSeconds(delayBeforeFade);

        float t = 0f;
        float startAlpha = 1f;
        float endAlpha = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * fadeSpeed;
            transitionOverlay.alpha = Mathf.Lerp(startAlpha, endAlpha, t);
            yield return null;
        }

        transitionOverlay.alpha = 0f;
        transitionOverlay.blocksRaycasts = false;
    }

    // Cho phép gọi fade out từ nơi khác nếu cần
    public IEnumerator FadeOut(float targetAlpha = 1f)
    {
        float start = transitionOverlay.alpha;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * fadeSpeed;
            transitionOverlay.alpha = Mathf.Lerp(start, targetAlpha, t);
            yield return null;
        }
        transitionOverlay.alpha = targetAlpha;
    }
}
