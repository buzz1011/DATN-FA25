using System.Text;
using UnityEngine;
using TMPro;

public class MultiQuestHUD : MonoBehaviour
{
    [Header("Tracked Quests")]
    [Tooltip("Danh sách các NPC nhiệm vụ cần hiển thị trên HUD")]
    public SimpleQuestNPC[] quests;

    [Header("UI")]
    public CanvasGroup group;
    public TextMeshProUGUI text;

    [Header("Behavior")]
    [Tooltip("Ẩn panel khi không có nhiệm vụ nào đang active")]
    public bool hideWhenNoActive = true;

    void Reset()
    {
        group = GetComponent<CanvasGroup>();
        text = GetComponentInChildren<TextMeshProUGUI>();
    }

    void Update()
    {
        if (quests == null || quests.Length == 0 || text == null || group == null)
            return;

        StringBuilder sb = new StringBuilder();
        int activeCount = 0;

        foreach (var q in quests)
        {
            if (q == null) continue;
            if (!q.IsActiveForHud()) continue;

            activeCount++;

            string title = string.IsNullOrEmpty(q.questTitle) ? q.name : q.questTitle;
            string objective = q.GetObjectiveSummary();

            bool isMain = q.isMainQuest;
            bool ready = (q.state == SimpleQuestNPC.QuestState.ReadyToTurnIn);

            // Ví dụ: [MAIN] Nhặt đá cho làng (Trả nhiệm vụ)
            sb.Append(isMain ? "[MAIN] " : "[SIDE] ");
            sb.Append(title);
            if (ready) sb.Append(" (Trả nhiệm vụ)");
            sb.AppendLine();

            //   Nhặt đồ: x/y | Diệt quái: a/b
            sb.Append("  ");
            sb.AppendLine(objective);
            sb.AppendLine();
        }

        if (activeCount == 0)
        {
            if (hideWhenNoActive)
            {
                group.alpha = 0f;
            }
            else
            {
                group.alpha = 1f;
                text.text = "";
            }
            return;
        }

        group.alpha = 1f;
        text.text = sb.ToString();
    }
}
