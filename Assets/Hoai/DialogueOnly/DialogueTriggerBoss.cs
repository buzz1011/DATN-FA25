using UnityEngine;
using System.Collections; 
using Unity.Cinemachine; 

public class DialogueTriggerBoss : MonoBehaviour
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
                AudioManager.Instance.PlayMusic("Boss");
            }
            else
            {
                ShowDialogue();
            }
        }
    }

    private IEnumerator PlayCameraSequence()
    {
        // 0. Khóa Player
        if (DialogueBoxOnlyBoss.Instance != null)
        {
            DialogueBoxOnlyBoss.Instance.FreezePlayer(true);
        }

        // --- BẮT ĐẦU QUY TRÌNH LIA CAM ---
        
        // 1. Tạo điểm ảo (Dummy Target)
        GameObject camTargetPoint = new GameObject("CinemachineTarget_Temp_Dialogue");
        if (Camera.main != null)
            camTargetPoint.transform.position = Camera.main.transform.position;
        else
            camTargetPoint.transform.position = transform.position;

        // 2. Setup Cinemachine & Lia máy
        if (targetCamera != null && panTarget != null)
        {
            targetCamera.Follow = camTargetPoint.transform;
            targetCamera.Priority = 999; 
            targetCamera.gameObject.SetActive(true);

            // Di chuyển từ từ đến đích
            yield return StartCoroutine(MoveTargetSmoothly(camTargetPoint.transform, panTarget.position, panDuration));
        }

        // 3. Chờ 1 giây sau khi lia xong (theo yêu cầu)
        yield return new WaitForSeconds(1.0f);

        // 4. HIỆN THOẠI (Đưa lên trước khi trả cam)
        ShowDialogue();

        // 5. CHỜ THOẠI KẾT THÚC (Quan trọng: Code sẽ đứng yên tại dòng này đến khi tắt bảng thoại)
        if (DialogueBoxOnlyBoss.Instance != null)
        {
            // Kiểm tra biến IsDialogueActive (giả sử Manager của bạn có biến này)
            // Nếu Manager của bạn tên khác, hãy đổi lại cho đúng
            yield return new WaitUntil(() => !DialogueBoxOnlyBoss.Instance.IsDialogueActive);
        }
        else
        {
            // Dự phòng nếu không tìm thấy Manager thì chờ đại 3s để không bị kẹt
            yield return new WaitForSeconds(3.0f);
        }

        // 6. Trả Camera về Player (Sau khi thoại xong mới chạy dòng này)
        if (targetCamera != null)
        {
            targetCamera.Priority = 0;
            targetCamera.gameObject.SetActive(false);
        }

        // Xóa điểm ảo
        Destroy(camTargetPoint);
    }

    // Hàm di chuyển mượt
    private IEnumerator MoveTargetSmoothly(Transform targetObj, Vector3 destination, float duration)
    {
        Vector3 startPos = targetObj.position;
        Vector3 endPos = new Vector3(destination.x, destination.y, startPos.z);
        
        float timer = 0f;
        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = timer / duration;
            t = t * t * (3f - 2f * t); 
            
            targetObj.position = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }
        targetObj.position = endPos;
    }

    private void ShowDialogue()
    {
        if (DialogueBoxOnlyBoss.Instance != null)
        {
            DialogueBoxOnlyBoss.Instance.StartDialogue(lines);
        }
        else
        {
            Debug.LogWarning("Không tìm thấy DialogueBoxOnlyBoss Manager!");
        }
    }
}