using UnityEngine;
using UnityEngine.UI; 

public class BugQuestManager : MonoBehaviour
{
    public static BugQuestManager Instance;

    [Header("UI Túi Đồ")]
    public GameObject uiContainer; // Khung chứa đồ (để ẩn/hiện)
    public Image[] uiIcons;        // 0: Đầu, 1: Tay, 2: Chân
    public Sprite[] partSprites;   

    // 0 = Chưa có, 1 = Đang giữ, 2 = Đã đưa
    [HideInInspector] public int[] partStates = new int[3]; 

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // Mặc định ẩn khung UI
        if (uiContainer != null) uiContainer.SetActive(false);

        foreach (var icon in uiIcons) 
        {
            if (icon != null) icon.gameObject.SetActive(false);
        }
    }

    public void CollectPart(int partIndex)
    {
        // Khi nhặt đồ -> Bật khung lên
        if (uiContainer != null && !uiContainer.activeSelf)
        {
            uiContainer.SetActive(true);
        }

        partStates[partIndex] = 1; 
        
        if (uiIcons[partIndex] != null && partSprites[partIndex] != null)
        {
            uiIcons[partIndex].sprite = partSprites[partIndex];
            uiIcons[partIndex].gameObject.SetActive(true);
        }
        Debug.Log("BugManager: Đã nhặt bộ phận số " + partIndex);
    }

    public void GiveAllParts()
    {
        // Đưa xong -> Tắt khung
        if (uiContainer != null) uiContainer.SetActive(false);

        for (int i = 0; i < uiIcons.Length; i++)
        {
            if (i < partStates.Length)
            {
                if (partStates[i] == 1) partStates[i] = 2; 
            }
            if (uiIcons[i] != null) uiIcons[i].gameObject.SetActive(false); 
        }
    }

    // --- SỬA LẠI: Yêu cầu cả 3 món ---
    public bool HasCollectedAllParts()
    {
        return partStates[0] == 1 && partStates[1] == 1 && partStates[2] == 1;
    }

    // Kiểm tra có bất kỳ món nào (Đầu, Tay HOẶC Chân)
    public bool HasAnyPart()
    {
        return partStates[0] == 1 || partStates[1] == 1 || partStates[2] == 1;
    }

    public bool IsQuestCompleted()
    {
        return partStates[0] == 2 && partStates[1] == 2 && partStates[2] == 2;
    }
    public int GetCollectedCount()
    {
        int count = 0;
        foreach (int state in partStates)
        {
            if (state == 1) count++;
        }
        return count;
    }
}