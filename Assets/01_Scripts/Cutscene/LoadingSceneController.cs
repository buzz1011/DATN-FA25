using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class LoadingSceneController : MonoBehaviour
{
    [SerializeField] private Slider _loadSlider;
    [SerializeField] private TextMeshProUGUI _loadingText;
    [SerializeField] private string nextSceneName = "GameScene";

    private void Start()
    {
        StartCoroutine(LoadAsyncScene());
    }

    IEnumerator LoadAsyncScene()
    {
        // Giả lập hiệu ứng thanh loading (0 -> 90%)
        float fakeProgress = 0f;
        while (fakeProgress < 0.9f)
        {
            fakeProgress += Time.deltaTime * 0.7f; // tốc độ tăng thanh (có thể chỉnh)
            _loadSlider.value = fakeProgress;
            _loadingText.text = Mathf.RoundToInt(fakeProgress * 100f) + "%";
            yield return null;
        }

        // Khi gần xong thì load scene thật
        AsyncOperation operation = SceneManager.LoadSceneAsync(nextSceneName);
        operation.allowSceneActivation = false;

        // Chờ load thật (90% -> 100%)
        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);
            _loadSlider.value = progress;
            _loadingText.text = Mathf.RoundToInt(progress * 100f) + "%";

            if (progress >= 1f)
            {
                yield return new WaitForSeconds(0.01f); // cho người chơi thấy 100% tí
                operation.allowSceneActivation = true; // sang map game
            }

            yield return null;
        }
    }
}
