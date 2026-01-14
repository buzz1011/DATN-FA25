using UnityEngine;

public class QuestEnemyKillReport : MonoBehaviour
{
    [Header("Quest & NPC")]
    [Tooltip("NPC giao nhiệm vụ – kéo SimpleQuestNPC vào đây")]
    public SimpleQuestNPC questNPC;

    [Tooltip("Mỗi enemy này chết sẽ cộng bao nhiêu kill")]
    public int amount = 1;

    [Header("Behavior")]
    [Tooltip("Tự động báo kill khi object này bị Destroy trong lúc đang chơi")]
    public bool autoReportOnDestroy = true;

    [Header("Debug")]
    public bool logOnReport = true;

    bool _reported = false;

    void OnDestroy()
    {
        // Không chạy khi dừng Play trong Editor
        if (!Application.isPlaying) 
            return;

        if (autoReportOnDestroy)
        {
            TryReport();
        }
    }

    /// <summary>
    /// Gọi hàm này từ script enemy khi nó chết (nếu muốn báo chủ động).
    /// </summary>
    public void ReportKilled()
    {
        TryReport();
    }

    void TryReport()
    {
        if (_reported)
            return; // tránh cộng nhiều lần

        _reported = true;

        if (questNPC == null)
        {
            if (logOnReport)
                Debug.LogWarning("[QuestEnemyKillReport] Chưa gán questNPC, không báo kill được.", this);
            return;
        }

        // Chỉ cộng khi quest đang InProgress
        if (questNPC.state != SimpleQuestNPC.QuestState.InProgress)
            return;

        questNPC.ReportEnemyKilled(amount);

        if (logOnReport)
        {
            Debug.Log($"[QuestEnemyKillReport] Báo kill +{amount} cho NPC {questNPC.name}", this);
        }
    }
}
