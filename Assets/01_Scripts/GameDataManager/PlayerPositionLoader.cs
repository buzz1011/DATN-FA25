using UnityEngine;

public class PlayerPositionLoader : MonoBehaviour
{
    void Start()
    {
        // 1. Tìm GameManager
        if (GlobalGameManager.Instance != null)
        {
            GameData data = GlobalGameManager.Instance.dataToSave;

            // 2. Kiểm tra xem đã có Checkpoint chưa
            if (data.hasCheckpoint)
            {
                // (Tuỳ chọn) Kiểm tra xem có đúng Scene không, nếu game nhiều màn chơi
                // if (data.sceneName != UnityEngine.SceneManagement.SceneManager.GetActiveScene().name) return;

                Debug.Log("Đang load vị trí nhân vật tại: " + data.pX + ", " + data.pY);
                
                // 3. Dịch chuyển nhân vật tới vị trí đã lưu
                transform.position = new Vector3(data.pX, data.pY, data.pZ);
            }
            else
            {
                Debug.Log("Chưa có Checkpoint, nhân vật ở vị trí mặc định.");
            }
        }
    }
}