using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;


public class LoadScene : MonoBehaviour
{
    [Header("Scene to load (must be in Build Settings)")]
    public string targetSceneName;

    [Header("Optional")]
    public ScreenFader screenFader;   // có thể để trống
    public float delayBeforeLoad = 0f;

    private bool isLoading = false;

    private void Awake()
    {
        if (screenFader == null)
            screenFader = FindFirstObjectByType<ScreenFader>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isLoading) return;
        if (!other.CompareTag("Player")) return;

        StartCoroutine(LoadSceneRoutine());
    }

    private IEnumerator LoadSceneRoutine()
    {
        isLoading = true;

        if (screenFader != null)
            yield return screenFader.FadeOut();

        if (delayBeforeLoad > 0f)
            yield return new WaitForSeconds(delayBeforeLoad);

        SceneManager.LoadScene(targetSceneName);
    }
}
