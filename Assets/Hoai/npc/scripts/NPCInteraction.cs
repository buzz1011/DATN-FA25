using UnityEngine;
using System.Collections;

public class NPCInteraction : MonoBehaviour
{
    [Header("Cài đặt NPC")]
    public GameObject promptE;
    [TextArea(3, 10)]
    public string[] dialogueLines;

    [Header("Quest sau khi nói chuyện xong")]
    public string questTitle = "New quest!";
    [TextArea(2, 5)]
    public string questDescription = "Find three energy stones.";

    [Header("Spawn/Show Stones After Dialogue")]
    public GameObject[] energyStonesToEnable;   // ✅ kéo 3 viên đá (đang inactive) vào đây

    private bool isPlayerClose = false;
    private bool hasGivenQuest = false;

    void Start()
    {
        if (promptE != null)
            promptE.SetActive(false);

        // ✅ đảm bảo đá đang ẩn trước khi nhận quest
        if (energyStonesToEnable != null)
        {
            foreach (var s in energyStonesToEnable)
                if (s != null) s.SetActive(false);
        }
    }

    void Update()
    {
        if (!isPlayerClose) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (DialogueManager.Instance != null && !DialogueManager.Instance.isDialogueActive)
            {
                if (QuestManager.Instance != null && QuestManager.Instance.IsVisible)
                    QuestManager.Instance.HideInstant();

                DialogueManager.Instance.StartDialogue(dialogueLines);
                if (promptE != null) promptE.SetActive(false);

                StartCoroutine(GiveQuestAfterDialogue());
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        isPlayerClose = true;

        if (promptE != null &&
            DialogueManager.Instance != null &&
            !DialogueManager.Instance.isDialogueActive)
        {
            promptE.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        isPlayerClose = false;
        if (promptE != null) promptE.SetActive(false);
    }

    IEnumerator GiveQuestAfterDialogue()
    {
        while (DialogueManager.Instance != null && !DialogueManager.Instance.isDialogueActive)
            yield return null;

        while (DialogueManager.Instance != null && DialogueManager.Instance.isDialogueActive)
            yield return null;

        if (!hasGivenQuest)
        {
            // 1) Set quest
            if (QuestManager.Instance != null)
                QuestManager.Instance.SetQuest(questTitle, questDescription);

            // 2) ✅ Hiện 3 viên đá sau khi hội thoại kết thúc
            if (energyStonesToEnable != null)
            {
                foreach (var s in energyStonesToEnable)
                    if (s != null) s.SetActive(true);
            }

            hasGivenQuest = true;
        }
    }
}
