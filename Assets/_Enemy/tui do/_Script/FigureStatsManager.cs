using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class FigureStatsManager : MonoBehaviour
{
    [SerializeField] private List<FigureStatSlotUI> statSlots;
    private int currentIndex = 0;

    // Cho phép kéo thả trực tiếp từ Inspector để đỡ tốn công tìm kiếm
    [Header("Dependencies (Auto-find if null)")]
    [SerializeField] private PlayerStatsSystem playerStats;
    [SerializeField] private UIEquipmentManager equipmentManager;

    [Header("Audio (Optional)")]
    public AudioClip upgradeSound;
    public AudioClip errorSound;
    [SerializeField] private AudioSource uiAudioSource;

    [Header("UI Thông Tin")]
    public TextMeshProUGUI previewInfoText;
    public TextMeshProUGUI currentCoinText;

    private float displayedCoin = 0f;
    private float targetCoin = 0f;
    private int _lastDisplayInt = -1; // Cache để tránh update text liên tục

    // ===== NEW: Select Scale + Shake =====
    [Header("Select Scale FX")]
    [SerializeField] private float selectedScale = 1.08f;
    [SerializeField] private float scaleDuration = 0.08f;

    [Header("Not Enough Coin FX")]
    [SerializeField] private float shakeDuration = 0.18f;
    [SerializeField] private float shakeStrength = 10f;
    [SerializeField] private float flashDuration = 0.18f;

    // cache transform base
    private readonly Dictionary<RectTransform, Vector3> baseScales = new();
    private readonly Dictionary<RectTransform, Vector2> baseAnchors = new();
    private readonly Dictionary<RectTransform, Coroutine> scaleRoutines = new();
    private readonly Dictionary<RectTransform, Coroutine> shakeRoutines = new();

    private Coroutine coinFlashRoutine;
    private Coroutine previewFlashRoutine;

    // currency sync
    private float lastKnownCurrency = -999999f;
    private float _timeSinceLastSearch = 0f; // Dùng để giảm tần suất tìm kiếm component

    private void Awake()
    {
        if (uiAudioSource == null) TryGetComponent(out uiAudioSource);
    }

    private void Start()
    {
        EnsureRefs(true); // Tìm ngay lập tức khi bắt đầu

        for (int i = 0; i < statSlots.Count; i++)
        {
            if (statSlots[i] != null)
            {
                statSlots[i].statIndex = i;
                statSlots[i].Initialize(this);
                CacheBaseTransform(statSlots[i]);
            }
        }

        RefreshAllSlots();
        ForceSyncCoinImmediate();

        if (statSlots.Count > 0) OnSlotClicked(statSlots[0]);
    }

    private void Update()
    {
        float dt = Time.unscaledDeltaTime; // Cache time

        // 0) Optimize EnsureRefs: Không tìm kiếm mỗi frame nếu bị null
        if (playerStats == null || equipmentManager == null)
        {
            _timeSinceLastSearch += dt;
            if (_timeSinceLastSearch > 1.0f) // Chỉ tìm lại mỗi 1 giây
            {
                EnsureRefs(false);
                _timeSinceLastSearch = 0f;
            }
        }

        // Cập nhật target coin từ manager thực tế
        if (equipmentManager != null)
        {
            float latest = equipmentManager.GetCurrentCurrency();
            if (!Mathf.Approximately(latest, lastKnownCurrency))
            {
                lastKnownCurrency = latest;
                targetCoin = latest;
            }
        }

        // 1) Chạy số coin (Logic không đổi)
        if (Mathf.Abs(displayedCoin - targetCoin) > 0.5f)
        {
            float speed = Mathf.Max(50f, Mathf.Abs(targetCoin - displayedCoin) * 5f);
            displayedCoin = Mathf.MoveTowards(displayedCoin, targetCoin, speed * dt);
            UpdateCoinTextUI();
        }
        else if (displayedCoin != targetCoin)
        {
            displayedCoin = targetCoin;
            UpdateCoinTextUI();
        }

        // 2) Điều hướng slot & 3) Nâng cấp
        if (statSlots.Count > 0)
        {
            HandleInput();
        }
    }

    // Tách logic Input ra cho gọn Update
    private void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            currentIndex = (currentIndex + 1) % statSlots.Count;
            OnSlotClicked(statSlots[currentIndex]);
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            currentIndex--;
            if (currentIndex < 0) currentIndex = statSlots.Count - 1;
            OnSlotClicked(statSlots[currentIndex]);
        }

        if (Input.GetKeyDown(KeyCode.J) || Input.GetKeyDown(KeyCode.Return))
        {
            TryUpgrade();
        }
    }

    // TỐI ƯU: Chỉ cập nhật Text khi số nguyên thay đổi để giảm rác bộ nhớ (GC)
    void UpdateCoinTextUI()
    {
        if (currentCoinText == null) return;

        int displayInt = Mathf.RoundToInt(displayedCoin);
        
        // Nếu số hiển thị chưa đổi thì không cần set text lại (tiết kiệm hiệu năng cực nhiều)
        if (displayInt != _lastDisplayInt) 
        {
            _lastDisplayInt = displayInt;
            currentCoinText.text = $"Coin: <color=yellow>{displayInt}</color>";
        }
    }

    private void EnsureRefs(bool force)
    {
        // Chỉ tìm nếu biến đang null
        if (playerStats == null)
            playerStats = FindFirstObjectByType<PlayerStatsSystem>(FindObjectsInactive.Include);

        if (equipmentManager == null)
            equipmentManager = FindFirstObjectByType<UIEquipmentManager>(FindObjectsInactive.Include);
    }

    private void OnEnable()
    {
        EnsureRefs(true); 
        ForceSyncCoinImmediate();
        RefreshAllSlots();

        if (statSlots != null && statSlots.Count > 0)
        {
            currentIndex = Mathf.Clamp(currentIndex, 0, statSlots.Count - 1);
            OnSlotClicked(statSlots[currentIndex]);
        }
    }

    private void ForceSyncCoinImmediate()
    {
        if (equipmentManager != null)
        {
            float cur = equipmentManager.GetCurrentCurrency();
            lastKnownCurrency = cur;
            targetCoin = cur;
            displayedCoin = cur;
            _lastDisplayInt = -1; // Reset cache để đảm bảo text cập nhật
            UpdateCoinTextUI();
        }
    }

    // ===== Public Methods giữ nguyên =====
    public void AddCoinUI(float delta)
    {
        targetCoin += delta;
    }

    public void SetCoinUI(float value, bool immediate = false)
    {
        targetCoin = value;
        if (immediate)
        {
            displayedCoin = targetCoin;
            _lastDisplayInt = -1;
            UpdateCoinTextUI();
        }
    }

    public void OnSlotClicked(FigureStatSlotUI slot)
    {
        currentIndex = statSlots.IndexOf(slot);

        foreach (var s in statSlots)
        {
            if (s == null) continue;
            s.Deselect();
            AnimateSlotScale(s, 1f);
        }

        if (slot)
        {
            slot.Select();
            AnimateSlotScale(slot, selectedScale);
        }

        UpdatePreviewText(currentIndex);
    }

    void TryUpgrade()
    {
        // Kiểm tra null an toàn hơn
        if (playerStats == null || equipmentManager == null) 
        {
            EnsureRefs(true); // Cố gắng tìm lại lần cuối trước khi báo lỗi
            if (playerStats == null || equipmentManager == null) return;
        }

        FigureStatSlotUI uiSlot = statSlots[currentIndex];
        int cost = playerStats.GetUpgradeCost(currentIndex);
        var statData = playerStats.stats[currentIndex];

        // Check Max Level
        if (cost == 0 && statData.currentLevel >= statData.maxLevel)
        {
            HandleUpgradeFail(uiSlot);
            return;
        }

        if (equipmentManager.SpendCurrency(cost))
        {
            // Success Logic
            playerStats.UpgradeStat(currentIndex);
            uiSlot.PlaySuccessAnim();
            PlayUI(upgradeSound);

            RefreshAllSlots();
            UpdatePreviewText(currentIndex);

            // Sync coin
            float cur = equipmentManager.GetCurrentCurrency();
            lastKnownCurrency = cur;
            targetCoin = cur;

            if (GlobalGameManager.Instance != null)
                GlobalGameManager.Instance.SaveGame();
        }
        else
        {
            // Fail Logic (Not enough money)
            Debug.Log("Không đủ tiền!");
            HandleUpgradeFail(uiSlot);
        }
    }

    private void HandleUpgradeFail(FigureStatSlotUI uiSlot)
    {
        uiSlot.PlayFailAnim();
        PlayUI(errorSound);
        ShakeSlot(uiSlot);
        FlashCoinAndPreview();
    }

    void UpdatePreviewText(int index)
    {
        if (previewInfoText == null || playerStats == null) return;
        if (index < 0 || index >= playerStats.stats.Length) return;

        var stat = playerStats.stats[index];
        int curLvl = stat.currentLevel;
        float curVal = playerStats.CalculateStatValue(index, curLvl);
        
        if (curLvl >= stat.maxLevel)
        {
            previewInfoText.text = $"{stat.statName}: MAX ({curVal})";
            previewInfoText.color = Color.yellow;
        }
        else
        {
            float nextVal = playerStats.CalculateStatValue(index, curLvl + 1);
            float diff = stat.valuePerLevel; // Lưu ý: logic này giả định tăng tuyến tính
            previewInfoText.text = $"{stat.statName}: {curVal} -> <color=green>{nextVal} (+{diff})</color>";
            previewInfoText.color = Color.white;
        }
    }

    void RefreshAllSlots()
    {
        if (playerStats == null) return;
        foreach (var slot in statSlots)
        {
            if (slot != null) slot.UpdateUI(playerStats);
        }
    }

    // =========================
    // FX Helpers (Optimized Dictionary Access)
    // =========================

    private void CacheBaseTransform(FigureStatSlotUI slot)
    {
        if (slot == null) return;
        var rt = slot.GetComponent<RectTransform>(); 
        if (rt == null) return;

        // Chỉ add nếu chưa có (Dùng TryGetValue nhanh hơn ContainsKey + Indexer)
        if (!baseScales.ContainsKey(rt)) 
        {
            baseScales[rt] = rt.localScale;
            baseAnchors[rt] = rt.anchoredPosition;
        }
    }

    private void AnimateSlotScale(FigureStatSlotUI slot, float scaleMul)
    {
        if (slot == null) return;
        var rt = slot.GetComponent<RectTransform>();
        if (rt == null) return;

        CacheBaseTransform(slot); // Ensure cached

        if (scaleRoutines.TryGetValue(rt, out var oldRoutine) && oldRoutine != null)
            StopCoroutine(oldRoutine);

        scaleRoutines[rt] = StartCoroutine(ScaleRoutine(rt, scaleMul));
    }

    private IEnumerator ScaleRoutine(RectTransform rt, float scaleMul)
    {
        if (!baseScales.TryGetValue(rt, out var baseScale)) baseScale = rt.localScale;

        Vector3 startScale = rt.localScale;
        Vector3 endScale = baseScale * scaleMul;
        
        float t = 0f;
        // Tránh chia cho 0
        float dur = scaleDuration > 0.01f ? scaleDuration : 0.01f; 

        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / dur;
            rt.localScale = Vector3.LerpUnclamped(startScale, endScale, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }

        rt.localScale = endScale;
    }

    private void ShakeSlot(FigureStatSlotUI slot)
    {
        if (slot == null) return;
        var rt = slot.GetComponent<RectTransform>();
        if (rt == null) return;

        CacheBaseTransform(slot);

        if (shakeRoutines.TryGetValue(rt, out var oldRoutine) && oldRoutine != null)
            StopCoroutine(oldRoutine);

        shakeRoutines[rt] = StartCoroutine(ShakeRoutine(rt));
    }

    private IEnumerator ShakeRoutine(RectTransform rt)
    {
        if (!baseAnchors.TryGetValue(rt, out var basePos)) basePos = rt.anchoredPosition;

        float time = 0f;
        float dur = Mathf.Max(0.01f, shakeDuration);

        while (time < dur)
        {
            time += Time.unscaledDeltaTime;
            float damper = 1f - Mathf.Clamp01(time / dur);
            
            // Random mỗi frame tạo độ rung
            float x = (Random.value * 2f - 1f) * shakeStrength * damper;
            float y = (Random.value * 2f - 1f) * (shakeStrength * 0.5f) * damper;

            rt.anchoredPosition = basePos + new Vector2(x, y);
            yield return null;
        }

        rt.anchoredPosition = basePos;
    }

    private void FlashCoinAndPreview()
    {
        if (currentCoinText != null)
        {
            if (coinFlashRoutine != null) StopCoroutine(coinFlashRoutine);
            coinFlashRoutine = StartCoroutine(FlashTMPColor(currentCoinText, Color.red));
        }

        if (previewInfoText != null)
        {
            if (previewFlashRoutine != null) StopCoroutine(previewFlashRoutine);
            previewFlashRoutine = StartCoroutine(FlashTMPColor(previewInfoText, new Color(1f, 0.35f, 0.35f)));
        }
    }

    private IEnumerator FlashTMPColor(TextMeshProUGUI tmp, Color flashColor)
    {
        Color original = tmp.color;
        float dur = Mathf.Max(0.01f, flashDuration);
        float halfDur = dur * 0.5f;

        // Flash In
        for (float t = 0; t < 1f; t += Time.unscaledDeltaTime / halfDur)
        {
            tmp.color = Color.Lerp(original, flashColor, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
        
        // Flash Out
        for (float t = 0; t < 1f; t += Time.unscaledDeltaTime / halfDur)
        {
            tmp.color = Color.Lerp(flashColor, original, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }

        tmp.color = original;
    }

    private void PlayUI(AudioClip clip)
    {
        if (clip == null) return;
        if (uiAudioSource != null && uiAudioSource.isActiveAndEnabled)
        {
            uiAudioSource.PlayOneShot(clip);
        }
        else
        {
            AudioSource.PlayClipAtPoint(clip, Camera.main ? Camera.main.transform.position : Vector3.zero);
        }
    }
}