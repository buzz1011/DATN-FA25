using UnityEngine;
using System.IO;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

public class GlobalGameManager : MonoBehaviour
{
    public static GlobalGameManager Instance;

    [Header("Start Scene")]
    public string firstSceneName = "Menu";

    private string savePath;
    private bool suppressAutoSave = false;

    // Biến lưu dữ liệu
    public GameData dataToSave = new GameData();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            savePath = Path.Combine(Application.persistentDataPath, "playerdata.json");
            LoadGame();

            // NEW: Lắng nghe load scene để APPLY dữ liệu mỗi khi đổi scene
            SceneManager.sceneLoaded += OnSceneLoaded_ApplySavedData;

            // NEW: Apply một lần sau khi Awake (để scene hiện tại cũng nhận dữ liệu)
            StartCoroutine(ApplyAfterOneFrame());
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // --- MỚI THÊM: Lắng nghe phím F12 ---
    void Update()
    {
        // Khi ấn F12
        if (Input.GetKeyDown(KeyCode.F12))
        {
            Debug.LogWarning("F12 Pressed: Deleting Save Data and Resetting Game...");
            ResetAndStartNewGame();
        }
    }
    // ------------------------------------

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded_ApplySavedData;
        }
    }

    private IEnumerator ApplyAfterOneFrame()
    {
        yield return null;
        ApplyLoadedDataToScene();
    }

    public void SaveCheckpointData(Vector3 pos, string sceneName)
    {
        dataToSave.pX = pos.x;
        dataToSave.pY = pos.y;
        dataToSave.pZ = pos.z;
        dataToSave.sceneName = sceneName;
        dataToSave.hasCheckpoint = true;

        SaveGame();
    }

    public void SaveGame()
    {
        // Nếu đang trong quá trình Reset thì không cho lưu đè
        if (suppressAutoSave) return; 

        if (string.IsNullOrEmpty(savePath))
            savePath = Path.Combine(Application.persistentDataPath, "playerdata.json");

        UIEquipmentManager equipment = FindAnyObjectByType<UIEquipmentManager>();
        if (equipment != null)
        {
            dataToSave.currentCoin = equipment.GetCurrentCurrency();
            var currentSlots = equipment.GetSlotStates();
            dataToSave.slotsUnlocked = MergeSlots(dataToSave.slotsUnlocked, currentSlots);
        }

        PlayerStatsSystem stats = FindAnyObjectByType<PlayerStatsSystem>();
        if (stats != null)
        {
            dataToSave.statLevels = stats.GetStatLevels();
        }

        PlayerHealth pHealth = FindAnyObjectByType<PlayerHealth>();
        if (pHealth != null) dataToSave.savedCurrentHealth = pHealth.currentHealth;

        PlayerMana pMana = FindAnyObjectByType<PlayerMana>();
        if (pMana != null) dataToSave.savedCurrentMana = pMana.currentMana;

        string json = JsonUtility.ToJson(dataToSave, true);
        File.WriteAllText(savePath, json);
        Debug.Log("Game Saved! Checkpoint: " + dataToSave.hasCheckpoint);
    }

    public void SaveGameNextFrame()
    {
        StartCoroutine(SaveNextFrameRoutine());
    }

    private IEnumerator SaveNextFrameRoutine()
    {
        yield return null;
        SaveGame();
    }

    public void LoadGame()
    {
        if (string.IsNullOrEmpty(savePath))
            savePath = Path.Combine(Application.persistentDataPath, "playerdata.json");

        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            dataToSave = JsonUtility.FromJson<GameData>(json);
        }
        else
        {
            dataToSave = new GameData();
        }
    }

    public void ResetAndStartNewGame()
    {
        if (string.IsNullOrEmpty(savePath))
            savePath = Path.Combine(Application.persistentDataPath, "playerdata.json");

        // Ngăn chặn việc SaveGame tự động chạy khi đang reset
        suppressAutoSave = true;

        // Xóa file save
        if (File.Exists(savePath)) 
        {
            File.Delete(savePath);
            Debug.Log("Save file deleted.");
        }

        // Reset dữ liệu trong RAM về mặc định
        dataToSave = new GameData();

        // Load về màn hình Menu (hoặc màn hình chỉ định)
        if (Application.isPlaying) 
        {
            SceneManager.LoadScene(firstSceneName);
        }
    }

    [ContextMenu("RESET ALL")]
    public void ResetAll_FromInspector()
    {
        ResetAndStartNewGame();
    }

    private void OnApplicationQuit()
    {
        if (suppressAutoSave) return;
        SaveGame();
    }

    private void OnSceneLoaded_ApplySavedData(Scene scene, LoadSceneMode mode)
    {
        // MỚI: Reset xong, scene mới đã load -> Cho phép lưu game trở lại
        if (suppressAutoSave)
        {
            suppressAutoSave = false;
        }

        ApplyLoadedDataToScene();
    }

    private void ApplyLoadedDataToScene()
    {
        UIEquipmentManager equipment =
            FindFirstObjectByType<UIEquipmentManager>(FindObjectsInactive.Include);

        if (equipment == null) return;

        ApplyCurrency(equipment, dataToSave.currentCoin);
        ApplySlots(equipment, dataToSave.slotsUnlocked);
    }

    // ============================================================
    // Helpers: Merge + Apply
    // ============================================================

    private List<bool> MergeSlots(List<bool> saved, List<bool> current)
    {
        if (current == null) return saved;
        if (saved == null) return CloneList(current);

        int len = Mathf.Max(saved.Count, current.Count);
        List<bool> merged = new List<bool>(len);

        for (int i = 0; i < len; i++)
        {
            bool a = (i < saved.Count) ? saved[i] : false;
            bool b = (i < current.Count) ? current[i] : false;
            merged.Add(a || b);
        }
        return merged;
    }

    private List<bool> CloneList(List<bool> src)
    {
        if (src == null) return null;
        return new List<bool>(src);
    }

    private void ApplyCurrency(UIEquipmentManager equipment, int savedCoin)
    {
        if (TryInvokeIntMethod(equipment, "SetCurrentCurrency", savedCoin))
            return;

        int currentCoin = equipment.GetCurrentCurrency();
        int delta = savedCoin - currentCoin;

        if (delta != 0)
        {
            if (TryInvokeIntMethod(equipment, "AddCurrency", delta))
                return;
        }
    }

    private void ApplySlots(UIEquipmentManager equipment, List<bool> savedSlots)
    {
        if (savedSlots == null) return;

        if (TryInvokeListBoolMethod(equipment, "SetSlotStates", savedSlots))
            return;

        List<bool> current = equipment.GetSlotStates();
        if (current == null) current = new List<bool>();

        for (int i = 0; i < savedSlots.Count; i++)
        {
            bool wantUnlocked = savedSlots[i];
            bool isUnlocked = (i < current.Count) ? current[i] : false;

            if (wantUnlocked && !isUnlocked)
            {
                equipment.UnlockSlotByIndex(i);
            }
        }
    }

    private bool TryInvokeIntMethod(object target, string methodName, int arg)
    {
        if (target == null) return false;
        MethodInfo m = target.GetType().GetMethod(methodName,
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
            null, new System.Type[] { typeof(int) }, null);
        if (m == null) return false;
        m.Invoke(target, new object[] { arg });
        return true;
    }

    private bool TryInvokeListBoolMethod(object target, string methodName, List<bool> arg)
    {
        if (target == null) return false;
        MethodInfo m = target.GetType().GetMethod(methodName,
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (m == null) return false;
        var ps = m.GetParameters();
        if (ps.Length != 1) return false;
        if (ps[0].ParameterType != typeof(List<bool>)) return false;
        m.Invoke(target, new object[] { arg });
        return true;
    }
}