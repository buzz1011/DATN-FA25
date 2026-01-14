using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueBoxOnly : MonoBehaviour
{
    public static DialogueBoxOnly Instance; 

    [Header("UI Components")]
    [SerializeField] private CanvasGroup dialogueCanvasGroup; 
    [SerializeField] private TextMeshProUGUI dialogueText;    
    
    [SerializeField] private TextMeshProUGUI skipPromptText; 

    [Header("Settings")]
    [SerializeField] private float autoSkipTime = 5f; 
    [SerializeField] private float minTimeBeforeSkip = 2f; 
    [SerializeField] private float fadeDuration = 0.5f; 

    private bool isDialogueActive = false;
    private Coroutine currentDialogueCoroutine;
    
    private Rigidbody2D playerRb;
    private RigidbodyConstraints2D originalConstraints; // Biến lưu trạng thái cũ

    // Property để các script khác truy cập
    public bool IsDialogueActive => isDialogueActive;
    private bool isFrozen = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        dialogueCanvasGroup.alpha = 0;
        dialogueCanvasGroup.blocksRaycasts = false;
        
        if (skipPromptText != null) skipPromptText.text = "";
    }

    public void StartDialogue(string[] lines)
    {
        if (currentDialogueCoroutine != null) StopCoroutine(currentDialogueCoroutine);
        currentDialogueCoroutine = StartCoroutine(RunDialogueSequence(lines));
    }

    // --- SỬA ĐỔI CHÍNH Ở ĐÂY: KHÓA NGANG + XOAY, THẢ DỌC ---
    // public void FreezePlayer(bool freeze)
    // {
    //     GameObject player = GameObject.FindGameObjectWithTag("Player");
    //     if (player != null)
    //     {
    //         playerRb = player.GetComponent<Rigidbody2D>();
    //         if (playerRb != null)
    //         {
    //             if (freeze)
    //             {
    //                 // 1. Lưu lại ràng buộc cũ (để trả lại sau này)
    //                 originalConstraints = playerRb.constraints;
                    
    //                 // 2. Chỉ dừng vận tốc NGANG, giữ nguyên vận tốc DỌC (để rơi tiếp nếu đang nhảy)
    //                 playerRb.linearVelocity = new Vector2(0, playerRb.linearVelocity.y);
                    
    //                 // 3. Khóa di chuyển X và Xoay Z. (Y vẫn thả lỏng cho trọng lực kéo)
    //                 playerRb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
    //             }
    //             else
    //             {
    //                 // Trả lại trạng thái cũ
    //                 playerRb.constraints = originalConstraints;
    //             }
    //         }
    //     }
    // }

    public void FreezePlayer(bool freeze)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerRb = player.GetComponent<Rigidbody2D>();
            if (playerRb != null)
            {
                if (freeze)
                {
                    // --- SỬA LỖI: CHỈ LƯU TRẠNG THÁI GỐC NẾU CHƯA BỊ KHÓA ---
                    if (!isFrozen) 
                    {
                        originalConstraints = playerRb.constraints; // Lưu trạng thái "Tự do"
                        isFrozen = true; // Đánh dấu là đã khóa
                    }
                    
                    // Thực hiện khóa (Vẫn giữ nguyên logic cũ của bạn)
                    playerRb.linearVelocity = new Vector2(0, playerRb.linearVelocity.y);
                    playerRb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
                }
                else
                {
                    // --- MỞ KHÓA ---
                    // Trả lại trạng thái gốc (Tự do)
                    playerRb.constraints = originalConstraints;
                    
                    // Đánh dấu là đã mở
                    isFrozen = false; 
                }
            }
        }
    }

    private IEnumerator RunDialogueSequence(string[] lines)
    {
        isDialogueActive = true;
        FreezePlayer(true);

        yield return StartCoroutine(FadeUI(0, 1));
        dialogueCanvasGroup.blocksRaycasts = true;

        foreach (string line in lines)
        {
            dialogueText.text = line;
            float timer = 0f;

            // Vòng lặp chờ 5s
            while (timer < autoSkipTime)
            {
                timer += Time.deltaTime;

                if (skipPromptText != null)
                {
                    float timeRemainingToSkip = minTimeBeforeSkip - timer;

                    if (timeRemainingToSkip > 0)
                    {
                        skipPromptText.text = $"{Mathf.CeilToInt(timeRemainingToSkip)}s";
                        skipPromptText.color = Color.red; 
                    }
                    else
                    {
                        skipPromptText.text = "Skip (P) "; 
                        skipPromptText.color = Color.green; 
                    }
                }

                if (timer >= minTimeBeforeSkip && Input.GetKeyDown(KeyCode.P))
                {
                    break; 
                }

                yield return null;
            }
            
            yield return null; 
        }

        if (skipPromptText != null) skipPromptText.text = "";

        dialogueCanvasGroup.blocksRaycasts = false;
        yield return StartCoroutine(FadeUI(1, 0));
        
        FreezePlayer(false);
        isDialogueActive = false;
    }

    private IEnumerator FadeUI(float startAlpha, float endAlpha)
    {
        float time = 0;
        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            dialogueCanvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, time / fadeDuration);
            yield return null;
        }
        dialogueCanvasGroup.alpha = endAlpha;
    }
}