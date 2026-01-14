using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;   // TextMeshPro & TextMeshProUGUI

[RequireComponent(typeof(Collider2D))]
public class SimpleQuestNPC : MonoBehaviour
{
    [Header("Refs")]
    [Tooltip("Animator của NPC")]
    public Animator animator;

    [Tooltip("Ảnh nút Q hiển thị bên cạnh/ trên đầu NPC khi lại gần (optional)")]
    public Image keyHintImage;

    [Header("Phím điều khiển thoại")]
    [Tooltip("Phím dùng để BẮT ĐẦU nói chuyện")]
    public KeyCode interactKey = KeyCode.Q;

    [Tooltip("Phím dùng để SKIP/Next khi ĐANG thoại")]
    public KeyCode skipKey = KeyCode.Space;

    [Header("Animator")]
    [Tooltip("Tên bool trong Animator dùng để chuyển Idle <-> Talk")]
    public string talkingBoolName = "IsTalking";

    [Tooltip("Thời gian giữ anim nói chuyện trước khi tự tắt")]
    public float talkDuration = 1.0f;

    // === FACING PLAYER ===
    [Header("Facing Player")]
    [Tooltip("Player để NPC nhìn theo. Nếu để trống sẽ tự tìm theo tag 'Player'.")]
    public Transform player;

    [Tooltip("SpriteRenderer của NPC")]
    public SpriteRenderer spriteRenderer;

    [Tooltip("Sprite gốc vẽ quay sang PHẢI? Nếu vẽ sang TRÁI thì bỏ tick.")]
    public bool spriteFacesRight = true;

    bool _facingRight = true;
    bool playerInRange = false;

    // === KHÓA PLAYER KHI ĐANG THOẠI ===
    [Header("Player Lock (auto)")]
    [Tooltip("Nếu tick: khi đang mở panel thoại, Player không di chuyển/nhảy/đánh.")]
    public bool lockPlayerWhileTalking = true;

    [Tooltip("Tên hàm trên Player dùng để khóa điều khiển. Movement.cs dùng SetControlsLocked(bool).")]
    public string lockMethodName = "SetControlsLocked";

    // Không hiện trong Inspector, auto tìm
    GameObject playerObject;

    // === DIALOGUE UI ===
    [Header("Dialogue UI")]
    [Tooltip("Panel thoại (CanvasGroup) – ví dụ Panel_Dialogue ở đáy màn hình")]
    public CanvasGroup dialogueGroup;

    [Tooltip("Text nội dung thoại (TextMeshProUGUI) – ví dụ DialogueText")]
    public TextMeshProUGUI dialogueText;

    [Header("Screen Dim / Backdrop")]
    [Tooltip("CanvasGroup của ảnh mờ che toàn màn hình (DialogueBackdrop)")]
    public CanvasGroup screenDimGroup;

    [Range(0f, 1f)]
    [Tooltip("Độ mờ của ảnh khi bật (0..1)")]
    public float screenDimAlpha = 0.6f;

    [Header("Typewriter")]
    [Tooltip("Số ký tự hiển thị mỗi giây (càng cao càng nhanh)")]
    public float charsPerSecond = 30f;

    // === PORTRAIT & NAME ===
    [Header("Portrait & Name UI")]
    [Tooltip("Tên hiển thị trên hộp thoại. Nếu trống sẽ dùng questTitle hoặc tên NPC.")]
    public string displayName = "ECLIPSE";

    [Tooltip("TextMeshPro để hiện tên (NameText trong panel)")]
    public TextMeshProUGUI nameTextUI;

    [Tooltip("Ảnh hiển thị trong hộp thoại (Portrait Image)")]
    public Image portraitImage;

    [Tooltip("Sprite avatar/bust của NPC")]
    public Sprite portraitSprite;

    // === THOẠI CHO TỪNG TRẠNG THÁI QUEST ===
    [Header("Dialogue Lines Per State")]
    [TextArea(2, 4)]
    public string[] lines_NotTaken;        // Thoại khi CHƯA nhận quest

    [TextArea(2, 4)]
    public string[] lines_InProgress;      // Thoại khi ĐANG làm

    [TextArea(2, 4)]
    public string[] lines_ReadyToTurnIn;   // Thoại khi ĐÃ xong, chờ trả

    [TextArea(2, 4)]
    public string[] lines_Finished;        // Thoại khi đã hoàn thành quest

    // === TRẠNG THÁI NHIỆM VỤ ===
    public enum QuestState
    {
        NotTaken,       // Chưa nhận
        InProgress,     // Đang làm
        ReadyToTurnIn,  // Đã hoàn thành, chờ quay lại trả
        Finished        // Đã trả thưởng xong
    }

    [Header("Quest state (debug)")]
    public QuestState state = QuestState.NotTaken;

    [Header("Quest Meta")]
    [Tooltip("ID nội bộ (nếu sau này bạn muốn lưu / load)")]
    public string questId = "quest_001";

    [Tooltip("Tên hiển thị trên HUD. Nếu để trống sẽ dùng tên GameObject của NPC.")]
    public string questTitle = "Unnamed quest";

    [Tooltip("Đánh dấu đây là nhiệm vụ chính (Main Quest)")]
    public bool isMainQuest = false;

    [Tooltip("Có hiển thị nhiệm vụ này trên HUD góc phải không?")]
    public bool showOnQuestHud = true;

    // === OBJECTIVES: NHẶT ĐỒ / DIỆT QUÁI ===
    [Header("Quest Objectives")]
    [Tooltip("Số món đồ cần nhặt. Đặt 0 nếu không có mục tiêu nhặt đồ.")]
    public int requiredItemCount = 1;

    [Tooltip("Số quái cần diệt. Đặt 0 nếu tạm thời KHÔNG dùng nhiệm vụ diệt quái.")]
    public int requiredKillCount = 0;

    [Tooltip("Đã nhặt được bao nhiêu item (runtime)")]
    public int currentItemCount = 0;

    [Tooltip("Đã diệt được bao nhiêu quái (runtime)")]
    public int currentKillCount = 0;

    [Tooltip("Tự động chuyển sang ReadyToTurnIn khi đủ cả đồ + quái")]
    public bool autoCompleteWhenDone = true;

    // === REWARD ===
    [Header("Reward (demo)")]
    [Tooltip("Số vàng thưởng (demo, bạn tự nối với hệ thống tiền của bạn)")]
    public int rewardGold = 100;

    [Tooltip("Hiệu ứng ánh sáng/ký hiệu khi nhận thưởng (optional)")]
    public GameObject rewardEffect;

    [Tooltip("Vị trí spawn hiệu ứng khi hoàn thành nhiệm vụ. Nếu để trống sẽ dùng vị trí NPC + offset.")]
    public Transform rewardEffectPoint;

    [Tooltip("Offset thêm nếu không dùng rewardEffectPoint (hoặc muốn đẩy cao lên một chút).")]
    public Vector3 rewardEffectOffset = new Vector3(0f, 1f, 0f);

    [Header("Reward Item")]
    [Tooltip("Prefab vật phẩm thưởng khi hoàn thành nhiệm vụ (vd: rương, item nhặt được...)")]
    public GameObject rewardItemPrefab;

    [Tooltip("Số lượng prefab sẽ spawn ra")]
    public int rewardItemCount = 1;

    [Tooltip("Điểm spawn vật phẩm. Nếu để trống sẽ spawn ngay trên đầu NPC.")]
    public Transform rewardDropPoint;

    [Header("Quest Key → Pillar")]
    [Tooltip("Nếu rewardItemPrefab là chìa khóa, gán trụ cần mở vào đây.")]
    public QuestPillar pillarToActivate;

    // ==== Nội bộ cho hội thoại ====
    bool isDialogueOpen = false;
    bool isTyping = false;
    int currentLineIndex = 0;
    string[] currentLines;
    Coroutine typingRoutine;
    QuestState pendingStateAfterDialogue;
    bool pendingReward;

    // =====================================================================

    void Reset()
    {
        // Đảm bảo collider của NPC là trigger
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    void Awake()
    {
        // Tự tìm player theo tag nếu chưa gán
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null)
            {
                player = p.transform;
                playerObject = p;
            }
        }
        else
        {
            playerObject = player.gameObject;
        }

        // Tự lấy SpriteRenderer nếu chưa gán
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        _facingRight = true; // mặc định nhìn sang phải
        ApplyFacing();

        // Đảm bảo word-wrap cho text thoại
        if (dialogueText != null)
        {
            dialogueText.enableWordWrapping = true;
            dialogueText.overflowMode = TextOverflowModes.Overflow;
        }

        // Ẩn panel thoại + màn mờ lúc đầu
        HideDialoguePanelImmediate();
        HideScreenDimImmediate();

        // Ẩn icon nút Q lúc đầu
        if (keyHintImage != null)
        {
            keyHintImage.gameObject.SetActive(false);
        }

        // Cập nhật tên & avatar nếu có
        UpdatePortraitAndNameUI();
    }

    void OnDisable()
    {
        // Nếu NPC bị disable trong lúc đang thoại -> mở khóa Player cho chắc
        LockPlayer(false);
    }

    void Update()
    {
        // Luôn hướng mặt về player
        UpdateFacingToPlayer();

        if (!playerInRange)
            return;

        // Chưa mở thoại → nhấn Q để bắt đầu
        if (!isDialogueOpen)
        {
            if (Input.GetKeyDown(interactKey))
            {
                OnInteractPressed();
            }
        }
        // Đang thoại → nhấn Space để skip/next
        else
        {
            if (Input.GetKeyDown(skipKey))
            {
                OnInteractPressed();
            }
        }
    }

    // ===================== FACING =====================

    void UpdateFacingToPlayer()
    {
        if (player == null) return;

        float dx = player.position.x - transform.position.x;
        const float threshold = 0.05f;

        if (dx > threshold)
        {
            SetFacingRight(true);   // Player ở bên phải
        }
        else if (dx < -threshold)
        {
            SetFacingRight(false);  // Player ở bên trái
        }
    }

    void SetFacingRight(bool faceRight)
    {
        if (_facingRight == faceRight)
            return;

        _facingRight = faceRight;
        ApplyFacing();
    }

    void ApplyFacing()
    {
        if (spriteRenderer == null) return;

        if (spriteFacesRight)
        {
            spriteRenderer.flipX = !_facingRight;
        }
        else
        {
            spriteRenderer.flipX = _facingRight;
        }
    }

    // ===================== LOCK PLAYER (AUTO FIND) =====================

    void LockPlayer(bool locked)
    {
        if (!lockPlayerWhileTalking)
            return;

        // Nếu chưa có reference, thử auto tìm lại
        if (playerObject == null)
        {
            if (player == null)
            {
                GameObject p = GameObject.FindGameObjectWithTag("Player");
                if (p != null)
                {
                    player = p.transform;
                    playerObject = p;
                }
            }
            else
            {
                playerObject = player.gameObject;
            }
        }

        if (playerObject != null && !string.IsNullOrEmpty(lockMethodName))
        {
            // Gửi message SetControlsLocked(bool) nếu Player có hàm đó
            playerObject.SendMessage(lockMethodName, locked, SendMessageOptions.DontRequireReceiver);
        }
        else if (locked)
        {
            Debug.LogWarning("[SimpleQuestNPC] Không tìm thấy Player hoặc hàm lockMethodName, không thể khóa điều khiển.");
        }
    }

    // ===================== INPUT =====================

    void OnInteractPressed()
    {
        // Chưa mở hội thoại → bắt đầu
        if (!isDialogueOpen)
        {
            StartConversationForCurrentState();
            return;
        }

        // Đang mở hội thoại
        if (isTyping)
        {
            // Đang chạy chữ → skip full dòng
            SkipCurrentTyping();
        }
        else
        {
            // Dòng đã hiện xong → chuyển dòng tiếp hoặc kết thúc
            ShowNextLineOrEnd();
        }
    }

    // ===================== HỘI THOẠI THEO STATE =====================

    void StartConversationForCurrentState()
    {
        // Cập nhật đúng tên + avatar mỗi lần bắt đầu thoại
        UpdatePortraitAndNameUI();

        pendingStateAfterDialogue = state;
        pendingReward = false;

        switch (state)
        {
            case QuestState.NotTaken:
                // CHƯA NHẬN QUEST
                currentLines = (lines_NotTaken != null && lines_NotTaken.Length > 0)
                    ? lines_NotTaken
                    : new string[] { "Can you help me with this quest?" };

                // Sau khi nói xong → chuyển sang InProgress
                pendingStateAfterDialogue = QuestState.InProgress;
                break;

            case QuestState.InProgress:
                // ĐÃ NHẬN, ĐANG LÀM QUEST
                currentLines = (lines_InProgress != null && lines_InProgress.Length > 0)
                    ? lines_InProgress
                    : new string[] { "You haven't completed the quest yet." };
                break;

            case QuestState.ReadyToTurnIn:
                // ĐÃ HOÀN THÀNH, CHỜ TRẢ QUEST
                currentLines = (lines_ReadyToTurnIn != null && lines_ReadyToTurnIn.Length > 0)
                    ? lines_ReadyToTurnIn
                    : new string[] { "Well done! Here is your reward." };

                pendingStateAfterDialogue = QuestState.Finished;
                pendingReward = true;
                break;

            case QuestState.Finished:
                // QUEST ĐÃ HOÀN THÀNH HẲN
                currentLines = (lines_Finished != null && lines_Finished.Length > 0)
                    ? lines_Finished
                    : new string[] { "Thank you. This quest is already finished." };
                break;
        }

        if (currentLines == null || currentLines.Length == 0)
            return;

        isDialogueOpen = true;
        currentLineIndex = 0;

        // Khóa Player khi bắt đầu hội thoại
        LockPlayer(true);

        ShowDialoguePanel();
        ShowScreenDim();
        StartTalkAnimation();
        StartTypingCurrentLine();
    }

    // ===================== TYPEWRITER =====================

    void StartTypingCurrentLine()
    {
        if (dialogueText == null || currentLines == null) return;

        if (typingRoutine != null)
            StopCoroutine(typingRoutine);

        string line = currentLines[currentLineIndex];
        typingRoutine = StartCoroutine(Co_TypeLine(line));
    }

    IEnumerator Co_TypeLine(string line)
    {
        isTyping = true;
        dialogueText.text = "";

        if (charsPerSecond <= 0f) charsPerSecond = 30f;
        float delay = 1f / charsPerSecond;

        foreach (char c in line)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(delay);

            // Nếu bị skip giữa chừng
            if (!isTyping)
            {
                dialogueText.text = line;
                yield break;
            }
        }

        isTyping = false;
    }

    void SkipCurrentTyping()
    {
        if (!isTyping || currentLines == null) return;

        isTyping = false;

        if (typingRoutine != null)
            StopCoroutine(typingRoutine);

        dialogueText.text = currentLines[currentLineIndex];
    }

    void ShowNextLineOrEnd()
    {
        if (currentLines == null) return;

        currentLineIndex++;

        if (currentLineIndex < currentLines.Length)
        {
            StartTypingCurrentLine();
            StartTalkAnimation(); // nhá lại anim nói chuyện cho vui
        }
        else
        {
            EndConversation();
        }
    }

    void EndConversation()
    {
        isDialogueOpen = false;

        // Tắt hộp thoại & anim
        HideDialoguePanel();
        HideScreenDim();
        StopTalkAnimation();

        // Mở khóa Player khi kết thúc hội thoại
        LockPlayer(false);

        // Áp trạng thái mới (nếu có)
        if (pendingStateAfterDialogue != state)
        {
            state = pendingStateAfterDialogue;
        }

        // Thưởng nếu cần
        if (pendingReward)
        {
            GiveReward();
            pendingReward = false;
        }
    }

    // ===================== ANIM TALK =====================

    void StartTalkAnimation()
    {
        if (animator != null && !string.IsNullOrEmpty(talkingBoolName))
        {
            animator.SetBool(talkingBoolName, true);
            CancelInvoke(nameof(StopTalkAnimation));
            Invoke(nameof(StopTalkAnimation), talkDuration);
        }
    }

    void StopTalkAnimation()
    {
        if (animator != null && !string.IsNullOrEmpty(talkingBoolName))
        {
            animator.SetBool(talkingBoolName, false);
        }
    }

    // ===================== DIALOGUE PANEL & BACKDROP =====================

    void ShowDialoguePanel()
    {
        if (dialogueGroup == null) return;

        dialogueGroup.alpha = 1f;
        dialogueGroup.interactable = false;
        dialogueGroup.blocksRaycasts = false;
    }

    void HideDialoguePanel()
    {
        if (dialogueGroup == null) return;

        dialogueGroup.alpha = 0f;
        dialogueGroup.interactable = false;
        dialogueGroup.blocksRaycasts = false;
    }

    void HideDialoguePanelImmediate()
    {
        if (dialogueGroup == null) return;

        dialogueGroup.alpha = 0f;
        dialogueGroup.interactable = false;
        dialogueGroup.blocksRaycasts = false;
        if (typingRoutine != null)
            StopCoroutine(typingRoutine);
        isTyping = false;
        isDialogueOpen = false;
    }

    void ShowScreenDim()
    {
        if (screenDimGroup == null) return;

        screenDimGroup.alpha = screenDimAlpha;
        screenDimGroup.interactable = false;
        screenDimGroup.blocksRaycasts = false;
    }

    void HideScreenDim()
    {
        if (screenDimGroup == null) return;

        screenDimGroup.alpha = 0f;
        screenDimGroup.interactable = false;
        screenDimGroup.blocksRaycasts = false;
    }

    void HideScreenDimImmediate()
    {
        if (screenDimGroup == null) return;

        screenDimGroup.alpha = 0f;
        screenDimGroup.interactable = false;
        screenDimGroup.blocksRaycasts = false;
    }

    // ===================== OBJECTIVE LOGIC =====================

    public bool IsObjectiveComplete()
    {
        bool itemOK = (requiredItemCount <= 0) || (currentItemCount >= requiredItemCount);
        bool killOK = (requiredKillCount <= 0) || (currentKillCount >= requiredKillCount);
        return itemOK && killOK;
    }

    public void ReportItemCollected(int amount = 1)
    {
        if (state != QuestState.InProgress)
            return;

        currentItemCount += amount;
        if (currentItemCount > requiredItemCount)
            currentItemCount = requiredItemCount;

        if (autoCompleteWhenDone && IsObjectiveComplete())
        {
            SetReadyToTurnIn();
        }
    }

    public void ReportEnemyKilled(int amount = 1)
    {
        if (state != QuestState.InProgress)
            return;

        currentKillCount += amount;
        if (currentKillCount > requiredKillCount)
            currentKillCount = requiredKillCount;

        if (autoCompleteWhenDone && IsObjectiveComplete())
        {
            SetReadyToTurnIn();
        }
    }

    void SetReadyToTurnIn()
    {
        if (state == QuestState.InProgress)
        {
            state = QuestState.ReadyToTurnIn;
        }
    }

    // Dùng khi bạn muốn force cho phép trả nhiệm vụ bằng code ngoài
    public void MarkQuestReadyToTurnIn()
    {
        SetReadyToTurnIn();
    }

    // ===================== REWARD =====================

    void GiveReward()
    {
        Debug.Log($"[NPC] Reward {rewardGold} gold (demo).");

        // Hiệu ứng ánh sáng / flash
        if (rewardEffect != null)
        {
            Vector3 fxPos;

            // Ưu tiên dùng Transform chỉ định
            if (rewardEffectPoint != null)
            {
                fxPos = rewardEffectPoint.position;
            }
            else
            {
                // Nếu không có, dùng vị trí NPC + offset
                fxPos = transform.position + rewardEffectOffset;
            }

            Instantiate(rewardEffect, fxPos, Quaternion.identity);
        }

        // Spawn prefab vật phẩm thưởng
        if (rewardItemPrefab != null && rewardItemCount > 0)
        {
            // Điểm gốc để drop
            Vector3 origin;
            if (rewardDropPoint != null)
                origin = rewardDropPoint.position;
            else
                origin = transform.position + Vector3.up * 0.8f;

            // Nếu có nhiều item, cho nó tỏa nhẹ ra 2 bên cho đẹp
            for (int i = 0; i < rewardItemCount; i++)
            {
                float spread = 0.3f;
                float offsetX = (i - (rewardItemCount - 1) / 2f) * spread;
                Vector3 spawnPos = origin + new Vector3(offsetX, 0f, 0f);

                GameObject item = Instantiate(rewardItemPrefab, spawnPos, Quaternion.identity);

                // Nếu prefab này có QuestKeyPickup, gán luôn trụ cần mở
                var key = item.GetComponent<QuestKeyPickup>();
                if (key != null && pillarToActivate != null)
                {
                    key.pillarToActivate = pillarToActivate;
                }
            }
        }
    }

    // ===================== HUD HỖ TRỢ (cho MultiQuestHUD, nếu dùng) =====================

    public bool IsActiveForHud()
    {
        if (!showOnQuestHud)
            return false;

        return state == QuestState.InProgress || state == QuestState.ReadyToTurnIn;
    }

    public string GetObjectiveSummary()
    {
        string line = "";

        if (requiredItemCount > 0)
        {
            line += $"Collect items: {currentItemCount}/{requiredItemCount}";
        }

        if (requiredKillCount > 0)
        {
            if (!string.IsNullOrEmpty(line)) line += " | ";
            line += $"Defeat enemies: {currentKillCount}/{requiredKillCount}";
        }

        if (string.IsNullOrEmpty(line))
        {
            line = "No objectives.";
        }

        return line;
    }

    // ===================== PORTRAIT & NAME =====================

    void UpdatePortraitAndNameUI()
    {
        // Tên hiển thị
        string nameToShow = displayName;
        if (string.IsNullOrEmpty(nameToShow))
        {
            if (!string.IsNullOrEmpty(questTitle))
                nameToShow = questTitle;
            else
                nameToShow = gameObject.name;
        }

        if (nameTextUI != null)
        {
            nameTextUI.text = nameToShow.ToUpper();
        }

        // Ảnh avatar
        if (portraitImage != null && portraitSprite != null)
        {
            portraitImage.sprite = portraitSprite;
            portraitImage.enabled = true;
        }
        else if (portraitImage != null)
        {
            portraitImage.enabled = false;
        }
    }

    // ===================== TRIGGER VÙNG TƯƠNG TÁC =====================

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            Debug.Log("Player entered NPC talk range.");

            // Lại gần NPC -> hiện icon nút Q
            if (keyHintImage != null)
            {
                keyHintImage.gameObject.SetActive(true);
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            Debug.Log("Player left NPC talk range.");

            HideDialoguePanelImmediate();
            HideScreenDimImmediate();
            StopTalkAnimation();

            // Cho chắc chắn: mở khóa Player nếu đang thoại mà chạy ra ngoài
            LockPlayer(false);

            // Ra xa thì ẩn icon nút Q
            if (keyHintImage != null)
            {
                keyHintImage.gameObject.SetActive(false);
            }
        }
    }
}
