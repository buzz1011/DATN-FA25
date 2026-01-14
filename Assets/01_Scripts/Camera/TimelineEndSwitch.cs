using UnityEngine;
using UnityEngine.Playables;

public class TimelineEndSwitchNormalCam : MonoBehaviour
{
    public PlayableDirector director;
    
    [Header("Main Objects")]
    public GameObject mainPlayer;
    public Camera mainCamera;

    [Header("Cutscene Objects")]
    public GameObject cutscenePlayer;
    public Camera cutsceneCamera;

    private bool hasFinished = false; // Cờ để tránh chạy 2 lần

    void Start()
    {
        if (director != null) director.stopped += OnTimelineFinished;
    }

    void OnDestroy()
    {
        if (director != null) director.stopped -= OnTimelineFinished;
    }

    // Hàm này tự chạy khi hết giờ
    void OnTimelineFinished(PlayableDirector pd)
    {
        FinishAndDestroy();
    }

    // Gắn hàm này vào Nút Skip
    public void SkipCutscene()
    {
        if (director != null) director.Stop(); // Dừng timeline
        FinishAndDestroy(); // Gọi cưỡng ép kết thúc ngay lập tức
    }

    // Logic chính: Xử lý xong -> Tự hủy
    void FinishAndDestroy()
    {
        if (hasFinished) return; // Nếu đã chạy rồi thì thôi
        hasFinished = true;

        // 1. Bật nhạc (Quan trọng: Gọi cái này TRƯỚC khi Destroy)
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMusic("MainMenuTheme");
        }

        // 2. Chuyển Camera & Player
        if (cutscenePlayer != null) cutscenePlayer.SetActive(false);
        if (cutsceneCamera != null) cutsceneCamera.gameObject.SetActive(false);

        if (mainPlayer != null) mainPlayer.SetActive(true);
        if (mainCamera != null) mainCamera.gameObject.SetActive(true);

        // 3. Update Quest
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.SetQuest("New quest!", "Tìm 3 viên tinh thể.");
        }


        // 4. VĨNH BIỆT (Hủy chính GameObject chứa script này)
        // Lưu ý: Dùng Destroy thì hết frame nó mới mất, dùng SetActive(false) thì mất ngay.
        // Khuyên dùng Destroy nếu không cần dùng lại nữa.
        Destroy(gameObject); 
    }
}