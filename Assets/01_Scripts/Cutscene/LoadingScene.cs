using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class Gate : MonoBehaviour
{
    [SerializeField] private string loadingSceneName = "LoadingScene"; // tên scene loading
    [SerializeField] private string gameSceneName = "GameScene";       // tên scene game

    // Hàm gọi khi nhấn nút Play
    public void OnPlayButtonClicked()
    {
        // Chuyển sang scene loading
        SceneManager.LoadScene(loadingSceneName);
    }
}
