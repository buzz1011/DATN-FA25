using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenePortal : MonoBehaviour
{
    [Header("Tên scene sẽ chuyển tới")]
    public string sceneToLoad;

    [Header("Auto detect entry side")]
    public string leftValue = "Left";
    public string rightValue = "Right";

    private bool isLoading = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isLoading) return;
        if (!collision.CompareTag("Player")) return;

        isLoading = true;

        // Tự xác định hướng player chạm portal
        string entrySide = (collision.transform.position.x < transform.position.x) ? leftValue : rightValue;
        PlayerPrefs.SetString("EntrySide", entrySide);

        SceneManager.LoadScene(sceneToLoad);
    }
}
