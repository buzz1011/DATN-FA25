using UnityEngine;
using TMPro;

public class NPCDialogue : MonoBehaviour
{
    [Header("References")]
    public GameObject dialoguePanel;
    public TypewriterEffect typewriter;
    public TMP_Text nameText;

    [Header("Dialogue Lines")]
    [TextArea]
    public string[] dialogueLines;

    private int currentIndex = 0;
    private bool playerInRange = false;
    private bool isTalking = false;
    private bool isTyping = false;

    private Transform player;

    void Start()
    {
        dialoguePanel.SetActive(false);
    }

    void Update()
    {
        if (playerInRange)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (!isTalking)
                {
                    StartDialogue();
                }
                else
                {
                    if (isTyping)
                    {

                        SkipTyping();
                    }
                    else
                    {
                        // Qua câu tiếp theo
                        NextLine();
                    }
                }
            }
        }
    }

    void StartDialogue()
    {
        isTalking = true;
        dialoguePanel.SetActive(true);
        currentIndex = 0;

        ShowLine();
    }

    void ShowLine()
    {
        isTyping = true;
        typewriter.ShowText(dialogueLines[currentIndex]);
        Invoke(nameof(FinishTyping), dialogueLines[currentIndex].Length * typewriter.typingSpeed);
    }

    void FinishTyping()
    {
        isTyping = false;
    }

    void SkipTyping()
    {
        // Hiện full câu ngay lập tức
        typewriter.dialogueText.text = dialogueLines[currentIndex];
        isTyping = false;
        CancelInvoke(nameof(FinishTyping));
    }

    void NextLine()
    {
        currentIndex++;

        if (currentIndex >= dialogueLines.Length)
        {
            EndDialogue();
            return;
        }

        ShowLine();
    }

    void EndDialogue()
    {
        dialoguePanel.SetActive(false);
        typewriter.ClearText();
        isTalking = false;
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            playerInRange = true;
            player = col.transform;
        }
    }

    private void OnTriggerExit2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }
}
