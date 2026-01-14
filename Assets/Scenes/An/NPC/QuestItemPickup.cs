using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class QuestItemPickup : MonoBehaviour
{
    [Header("Quest & NPC")]
    [Tooltip("NPC giao nhiệm vụ – kéo SimpleQuestNPC vào đây")]
    public SimpleQuestNPC questNPC;

    [Header("Player detect")]
    public string playerTag = "Player";

    [Header("Effect / Feedback")]
    public GameObject pickupEffect;          // VFX khi nhặt (optional)
    public AudioSource pickupSfx;            // AudioSource phát âm thanh khi nhặt (optional)

    [Header("Only when quest in progress?")]
    [Tooltip("Chỉ cho nhặt khi quest đang ở trạng thái InProgress")]
    public bool requireQuestInProgress = true;

    [Tooltip("Mỗi lần nhặt cộng bao nhiêu vào số item")]
    public int amount = 1;

    bool picked = false;

    void Reset()
    {
        // Đảm bảo collider là trigger
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (picked) return;

        if (!other.CompareTag(playerTag))
            return;

        if (questNPC != null && requireQuestInProgress)
        {
            if (questNPC.state != SimpleQuestNPC.QuestState.InProgress)
            {
                Debug.Log("Player chạm item nhưng quest chưa ở trạng thái InProgress.");
                return;
            }
        }

        Pick();
    }

    void Pick()
    {
        picked = true;

        Debug.Log("[QuestItem] Player đã nhặt item nhiệm vụ.");

        // Báo về NPC là đã nhặt item
        if (questNPC != null)
        {
            questNPC.ReportItemCollected(amount);
        }

        // VFX
        if (pickupEffect != null)
        {
            Instantiate(pickupEffect, transform.position, Quaternion.identity);
        }

        // SFX
        if (pickupSfx != null)
        {
            pickupSfx.Play();
        }

        // Ẩn hoặc huỷ item
        gameObject.SetActive(false);
        // hoặc Destroy(gameObject);
    }
}
