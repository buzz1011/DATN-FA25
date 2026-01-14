using UnityEngine;
using UnityEngine.SceneManagement; // Bắt buộc có để xử lý chuyển cảnh
using System.Collections.Generic;

public class PlayerStatsSystem : MonoBehaviour
{
    public enum StatType { Health, Attack, Mana, Cooldown, ManaOnHit }

    [System.Serializable]
    public class StatData
    {
        public string statName;
        public StatType type;
        public int currentLevel = 1;
        public int maxLevel = 10;
        public int baseCost = 100;
        public float valuePerLevel = 1f;
        public float baseValueStart = 10f;
    }

    [Header("Cấu hình Chỉ số")]
    public StatData[] stats;

    // KẾT NỐI VỚI CÁC SCRIPT KHÁC
    private PlayerHealth pHealth;
    private PlayerAttack pAttack;
    private PlayerMana pMana;

    // --- BIẾN TẠM ---
    private float loadedCurrentHealth = -1;
    private float loadedCurrentMana = -1;

    // --- BIẾN VỊ TRÍ START ---
    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position; // Lưu vị trí gốc ban đầu

        pHealth = GetComponent<PlayerHealth>();
        pAttack = GetComponent<PlayerAttack>();
        pMana = GetComponent<PlayerMana>();

        // 1. Load dữ liệu
        if (GlobalGameManager.Instance != null)
        {
            LoadFromGlobalData(GlobalGameManager.Instance.dataToSave);

            // 2. LOGIC CHECKPOINT KHI VỪA VÀO GAME
            var data = GlobalGameManager.Instance.dataToSave;

            // Nếu có Checkpoint VÀ đang ở đúng Scene đã lưu -> Dịch chuyển tới Checkpoint
            if (data.hasCheckpoint && data.sceneName == SceneManager.GetActiveScene().name)
            {
                transform.position = new Vector3(data.pX, data.pY, data.pZ);
            }
        }

        // 3. Áp dụng chỉ số
        RefreshAllStats();
    }

    // ========================================================
    // NÂNG CẤP
    // ========================================================
    public void UpgradeStat(int index)
    {
        if (index < 0 || index >= stats.Length) return;
        StatData s = stats[index];

        if (s.currentLevel < s.maxLevel)
        {
            // GIỮ MÁU/MANA HIỆN TẠI (để không bị Reset full khi Refresh)
            if (pHealth) loadedCurrentHealth = pHealth.currentHealth;
            if (pMana) loadedCurrentMana = pMana.currentMana;

            s.currentLevel++;
            RefreshAllStats();
        }
    }

    public int GetUpgradeCost(int index)
    {
        if (index < 0 || index >= stats.Length) return 9999;
        StatData s = stats[index];
        return (s.currentLevel >= s.maxLevel) ? 0 : s.baseCost * s.currentLevel;
    }

    // --- HÀM TÍNH TOÁN CHỈ SỐ ---
    public float CalculateStatValue(int index, int level)
    {
        if (index < 0 || index >= stats.Length) return 0;
        StatData s = stats[index];
        return s.baseValueStart + ((level - 1) * s.valuePerLevel);
    }

    void RefreshAllStats()
    {
        foreach (var s in stats)
        {
            float val = CalculateStatValue(System.Array.IndexOf(stats, s), s.currentLevel);
            switch (s.type)
            {
                case StatType.Health:
                    if (pHealth)
                    {
                        pHealth.maxHealth = val;

                        // SỬA: >= 0 để giữ cả trường hợp máu thấp hoặc bằng 0
                        if (loadedCurrentHealth >= 0)
                        {
                            pHealth.currentHealth = Mathf.Clamp(loadedCurrentHealth, 0, pHealth.maxHealth);
                            if (pHealth.healthSlider) pHealth.healthSlider.value = pHealth.currentHealth;
                        }
                        else
                        {
                            pHealth.ResetHealth();
                        }
                    }
                    break;

                case StatType.Mana:
                    if (pMana)
                    {
                        pMana.maxMana = val;

                        // SỬA: >= 0 để giữ cả trường hợp mana thấp hoặc bằng 0
                        if (loadedCurrentMana >= 0)
                            pMana.currentMana = Mathf.Clamp(loadedCurrentMana, 0, pMana.maxMana);
                        else
                            pMana.ResetMana();
                    }
                    break;

                case StatType.Attack:
                    if (pAttack) pAttack.attackDamage = Mathf.RoundToInt(val);
                    break;

                case StatType.ManaOnHit:
                    if (pAttack) pAttack.manaGainPerHit = val;
                    break;

                case StatType.Cooldown:
                    // Giữ nguyên: chưa áp vào script nào
                    break;
            }
        }
    }

    // ========================================================
    // PHẦN CHECKPOINT (LƯU & HỒI SINH)
    // ========================================================

    public List<int> GetStatLevels()
    {
        List<int> levels = new List<int>();
        foreach (var s in stats) levels.Add(s.currentLevel);
        return levels;
    }

    // --- HÀM 1: LƯU CHECKPOINT (GỌI TỪ CỘT MỐC) ---
    public void SaveCheckpoint(Vector3 position)
    {
        if (GlobalGameManager.Instance != null)
        {
            var data = GlobalGameManager.Instance.dataToSave;

            data.hasCheckpoint = true;
            data.pX = position.x;
            data.pY = position.y;
            data.pZ = position.z;
            data.sceneName = SceneManager.GetActiveScene().name; // Lưu tên màn hiện tại

            data.statLevels = GetStatLevels(); // Lưu luôn level stats cho chắc

            GlobalGameManager.Instance.SaveGame();
            Debug.Log($"Đã lưu Checkpoint tại {data.sceneName}: {position}");
        }
    }

    // --- HÀM 2: HỒI SINH (GỌI KHI CHẾT) ---
    public void RespawnAtCheckpoint()
    {
        if (GlobalGameManager.Instance != null && GlobalGameManager.Instance.dataToSave.hasCheckpoint)
        {
            string savedScene = GlobalGameManager.Instance.dataToSave.sceneName;
            string currentScene = SceneManager.GetActiveScene().name;

            if (savedScene == currentScene)
            {
                // Cùng màn -> Dịch chuyển luôn
                float x = GlobalGameManager.Instance.dataToSave.pX;
                float y = GlobalGameManager.Instance.dataToSave.pY;
                float z = GlobalGameManager.Instance.dataToSave.pZ;
                transform.position = new Vector3(x, y, z);

                RestoreFullStatus();
            }
            else
            {
                // Khác màn -> Load lại màn đã lưu
                // (Sau khi load xong, hàm Start() sẽ tự chạy và dịch chuyển player)
                Debug.Log("Checkpoint ở màn khác. Đang load scene: " + savedScene);
                SceneManager.LoadScene(savedScene);
            }
        }
        else
        {
            // Không có Checkpoint -> Về vị trí Start
            transform.position = startPosition;
            RestoreFullStatus();
        }
    }

    void RestoreFullStatus()
    {
        if (pHealth) pHealth.ResetHealth();
        if (pMana) pMana.ResetMana();

        loadedCurrentHealth = -1;
        loadedCurrentMana = -1;

        RefreshAllStats();
    }

    public void LoadFromGlobalData(GameData data)
    {
        if (data.statLevels != null && data.statLevels.Count > 0)
        {
            for (int i = 0; i < stats.Length; i++)
            {
                if (i < data.statLevels.Count) stats[i].currentLevel = data.statLevels[i];
            }
        }

        loadedCurrentHealth = data.savedCurrentHealth;
        loadedCurrentMana = data.savedCurrentMana;
    }

    public void ReloadFromGlobalAndApply()
    {
        if (GlobalGameManager.Instance == null) return;

        LoadFromGlobalData(GlobalGameManager.Instance.dataToSave);
        RefreshAllStats(); // áp maxHP/dame/mana... theo statLevels đã lưu
    }
}
