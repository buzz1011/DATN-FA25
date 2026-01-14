using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class NPC_Tutorial : MonoBehaviour
{
    [Header("Dialogue UI")]
    public GameObject dialogueUI;
    public CanvasGroup dialogueGroup;      
    public RectTransform dialoguePanel;    
    public TextMeshProUGUI npcNameText;
    public TextMeshProUGUI dialogueText;
    public Image npcAvatarImage;
    public Image portrait;
    public Button skipButton;

    [Header("Dialogue Data")]
    public string npcName = "Old Tree";
    public Sprite npcPortrait;

    [TextArea(2, 4)]
    public string[] dialogues = {
        "Zzz... (NPC vẫn đang ngủ...)",
        "Ồ, con là ai vậy? Ta đã ngủ rất lâu rồi...",
        "Hãy thử di chuyển bằng [A] và [D].",
        "Tốt lắm, giờ hãy nhảy bằng [Space].",
        "Giỏi lắm! Giờ con có thể tiếp tục hành trình của mình."
    };

    [Header("Animation")]
    public Animator npcAnimator;
    public string animKo = "SleepTrigger";
    public string animWakeUp = "WakeUpTrigger";
    public string animIdle = "IdleTrigger";

    [Header("Timing")]
    public float dialogueDelay = 2f;
    public float typeSpeed = 0.03f;

    [Header("Smooth UI")]
    public float fadeDuration = 0.25f;
    public float popScale = 1.05f;     // scale lên nhẹ rồi về 1
    public float popDuration = 0.18f;

    private int currentIndex = 0;
    private bool dialogueActive = false;
    private bool hasAwakened = false;
    private bool isTyping = false;
    private bool skipTyping = false;
    private bool isSkipping = false;

    private Movement playerMovement;

    void Start()
    {
        dialogueUI.SetActive(false);

        if (dialogueGroup)
        {
            dialogueGroup.alpha = 0;
        }

        if (dialoguePanel)
        {
            dialoguePanel.localScale = Vector3.zero; // chuẩn bị pop-in
        }

        if (npcNameText) npcNameText.text = npcName;
        if (portrait && npcPortrait) portrait.sprite = npcPortrait;

        if (npcAvatarImage && npcPortrait)
            npcAvatarImage.sprite = npcPortrait;

        if (skipButton != null)
            skipButton.onClick.AddListener(SkipDialogue);

        var player = GameObject.FindGameObjectWithTag("Player");
        if (player)
            playerMovement = player.GetComponent<Movement>();
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (!dialogueActive)
            StartCoroutine(DialogueSequence());
    }


    // -------------------------------
    // UI SMOOTH SHOW
    // -------------------------------
    private IEnumerator SmoothShow()
    {
        dialogueUI.SetActive(true);

        // reset trạng thái
        dialogueGroup.alpha = 0;
        dialoguePanel.localScale = Vector3.zero;

        float t = 0;

        while (t < fadeDuration)
        {
            float lerp = t / fadeDuration;

            dialogueGroup.alpha = lerp;
            dialoguePanel.localScale = Vector3.Lerp(Vector3.zero, Vector3.one * popScale, lerp);

            t += Time.deltaTime;
            yield return null;
        }

        // scale về chuẩn 1
        t = 0;
        while (t < popDuration)
        {
            float lerp = t / popDuration;
            dialoguePanel.localScale = Vector3.Lerp(Vector3.one * popScale, Vector3.one, lerp);

            t += Time.deltaTime;
            yield return null;
        }

        dialogueGroup.alpha = 1;
        dialoguePanel.localScale = Vector3.one;
    }


    // -------------------------------
    // UI SMOOTH HIDE
    // -------------------------------
    private IEnumerator SmoothHide()
    {
        float t = 0;

        Vector3 startScale = dialoguePanel.localScale;

        while (t < fadeDuration)
        {
            float lerp = t / fadeDuration;

            dialogueGroup.alpha = 1 - lerp;
            dialoguePanel.localScale = Vector3.Lerp(startScale, Vector3.zero, lerp * 1.2f);

            t += Time.deltaTime;
            yield return null;
        }

        dialogueUI.SetActive(false);
    }


    private IEnumerator DialogueSequence()
    {
        dialogueActive = true;
        isSkipping = false;

        // 🔒 disable di chuyển
        if (playerMovement) playerMovement.enabled = false;

        // wake up animation
        if (!hasAwakened && npcAnimator)
        {
            npcAnimator.SetTrigger(animWakeUp);
            hasAwakened = true;
            yield return new WaitForSeconds(1.2f);
        }

        if (npcAnimator) npcAnimator.SetTrigger(animIdle);

        // smooth show UI
        yield return StartCoroutine(SmoothShow());

        currentIndex = 0;

        while (currentIndex < dialogues.Length && !isSkipping)
        {
            yield return StartCoroutine(TypeSentence(dialogues[currentIndex]));

            float elapsed = 0f;
            while (elapsed < dialogueDelay)
            {
                if (Input.anyKeyDown) break;
                elapsed += Time.deltaTime;
                yield return null;
            }

            currentIndex++;
        }

        //EndDialogue();
    }


    private IEnumerator TypeSentence(string sentence)
    {
        dialogueText.text = "";
        isTyping = true;
        skipTyping = false;

        foreach (char letter in sentence)
        {
            if (skipTyping) break;

            dialogueText.text += letter;
            yield return new WaitForSeconds(typeSpeed);

            if (Input.anyKeyDown)
            {
                skipTyping = true;
                break;
            }
        }

        if (skipTyping)
            dialogueText.text = sentence;

        isTyping = false;
    }


    public void SkipDialogue()
    {
        if (!dialogueActive) return;
        isSkipping = true;
    }


    //private void EndDialogue()
    //{
    //    QuestManager.Instance.ShowQuest();

    //    StartCoroutine(SmoothHide());

    //    dialogueActive = false;

    //    if (npcAnimator)
    //        npcAnimator.SetTrigger(animKo);

    //    if (playerMovement)
    //        playerMovement.enabled = true;
    //}
}
