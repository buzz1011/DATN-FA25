using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class QuickSceneLoader : MonoBehaviour
{
    [Header("Optional Fade (bỏ trống cũng chạy)")]
    public CanvasGroup fadeGroup;          // CanvasGroup của màn đen
    public float fadeTime = 0.15f;

    [Header("Loading")]
    public float minLoadScreenTime = 0.05f; // giữ tối thiểu rất ngắn để tránh giật

    bool isLoading;

    void Awake()
    {
        // Tối giản: đảm bảo timescale về 1 khi chuyển scene (tránh bị pause kẹt)
        Time.timeScale = 1f;

        if (fadeGroup != null)
        {
            fadeGroup.alpha = 0f;
            fadeGroup.blocksRaycasts = false;
            fadeGroup.interactable = false;
        }
    }

    public void LoadSceneByName(string sceneName)
    {
        if (isLoading || string.IsNullOrWhiteSpace(sceneName)) return;
        StartCoroutine(LoadRoutine(() => SceneManager.LoadSceneAsync(sceneName)));
    }

    public void LoadSceneByBuildIndex(int buildIndex)
    {
        if (isLoading || buildIndex < 0) return;
        StartCoroutine(LoadRoutine(() => SceneManager.LoadSceneAsync(buildIndex)));
    }

    IEnumerator LoadRoutine(System.Func<AsyncOperation> startAsync)
    {
        isLoading = true;

        // Fade to black (nếu có)
        if (fadeGroup != null && fadeTime > 0f)
            yield return Fade(0f, 1f, fadeTime);

        yield return new WaitForSecondsRealtime(minLoadScreenTime);

        // Load Async
        AsyncOperation op = startAsync.Invoke();
        op.allowSceneActivation = true;

        while (!op.isDone)
            yield return null;

        // Scene mới mở ra -> script này có thể bị destroy (nếu không DontDestroyOnLoad)
        isLoading = false;
    }

    IEnumerator Fade(float from, float to, float time)
    {
        fadeGroup.blocksRaycasts = true;
        float t = 0f;

        while (t < time)
        {
            t += Time.unscaledDeltaTime;
            fadeGroup.alpha = Mathf.Lerp(from, to, t / time);
            yield return null;
        }

        fadeGroup.alpha = to;
        fadeGroup.blocksRaycasts = (to > 0.99f);
    }
}
