using UnityEngine;
using TMPro; 
using System.Collections;

public class BugNPC : MonoBehaviour
{
    [Header("UI Hội Thoại")]
    public GameObject dialoguePanel;      
    public TextMeshProUGUI dialogueText;  
    public GameObject promptE;            

    [Header("Cơ thể Bug & VFX")]
    public GameObject[] bugBodyParts; // 0: Đầu, 1: Tay, 2: Chân
    public GameObject attachVFXPrefab; 

    [Header("Kịch bản Thoại")]
    [TextArea] public string notEnoughLine = "Ngươi chưa tìm đủ! Ta cần ĐỦ 3 BỘ PHẬN. Thiếu 1 cái cũng không thành công.";
    [TextArea] public string foundAllLine = "Tuyệt vời! Ngươi đã tìm đủ tất cả. Nhấn E để tiến hành dung hợp!";
    [TextArea] public string fusingLine = "Đang đồng bộ hóa dữ liệu... Dung hợp bắt đầu!";
    
    [Header("Kịch bản Cutscene (Kết thúc)")]
    [TextArea] public string[] postFusionDialogue; 
    [TextArea] public string[] arrivalDialogue;    

    [Header("Cấu hình Di chuyển & Cổng")]
    public Transform targetPosition; 
    public GameObject finalGateObject; 
    public Animator bugAnimator;     
    public float runSpeed = 5f;
    public float waitDistance = 10.0f; // Khoảng cách chờ hộ tống

    [Header("Cài đặt khác")]
    public float timedelay = 1.0f; 
    
    // Biến trạng thái
    private bool isPlayerClose = false;
    private bool canPressE = false; 
    private Coroutine currentRoutine;
    private bool isCutscenePlaying = false; 

    void Start()
    {
        if (dialoguePanel != null) dialoguePanel.SetActive(false);
        if (promptE != null) promptE.SetActive(false);
        foreach (var part in bugBodyParts) if (part != null) part.SetActive(false);
        if (finalGateObject != null) finalGateObject.SetActive(false); 
    }

    void Update()
    {
        if (isCutscenePlaying) return;

        if (isPlayerClose && canPressE && Input.GetKeyDown(KeyCode.E))
        {
            PerformAction();
        }
        
        if (isPlayerClose && Input.GetKeyDown(KeyCode.P) && IsDialogueActive())
        {
            // Logic skip
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCutscenePlaying) return;

        if (other.CompareTag("Player"))
        {
            isPlayerClose = true;
            
            // Chỉ bắt đầu hội thoại nếu ĐÃ CÓ ÍT NHẤT 1 MÓN ĐỒ
            // Lần đầu gặp (chưa có gì) -> Im lặng
            if (BugQuestManager.Instance != null && BugQuestManager.Instance.HasAnyPart())
            {
                if (currentRoutine != null) StopCoroutine(currentRoutine);
                currentRoutine = StartCoroutine(AutoDialogueSequence());
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (isCutscenePlaying) return;

        if (other.CompareTag("Player"))
        {
            isPlayerClose = false;
            canPressE = false; 
            CloseDialogue();
            if (promptE != null) promptE.SetActive(false);
            if (currentRoutine != null) StopCoroutine(currentRoutine);
        }
    }

    IEnumerator AutoDialogueSequence()
    {
        canPressE = false; 
        if (promptE != null) promptE.SetActive(false);

        if (BugQuestManager.Instance.IsQuestCompleted()) yield break;

        string textToShow = DetermineDialogue();
        ShowDialoguePanel(textToShow);

        float timer = 0f;
        while (timer < 3.0f)
        {
            if (Input.GetKeyDown(KeyCode.P)) break;
            timer += Time.deltaTime;
            yield return null;
        }

        CloseDialogue();

        // --- SỬA LẠI: Kiểm tra đủ 3 món từ Manager ---
        if (BugQuestManager.Instance.HasCollectedAllParts())
        {
            if (promptE != null) promptE.SetActive(true);
            canPressE = true;
        }
    }

    string DetermineDialogue()
    {
        // --- SỬA LẠI: Logic 3 món ---
        if (BugQuestManager.Instance.HasCollectedAllParts()) return foundAllLine; 
        return notEnoughLine;
    }

    void PerformAction()
    {
        StartCoroutine(FuseAllPartsRoutine());
    }

    IEnumerator FuseAllPartsRoutine()
    {
        isCutscenePlaying = true; 
        canPressE = false;
        if (promptE != null) promptE.SetActive(false);

        // 1. Dung hợp
        ShowDialoguePanel(fusingLine);
        yield return new WaitForSeconds(1.5f);
        CloseDialogue();

        // --- SỬA LẠI: Gắn đủ 3 bộ phận ---
        yield return StartCoroutine(AttachPartWithVFX(0)); // Đầu
        yield return StartCoroutine(AttachPartWithVFX(1)); // Tay
        yield return StartCoroutine(AttachPartWithVFX(2)); // Chân

        BugQuestManager.Instance.GiveAllParts(); 

        // 2. Bắt đầu Cutscene Chính
        yield return StartCoroutine(CutsceneSequence());
    }

    IEnumerator CutsceneSequence()
    {
        // Thoại trước khi đi
        foreach (string line in postFusionDialogue)
        {
            ShowDialoguePanel(line);
            yield return new WaitForSeconds(3.0f); 
        }
        CloseDialogue();

        // Di chuyển (Hộ tống)
        if (targetPosition != null)
        {
            Transform playerTransform = GameObject.FindGameObjectWithTag("Player").transform;

            while (Vector3.Distance(transform.position, targetPosition.position) > 0.1f)
            {
                // Logic Hộ tống: Chờ nếu Player xa quá
                float distToPlayer = Vector3.Distance(transform.position, playerTransform.position);

                if (distToPlayer > waitDistance)
                {
                    if (bugAnimator != null) bugAnimator.Play("BugIdle");
                }
                else
                {
                    if (bugAnimator != null) bugAnimator.Play("BugRun");

                    // Quay mặt
                    if (targetPosition.position.x > transform.position.x) 
                        transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                    else 
                        transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);

                    transform.position = Vector3.MoveTowards(transform.position, targetPosition.position, runSpeed * Time.deltaTime);
                }

                yield return null; 
            }

            if (bugAnimator != null) bugAnimator.Play("BugIdle"); 
        }

        // Thoại tại đích
        foreach (string line in arrivalDialogue)
        {
            ShowDialoguePanel(line);
            yield return new WaitForSeconds(3.0f);
        }
        CloseDialogue();

        yield return new WaitForSeconds(1.0f); 

        if (attachVFXPrefab != null)
        {
            Instantiate(attachVFXPrefab, transform.position, Quaternion.identity);
        }

        if (finalGateObject != null)
        {
            finalGateObject.SetActive(true);
        }

        gameObject.SetActive(false);
    }

    IEnumerator AttachPartWithVFX(int index)
    {
        if (index < bugBodyParts.Length && bugBodyParts[index] != null)
        {
            if (attachVFXPrefab != null)
                Instantiate(attachVFXPrefab, bugBodyParts[index].transform.position, Quaternion.identity);

            bugBodyParts[index].SetActive(true);
        }
        yield return new WaitForSeconds(timedelay);
    }

    void ShowDialoguePanel(string text)
    {
        if (dialoguePanel != null) dialoguePanel.SetActive(true);
        if (dialogueText != null) dialogueText.text = text;
    }

    void CloseDialogue()
    {
        if (dialoguePanel != null) dialoguePanel.SetActive(false);
    }

    bool IsDialogueActive()
    {
        return dialoguePanel != null && dialoguePanel.activeSelf;
    }
}