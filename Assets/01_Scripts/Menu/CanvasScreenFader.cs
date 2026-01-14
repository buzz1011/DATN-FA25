using UnityEngine;
using UnityEngine.UI;
using System.Collections;

[DisallowMultipleComponent]
public class CanvasScreenFader : MonoBehaviour
{
    [SerializeField] private Image fadeImage;         // 1 Image full-screen, màu đen (#000)
    [SerializeField] private float defaultTime = 0.25f;

    void Reset()
    {
        fadeImage = GetComponentInChildren<Image>(true);
    }

    public Coroutine FadeTo(MonoBehaviour host, float targetAlpha, float time = -1f, bool blockRaycast = true)
    {
        if (time < 0f) time = defaultTime;
        return host.StartCoroutine(FadeToRoutine(targetAlpha, time, blockRaycast));
    }

    private IEnumerator FadeToRoutine(float targetAlpha, float time, bool blockRaycast)
    {
        if (!fadeImage) yield break;

        // đảm bảo image full-screen luôn ở trên cùng
        fadeImage.raycastTarget = blockRaycast;
        Color c = fadeImage.color;
        float startA = c.a;
        float t = 0f;

        while (t < time)
        {
            t += Time.deltaTime;
            float a = Mathf.SmoothStep(startA, targetAlpha, t / time);
            fadeImage.color = new Color(c.r, c.g, c.b, a);
            yield return null;
        }

        fadeImage.color = new Color(c.r, c.g, c.b, targetAlpha);
        fadeImage.raycastTarget = blockRaycast && targetAlpha > 0.001f;
    }
}
