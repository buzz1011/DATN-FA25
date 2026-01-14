using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement; // Bắt buộc phải có để chuyển scene

public class Scene1Loader : MonoBehaviour
{
    [Header("Đối tượng chuyển cảnh")]
    [Tooltip("Kéo GameObject chứa video/animation chuyển cảnh vào đây")]
    public GameObject loadingVideoObject;

    [Header("Scene để tải")]
    [Tooltip("Gõ chính xác tên của Scene bạn muốn chuyển đến")]
    public string sceneToLoad;

    // Đây là hàm bạn gọi từ một Button hoặc script khác
    public void Loading1()
    {
        // Bắt đầu Coroutine để chạy tiến trình
        StartCoroutine(LoadSceneAfterDelay());
    }

    private IEnumerator LoadSceneAfterDelay()
    {
        // --- Bước 1: Bật GameObject (nếu có) ---
        if (loadingVideoObject != null)
        {
            loadingVideoObject.SetActive(true);
        }
        else
        {
            Debug.LogWarning("Chưa gán loadingVideoObject!");
        }

        // --- Bước 2: Chờ 10 giây ---
        // (Thời gian này là thời gian thực, không bị ảnh hưởng bởi Time.timeScale)
        yield return new WaitForSecondsRealtime(13f); 

        // --- Bước 3: Chuyển Scene ---
        if (!string.IsNullOrEmpty(sceneToLoad))
        {
            SceneManager.LoadScene(sceneToLoad);
        }
        else
        {
            Debug.LogError("Chưa gán 'Scene To Load'!");
        }
    }
}