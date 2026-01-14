using UnityEngine;

public class CutsceneSignal2 : MonoBehaviour
{
    [Header("References")]
    public GameObject Boss;            // Player của bạn
    public Camera mainCamera;            // Camera của gameplay
    public Camera cutsceneCamera;        // Camera của cutscene
    public AudioSource bossMusic;

    public void StartCutscene()
    {
        // Tắt player & gameplay camera
        if (Boss != null) Boss.SetActive(false);
        if (mainCamera != null) mainCamera.gameObject.SetActive(false);

        // Bật camera cutscene
        if (cutsceneCamera != null) cutsceneCamera.gameObject.SetActive(true);
    }

    // GỌI HÀM NÀY BẰNG SIGNAL KHI CUTSCENE KẾT THÚC
    public void EndCutscene()
    {
        AudioManager.Instance.StopMusic();

        // Bật Player + camera gameplay
        if (Boss != null) Boss.SetActive(true);
        if (mainCamera != null) mainCamera.gameObject.SetActive(true);

        // Tắt camera cutscene
        if (cutsceneCamera != null) cutsceneCamera.gameObject.SetActive(false);

        Debug.Log("Cutscene ended → Player activated!");

        // Hiển thị quest khi vào gameplay
        if (QuestManager.Instance != null)
            QuestManager.Instance.SetQuest("New quest!", "Tiêu diệt Boss.");
    }
    public void PlayBossMusic()
    {
        bossMusic.Play();
    }

}
