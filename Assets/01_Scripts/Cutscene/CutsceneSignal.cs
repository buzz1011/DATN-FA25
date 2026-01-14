using UnityEngine;

public class CutsceneController : MonoBehaviour
{
    [Header("References")]
    public GameObject player;            // Player của bạn
    public Camera mainCamera;            // Camera của gameplay
    public Camera cutsceneCamera;        // Camera của cutscene

    public void StartCutscene()
    {
        // Tắt player & gameplay camera
        if (player != null) player.SetActive(false);
        if (mainCamera != null) mainCamera.gameObject.SetActive(false);

        // Bật camera cutscene
        if (cutsceneCamera != null) cutsceneCamera.gameObject.SetActive(true);
    }

    // GỌI HÀM NÀY BẰNG SIGNAL KHI CUTSCENE KẾT THÚC
    public void EndCutscene()
    {
        // Bật Player + camera gameplay
        if (player != null) player.SetActive(true);
        if (mainCamera != null) mainCamera.gameObject.SetActive(true);

        // Tắt camera cutscene
        if (cutsceneCamera != null) cutsceneCamera.gameObject.SetActive(false);

        Debug.Log("Cutscene ended → Player activated!");

        //  Hiển thị quest khi vào gameplay
        if (QuestManager.Instance != null)
        AudioManager.Instance.PlayMusic("MainMenuTheme");
            QuestManager.Instance.SetQuest("New quest!", "Tìm và kích hoạt các trụ để mở cổng.");
    }

}
