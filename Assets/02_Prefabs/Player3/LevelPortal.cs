using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelPortal : MonoBehaviour
{
    [Header("Tên màn chơi tiếp theo")]
    public string nextSceneName = "Level_2"; 

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Kiểm tra nếu người chạm vào là Player
        if (other.CompareTag("Player"))
        {
            Debug.Log("Đang lưu game để chuyển màn...");

            // 1. GỌI LỆNH LƯU TRỮ CỦA GLOBAL MANAGER
            if (GlobalGameManager.Instance != null)
            {
                GlobalGameManager.Instance.SaveGame();
            }

            // 2. SAU ĐÓ MỚI CHUYỂN SCENE
            SceneManager.LoadScene(nextSceneName);
        }
    }
}