using UnityEngine;
using System.Collections;

[DisallowMultipleComponent]
public class FadeController : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public float fadeDuration = 0.6f;

    private void Awake()
    {
        if (!canvasGroup) canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0f; // start invisible
    }

    public void FadeIn(System.Action onComplete = null)
    {
        StopAllCoroutines();
        StartCoroutine(FadeRoutine(1f, onComplete)); // black screen
    }

    public void FadeOut(System.Action onComplete = null)
    {
        StopAllCoroutines();
        StartCoroutine(FadeRoutine(0f, onComplete)); // transparent
    }

    IEnumerator FadeRoutine(float target, System.Action onComplete)
    {
        float start = canvasGroup.alpha;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / fadeDuration;
            canvasGroup.alpha = Mathf.Lerp(start, target, t);

            yield return null;
        }

        canvasGroup.alpha = target;
        onComplete?.Invoke();
    }
}
