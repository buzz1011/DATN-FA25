using UnityEngine;
using UnityEngine.SceneManagement;

public class CutsceneTransition : MonoBehaviour
{
    [Header("Tên scene kế tiếp")]
    public string nextSceneName = "Scene1";

    [Header("Thời gian chờ trước khi chuyển (giây)")]
    public float delayBeforeLoad = 3f;

    void Start()
    {
        // Gọi hàm chuyển scene sau 3 giây
        Invoke(nameof(LoadNextScene), delayBeforeLoad);
    }

    void LoadNextScene()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}
