using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    // Tên scene bạn muốn chuyển đến (đặt trong Inspector)
    public string sceneToLoad = "GameScene";

    // Gọi hàm này khi bấm nút Play
    public void OnPlayButton()
    {
        SceneManager.LoadScene(sceneToLoad);
        AudioManager.Instance.PlaySFX("ButtonClick");
    }
}
