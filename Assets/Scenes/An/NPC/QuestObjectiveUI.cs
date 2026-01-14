using UnityEngine;
using TMPro;

public class QuestObjectiveUI : MonoBehaviour
{
    [Header("Quest")]
    public SimpleQuestNPC questNPC;

    [Header("UI")]
    public CanvasGroup group;
    public TextMeshProUGUI text;

    [Header("Behavior")]
    [Tooltip("Ẩn panel khi chưa nhận hoặc đã xong nhiệm vụ")]
    public bool hideWhenNoQuest = true;

    void Reset()
    {
        group = GetComponent<CanvasGroup>();
        text = GetComponentInChildren<TextMeshProUGUI>();
    }

    void Update()
    {
        if (questNPC == null || text == null || group == null)
            return;

        var state = questNPC.state;

        // Khi chưa nhận hoặc đã xong
        if (state == SimpleQuestNPC.QuestState.NotTaken ||
            state == SimpleQuestNPC.QuestState.Finished)
        {
            if (hideWhenNoQuest)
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

        // Khi đang làm hoặc đã đủ để trả nhiệm vụ
        group.alpha = 1f;

        int curItems = questNPC.currentItemCount;
        int reqItems = questNPC.requiredItemCount;
        int curKills = questNPC.currentKillCount;
        int reqKills = questNPC.requiredKillCount;

        string line1 = "Nhiệm vụ:";
        string line2 = "";
        string line3 = "";

        if (reqItems > 0)
        {
            line2 = $"Nhặt đồ: {curItems}/{reqItems}";
        }
        if (reqKills > 0)
        {
            line3 = $"Diệt quái: {curKills}/{reqKills}";
        }

        // Lọc bỏ dòng rỗng
        if (string.IsNullOrEmpty(line2) && string.IsNullOrEmpty(line3))
        {
            text.text = line1;
        }
        else if (string.IsNullOrEmpty(line3))
        {
            text.text = line1 + "\n" + line2;
        }
        else if (string.IsNullOrEmpty(line2))
        {
            text.text = line1 + "\n" + line3;
        }
        else
        {
            text.text = line1 + "\n" + line2 + "\n" + line3;
        }
    }
}
