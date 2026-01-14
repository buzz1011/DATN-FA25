using UnityEngine;
using System.Collections; 
using Unity.Cinemachine; // Đổi về namespace này để khớp với LamppostController

public class DialogueTrigger : MonoBehaviour
{
    [Header("Nội dung thoại")]
    [TextArea(3, 10)]
    public string[] lines;

    [Header("Cấu hình Cutscene Camera")]
    public bool useCameraCutscene = false; 
    
    [Tooltip("Kéo Virtual Camera dùng để lia vào đây")]
    public CinemachineCamera targetCamera; 
    
    [Tooltip("Kéo vị trí đích mà Camera sẽ lia tới vào đây")]
    public Transform panTarget; 

    [Tooltip("Thời gian lia camera (giây)")]
    public float panDuration = 2.0f;

    private bool hasTriggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !hasTriggered)
        {
            hasTriggered = true; 

            if (useCameraCutscene)
            {
                StartCoroutine(PlayCameraSequence());
            }
            else
            {
                ShowDialogue();
            }
        }
    }

    private IEnumerator PlayCameraSequence()
    {
        // 0. Khóa Player để tránh di chuyển lung tung
        if (DialogueBoxOnly.Instance != null)
        {
            DialogueBoxOnly.Instance.FreezePlayer(true);
        }

        // --- BẮT ĐẦU QUY TRÌNH LIA CAM ---
        
        // 1. Tạo điểm ảo (Dummy Target) tại vị trí Camera hiện tại
        // Mục đích: Để camera bắt đầu chạy từ vị trí người chơi, không bị giật
        GameObject camTargetPoint = new GameObject("CinemachineTarget_Temp_Dialogue");
        if (Camera.main != null)
        {
            camTargetPoint.transform.position = Camera.main.transform.position;
        }
        else
        {
            camTargetPoint.transform.position = transform.position;
        }

        // 2. Setup Cinemachine
        if (targetCamera != null && panTarget != null)
        {
            targetCamera.Follow = camTargetPoint.transform;
            targetCamera.Priority = 999; // Chiếm quyền camera
            targetCamera.gameObject.SetActive(true);

            // 3. Di chuyển điểm ảo từ từ đến đích (Lia máy)
            // Thay vì chờ cứng 2s, ta chờ cho hàm di chuyển chạy xong
            yield return StartCoroutine(MoveTargetSmoothly(camTargetPoint.transform, panTarget.position, panDuration));
        }
        else
        {
            Debug.LogWarning("DialogueTrigger: Thiếu TargetCamera hoặc PanTarget! Bỏ qua diễn hoạt.");
        }

        // 4. Chờ thêm 1 giây cho người chơi nhìn rõ mục tiêu
        yield return new WaitForSeconds(1.0f);

        // 5. Trả Camera về Player
        if (targetCamera != null)
        {
            targetCamera.Priority = 0;
            targetCamera.gameObject.SetActive(false);
        }

        // Xóa điểm ảo cho sạch Scene
        Destroy(camTargetPoint);

        // 6. Hiện thoại
        ShowDialogue();

        if (QuestManager.Instance != null)
            QuestManager.Instance.SetQuest("New quest!", "Thắp sáng Trụ.");
    }

    // Hàm di chuyển mượt (Sử dụng lại từ LamppostController)
    private IEnumerator MoveTargetSmoothly(Transform targetObj, Vector3 destination, float duration)
    {
        Vector3 startPos = targetObj.position;
        // Giữ nguyên trục Z để không ảnh hưởng độ sâu camera 2D
        Vector3 endPos = new Vector3(destination.x, destination.y, startPos.z);
        
        float timer = 0f;
        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = timer / duration;
            // SmoothStep: Giúp chuyển động khởi đầu chậm - giữa nhanh - kết thúc chậm
            t = t * t * (3f - 2f * t); 
            
            targetObj.position = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }
        targetObj.position = endPos;
    }

    private void ShowDialogue()
    {
        if (DialogueBoxOnly.Instance != null)
        {
            // Lưu ý: StartDialogue thường cũng sẽ gọi FreezePlayer(true), 
            // nhưng không sao vì ta đã freeze từ đầu rồi.
            DialogueBoxOnly.Instance.StartDialogue(lines);
        }
        else
        {
            Debug.LogWarning("Không tìm thấy DialogueBoxOnly Manager!");
        }
            
    }
}