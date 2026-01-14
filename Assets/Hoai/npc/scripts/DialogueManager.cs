using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [Header("UI Components")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;
    // Thêm biến này để điều khiển độ mờ
    public CanvasGroup dialogueCanvasGroup; 

    [Header("Cấu hình chung")]
    public float timePerLine = 5f;
    [Tooltip("Thời gian hiệu ứng hiện/ẩn bảng thoại (giây)")]
    public float fadeDuration = 0.5f; 
    [Tooltip("Thời gian chờ SAU KHI bảng đã tắt hẳn mới cho di chuyển")]
    public float movementUnlockDelay = 0.5f;

    [Header("Tự động tìm Player")]
    public string playerScriptToLock = "PlayerMovement"; 

    private Queue<string> sentences;
    public bool isDialogueActive = false;
    private float timer;
    
    private MonoBehaviour playerMovementComponent;
    private Rigidbody2D playerRb;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        sentences = new Queue<string>();

        // Đảm bảo ban đầu panel tắt và mờ
        if(dialoguePanel != null) 
        {
            dialoguePanel.SetActive(false);
            if(dialogueCanvasGroup != null) dialogueCanvasGroup.alpha = 0;
        }
    }

    private void Start()
    {
        
    }

    private void Update()
    {
        // Tự tìm Player (Giữ nguyên logic cũ)
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        //if (playerObj != null)
        //{
        //    playerRb = playerObj.GetComponent<Rigidbody2D>();
        //    playerMovementComponent = playerObj.GetComponent(playerScriptToLock) as MonoBehaviour;
        //}
        if (!isDialogueActive) return;

        timer += Time.deltaTime;

        // Logic qua câu
        if (timer >= timePerLine || Input.GetKeyDown(KeyCode.Z))
        {
            DisplayNextSentence();
        }
    }

    public void StartDialogue(string[] lines)
    {
        if (isDialogueActive) return; 

        isDialogueActive = true;
        dialoguePanel.SetActive(true); // Bật GameObject lên trước
        
        // --- HIỆU ỨNG HIỆN DẦN ---
        StartCoroutine(FadeCanvasGroup(0f, 1f)); 
        // -------------------------

        // Khóa Player
        //if (playerMovementComponent != null) playerMovementComponent.enabled = false;
        //if (playerRb != null) playerRb.linearVelocity = Vector2.zero; 

        sentences.Clear();
        foreach (string line in lines)
        {
            sentences.Enqueue(line);
        }

        DisplayNextSentence();
    }

    public void DisplayNextSentence()
    {
        timer = 0f;
        if (sentences.Count == 0)
        {
            EndDialogue();
            return;
        }

        string sentence = sentences.Dequeue();
        dialogueText.text = sentence;
    }

    void EndDialogue()
    {
        isDialogueActive = false; // Ngừng logic đếm giờ ngay
        
        // Bắt đầu quy trình tắt: Mờ dần -> Chờ -> Mở khóa
        StartCoroutine(EndDialogueSequence());
    }

    // Coroutine xử lý chuỗi hành động kết thúc
    IEnumerator EndDialogueSequence()
    {
        // 1. Mờ dần (Fade Out) từ 1 xuống 0
        yield return StartCoroutine(FadeCanvasGroup(1f, 0f));

        // 2. Tắt hẳn GameObject sau khi đã mờ hết
        dialoguePanel.SetActive(false);

        // 3. Chờ thêm thời gian an toàn (0.5s như bạn yêu cầu)
        yield return new WaitForSeconds(movementUnlockDelay);

        // 4. Mở khóa Player
        if (playerMovementComponent != null)
        {
            playerMovementComponent.enabled = true;
        }
    }

    // Hàm chung để xử lý Fade In/Out
    IEnumerator FadeCanvasGroup(float start, float end)
    {
        float counter = 0f;
        
        while (counter < fadeDuration)
        {
            counter += Time.deltaTime;
            // Lerp giúp chuyển giá trị mượt mà theo thời gian
            if(dialogueCanvasGroup != null)
                dialogueCanvasGroup.alpha = Mathf.Lerp(start, end, counter / fadeDuration);
            
            yield return null; // Chờ 1 frame
        }

        // Đảm bảo giá trị cuối cùng chính xác
        if(dialogueCanvasGroup != null) dialogueCanvasGroup.alpha = end;
    }
}