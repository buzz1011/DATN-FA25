using UnityEngine;
using UnityEngine.SceneManagement;

public class CutsceneSignalReceiver : MonoBehaviour
{
    [Header("Scene Settings")]
    public string nextSceneName;

    public void LoadNextScene()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}
