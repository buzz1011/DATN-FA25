using UnityEngine;
using System.Collections;
using Unity.Cinemachine;

public class PillarMechanism : MonoBehaviour
{
    [Header("UI & Tương tác")]
    public GameObject promptE;

    [Header("Cấu hình Trụ (3 viên nhỏ)")]
    public GameObject[] socketStones;

    [Header("Hiệu ứng Hoàn thành")]
    public GameObject finalStone;       
    public GameObject completeVFXPrefab; 
    public Transform vfxPosition;       
    public float vfxDelayDuration = 1.5f; 
    
    [Header("Tinh chỉnh hiệu ứng")]
    public float flyDuration = 0.5f; // Thời gian bay về tâm

    // --- PHẦN MỚI THÊM VÀO ---
    [Header("Phần Thưởng Cuối")]
    public GameObject rewardItem;       // Kéo vật phẩm (Key/Gem) vào đây
    public GameObject rewardVFXPrefab;  // Kéo VFX khói vào đây

    [Header("Thoại Kết Thúc (MỚI)")]
    [TextArea(3, 10)] 
    public string[] completionDialogue; // Nhập nội dung thoại muốn hiện khi nhận quà vào đây
    // --------------------------

    [Header("Kết quả")]
    private bool isPlayerClose = false;
    private int stonesInsertedCount = 0;
    private bool isProcessStarted = false; // Biến kiểm tra xem quá trình tự động đã bắt đầu chưa

    [Header("Kết nối Cửa")]
    public StoneGateController gateController;
    public CinemachineCamera cinemachineCamera;

    void Start()
    {
        if (promptE != null) promptE.SetActive(false);

        // Ẩn 3 viên đá nhỏ
        foreach (var stone in socketStones)
        {
            if (stone != null) stone.SetActive(false);
        }

        // Ẩn viên đá thứ 4 lúc đầu
        if (finalStone != null) finalStone.SetActive(false);

        // --- MỚI: Ẩn vật phẩm phần thưởng lúc đầu ---
        if (rewardItem != null) rewardItem.SetActive(false);
    }

    void Update()
    {
        // Điều kiện: Gần + Bấm E + Chưa bắt đầu gắn + Chưa gắn xong
        if (isPlayerClose && Input.GetKeyDown(KeyCode.E) && !isProcessStarted && stonesInsertedCount == 0)
        {
            // Kiểm tra trong túi đồ xem có đủ đá không (Ví dụ cần 3 viên)
            if (PillarQuestManager.Instance != null && 
                PillarQuestManager.Instance.pillarStonesCollected >= socketStones.Length)
            {
                // Bắt đầu chuỗi tự động
                StartCoroutine(AutoInsertRoutine());
            }
            else
            {
                Debug.Log("Chưa đủ đá để kích hoạt trụ!");
            }
        }
    }

    // --- HÀM TỰ ĐỘNG GẮN ĐÁ ---
    IEnumerator AutoInsertRoutine()
    {
        isProcessStarted = true; // Khóa không cho bấm E nữa
        
        // Tắt UI nhắc nhở ngay
        if (promptE != null) promptE.SetActive(false);

        // Vòng lặp gắn từng viên đá
        for (int i = 0; i < socketStones.Length; i++)
        {
            // Trừ đá trong túi (Logic quản lý)
            if (PillarQuestManager.Instance.TryUseStone())
            {
                AudioManager.Instance.PlaySFX("Ting");
                // Hiện viên đá lên trụ
                socketStones[i].SetActive(true);
                stonesInsertedCount++;
                
                Debug.Log($"Tự động gắn viên thứ {stonesInsertedCount}");

                // Chờ 1 giây trước khi gắn viên tiếp theo (theo yêu cầu)
                yield return new WaitForSeconds(1.0f);
            }
        }

        // Sau khi gắn đủ hết đá -> Kích hoạt chuỗi hiệu ứng hợp nhất
        ActivatePillarSuccess();
        
    }

    void ActivatePillarSuccess()
    {
        AudioManager.Instance.PlaySFX("Success");
        // 1. Lia camera ngay lập tức
        StartCoroutine(LiaCameraLavaVipPro(4.2f)); // Delay 0 để lia luôn cho kịch tính

        // 2. Chạy chuỗi hiệu ứng biến hình (Bay về tâm -> VFX -> Đổi đá)
        StartCoroutine(FinalTransformationRoutine());

        // 3. Mở cửa sau (canh chỉnh delay cho khớp: 1s chờ + 0.5s bay + vfx)
        StartCoroutine(DelayedOpenGate(6.5f));

        // 4. Trả camera về VÀ Hiện vật phẩm (10s)
        StartCoroutine(ResetCameraAfterDelay(10.0f));

        isPlayerClose = false;
    }

    private IEnumerator FinalTransformationRoutine()
    {
        // Lúc này đá đã gắn xong hết rồi (do hàm AutoInsertRoutine làm)
        // Ta chờ thêm 1 xíu hoặc bắt đầu gom luôn tùy ý. 
        // Ở đây để 0.5s nghỉ nhịp sau viên cuối cùng rồi mới gom.
        yield return new WaitForSeconds(0.5f);

        Debug.Log("Đá đang bay về tâm...");

        // Vị trí đích (Tâm VFX)
        Vector3 targetPos = (vfxPosition != null) ? vfxPosition.position : transform.position;

        // Lưu vị trí đầu
        Vector3[] startPositions = new Vector3[socketStones.Length];

        // --- TẮT PHYSICS/ANIMATOR ---
        for (int i = 0; i < socketStones.Length; i++)
        {
            if (socketStones[i] != null)
            {
                startPositions[i] = socketStones[i].transform.position;
                Animator anim = socketStones[i].GetComponent<Animator>();
                if (anim != null) anim.enabled = false;
                Rigidbody2D rb = socketStones[i].GetComponent<Rigidbody2D>();
                if (rb != null) rb.simulated = false; 
            }
        }

        // --- HIỆU ỨNG BAY VỀ TÂM ---
        float timer = 0f;
        while (timer < flyDuration)
        {
            timer += Time.deltaTime;
            float t = timer / flyDuration;
            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            for (int i = 0; i < socketStones.Length; i++)
            {
                if (socketStones[i] != null)
                {
                    socketStones[i].transform.position = Vector3.Lerp(startPositions[i], targetPos, smoothT);
                }
            }
            yield return null;
        }

        // Đảm bảo đá nằm đúng tâm
        foreach (var stone in socketStones)
        {
            if (stone != null) stone.transform.position = targetPos;
        }
        foreach (var stone in socketStones)
        {
            if (stone != null) stone.SetActive(false);
        }
        

        // --- KÍCH HOẠT VFX ---
        Debug.Log("Hợp nhất hoàn tất! Kích hoạt VFX...");
        if (completeVFXPrefab != null)
        {
            Instantiate(completeVFXPrefab, targetPos, Quaternion.identity);
        }


        // Chờ 0.2s để VFX che lấp
        yield return new WaitForSeconds(0.2f);

        // --- ẨN ĐÁ CŨ - HIỆN ĐÁ MỚI ---
        if (finalStone != null)
        {
            finalStone.SetActive(true);
        }
    }

    private IEnumerator LiaCameraLavaVipPro(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (cinemachineCamera != null)
        {
            cinemachineCamera.Priority = 60;
        }
    }

    private IEnumerator ResetCameraAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        
        // Trả Camera về
        if (cinemachineCamera != null)
        {
            cinemachineCamera.Priority = 0;
        }
        
        if (QuestManager.Instance != null)
            QuestManager.Instance.SetQuest("New quest!", "Tìm đường và tiêu diệt quái Crystal.");

        // --- HIỆU ỨNG & VẬT PHẨM ---
        if (rewardItem != null)
        {
            // Tạo khói ngay vị trí vật phẩm
            if (rewardVFXPrefab != null)
            {
               Instantiate(rewardVFXPrefab, rewardItem.transform.position, Quaternion.identity);
            }

            // Hiện vật phẩm
            rewardItem.SetActive(true);
            Debug.Log("Đã xuất hiện vật phẩm phần thưởng!");
            //chờ 0.5s rồi hiện thoại
            yield return new WaitForSeconds(0.5f);
            DialogueBoxOnly.Instance.StartDialogue(completionDialogue);
            
        }
    }

    private IEnumerator DelayedOpenGate(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (gateController != null)
        {
            gateController.OpenGate();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isProcessStarted)
        {
            // Kiểm tra: Phải ĐỦ ĐÁ trong túi mới hiện nút E
            if (PillarQuestManager.Instance != null && 
                PillarQuestManager.Instance.pillarStonesCollected >= socketStones.Length)
            {
                isPlayerClose = true;
                if (promptE != null) promptE.SetActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerClose = false;
            if (promptE != null) promptE.SetActive(false);
        }
    }
}