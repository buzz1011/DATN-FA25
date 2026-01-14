using System.Collections;
using UnityEngine;

public class TeleportDoor : MonoBehaviour
{
    [Header("--- CÀI ĐẶT DỊCH CHUYỂN ---")]
    public Transform destinationPoint; // Kéo điểm đến (Empty GameObject) vào đây
    [Tooltip("Thời gian để màn hình tối hẳn hoặc sáng hẳn")]
    public float fadeDuration = 0.5f; 
    [Tooltip("Thời gian giữ màn hình đen sau khi dịch chuyển")]
    public float blackScreenHoldTime = 1.0f; 

    [Header("--- CÀI ĐẶT HIỂN THỊ ---")]
    public CanvasGroup fadeCanvasGroup; // Kéo CanvasGroup của tấm nền đen vào đây
    public GameObject interactionPrompt; // Kéo ảnh nút "E" (trên đầu cửa) vào đây

    private bool playerInRange = false;
    private bool isTeleporting = false;
    private GameObject player;

    void Start()
    {
       
        // Ẩn nút E ngay khi bắt đầu game
        if (interactionPrompt != null) 
        {
            interactionPrompt.SetActive(false);
        }
    }

    void Update()
    {
        // Tự tìm Player theo Tag nếu chưa gán
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }

        // Logic: Ở gần + Chưa đang dịch chuyển + Nhấn E
        if (playerInRange && !isTeleporting && Input.GetKeyDown(KeyCode.E))
        {
            StartCoroutine(TeleportSequence());
        }
    }

    IEnumerator TeleportSequence()
    {
        isTeleporting = true;

        // 1. Ẩn nút E ngay lập tức cho gọn
        if (interactionPrompt != null) 
        {
            interactionPrompt.SetActive(false);
        }

        // 2. Làm tối màn hình (Fade In Black)
        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            fadeCanvasGroup.alpha = Mathf.Lerp(0f, 1f, timer / fadeDuration);
            yield return null;
        }
        fadeCanvasGroup.alpha = 1f; // Đảm bảo đen tuyệt đối

        // 3. Dịch chuyển vị trí người chơi
        if (player != null && destinationPoint != null)
        {
            player.transform.position = destinationPoint.position;
        }

        // 4. Chờ khi màn hình đang đen (Load map giả)
        yield return new WaitForSeconds(blackScreenHoldTime);

        // 5. Làm sáng màn hình (Fade Out Black)
        timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            fadeCanvasGroup.alpha = Mathf.Lerp(1f, 0f, timer / fadeDuration);
            yield return null;
        }
        fadeCanvasGroup.alpha = 0f; // Đảm bảo trong suốt hoàn toàn

        isTeleporting = false;
    }

    // --- PHÁT HIỆN NGƯỜI CHƠI ---
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            // Hiện nút E
            if (interactionPrompt != null) interactionPrompt.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            // Ẩn nút E
            if (interactionPrompt != null) interactionPrompt.SetActive(false);
        }
    }
}