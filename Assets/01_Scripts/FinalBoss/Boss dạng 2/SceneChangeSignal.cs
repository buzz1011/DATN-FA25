using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChangeSignal : MonoBehaviour
{
    [Header("Scene Settings")]
    public string sceneToLoad; // Scene muốn load

    // Hàm này sẽ được gọi từ Signal Receiver
    public void ChangeScene()
    {
        if (!string.IsNullOrEmpty(sceneToLoad))
        {
            SceneManager.LoadScene(sceneToLoad);
            Debug.Log("Timeline Signal: chuyển scene sang " + sceneToLoad);
        }
        else
        {
            Debug.LogWarning("Scene chưa được gán trong SceneChangeSignal!");
        }
    }
}
