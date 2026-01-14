using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI; 
using TMPro; 

public class UIEquipmentManager : MonoBehaviour
{
    [Header("--- DANH SÁCH 5 SLOT (Kéo vào đây) ---")]
    [SerializeField] private List<EquipmentSlotUI> equipmentSlots;

    [Header("--- UI HIỂN THỊ THÔNG TIN ---")]
    public TextMeshProUGUI nameTextLabel;        
    public TextMeshProUGUI descriptionTextLabel; 
    public Image bigPreviewImage;                

    [Header("--- UI HIỂN THỊ BÊN NGOÀI (HUD) ---")]
    public CurrencyHUD currencyHUD; 

    private int currentSlotIndex = 0;
    private EquipmentSlotUI currentSelectedSlot;

    void Start()
    {
        // 1. Khởi tạo các slot
        for (int i = 0; i < equipmentSlots.Count; i++)
        {
            if (equipmentSlots[i] != null) equipmentSlots[i].Initialize(this);
        }

        // 2. Chọn slot đầu tiên mặc định
        if (equipmentSlots.Count > 0 && equipmentSlots[0] != null)
        {
            OnSlotClicked(equipmentSlots[0]); 
        }

        // ==========================================================
        // FIX LỖI: TỰ ĐỘNG TÌM UI COIN KỂ CẢ KHI ĐANG ẨN (QUAN TRỌNG)
        // ==========================================================
        if (currencyHUD == null)
        {
            // Thêm chữ 'true' vào để tìm cả những object đang bị tắt (Inactive)
            currencyHUD = FindObjectOfType<CurrencyHUD>(true); 
            
            if (currencyHUD == null)
            {
                Debug.LogError("LỖI NẶNG: Map này chưa có Prefab 'UI Coin' (CurrencyHUD) trong Canvas!");
            }
            else
            {
                Debug.Log("Đã tự động tìm thấy UI Coin (Kể cả khi đang ẩn).");
            }
        }
        // ==========================================================
        
        // 3. Tự động xin dữ liệu từ GlobalManager để cập nhật lại Tiền/Item
        if (GlobalGameManager.Instance != null)
        {
            LoadFromGlobalData(GlobalGameManager.Instance.dataToSave);
        }
        else
        {
            // Nếu test lẻ tẻ không có GlobalManager thì đồng bộ tiền mặc định
            SyncHUDInitial();
        }

        Debug.Log("equipmentSlots.Count = " + (equipmentSlots == null ? -1 : equipmentSlots.Count));
        if (equipmentSlots != null)
        {
            for (int i = 0; i < equipmentSlots.Count; i++)
                Debug.Log($"slot[{i}] null? " + (equipmentSlots[i] == null));
        }
    }
    
    void Update()
    {
        if (equipmentSlots.Count == 0) return; 

        // Điều hướng bằng phím mũi tên
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            currentSlotIndex++;
            if (currentSlotIndex >= equipmentSlots.Count) currentSlotIndex = 0; 
            OnSlotClicked(equipmentSlots[currentSlotIndex]);
        }
        else if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            currentSlotIndex--;
            if (currentSlotIndex < 0) currentSlotIndex = equipmentSlots.Count - 1; 
            OnSlotClicked(equipmentSlots[currentSlotIndex]);
        }
    }

    public void OnSlotClicked(EquipmentSlotUI clickedSlot)
    {
        currentSlotIndex = equipmentSlots.IndexOf(clickedSlot);
        if (currentSelectedSlot != null) currentSelectedSlot.Deselect();
        currentSelectedSlot = clickedSlot;
        if (currentSelectedSlot != null) { currentSelectedSlot.Select(); UpdateInfoUI(currentSelectedSlot); }
    }

    void UpdateInfoUI(EquipmentSlotUI slot)
    {
        if (!slot.isUnlocked) 
        { 
            // Logic hiển thị item chưa mở
            if(nameTextLabel) nameTextLabel.text="???"; 
            if(descriptionTextLabel) descriptionTextLabel.text = "Item chưa mở khóa.";
            if(bigPreviewImage) {
                if (slot.itemIcon) bigPreviewImage.sprite = slot.itemIcon;
                bigPreviewImage.color = Color.black; 
            }
            return; 
        }
        
        if (nameTextLabel) nameTextLabel.text = slot.itemName;
        if (descriptionTextLabel) descriptionTextLabel.text = slot.itemDescription;
        if (bigPreviewImage && slot.itemIcon) { bigPreviewImage.sprite = slot.itemIcon; bigPreviewImage.color = Color.white; }
    }

    public void UnlockSlotByIndex(int index) { if(index>=0 && index<equipmentSlots.Count) equipmentSlots[index].SetUnlocked(true); }
    public bool IsSlotUnlocked(int index) { if (index < 0 || index >= equipmentSlots.Count) return false; return equipmentSlots[index].isUnlocked; }

    // Logic tiền nong
    public void AddCurrency(int amountToAdd) 
    {
        int currencySlotIndex = 2; // Giả sử slot 2 là slot tiền
        if (currencySlotIndex < equipmentSlots.Count)
        {
            var slot = equipmentSlots[currencySlotIndex];
            int currentAmount = 0;
            if (slot.quantityText != null && int.TryParse(slot.quantityText.text, out int parsed)) currentAmount = parsed;
            
            int newAmount = currentAmount + amountToAdd;
            slot.UpdateCurrency(newAmount);
            
            if (currentSelectedSlot == slot) UpdateInfoUI(slot);
            if (currencyHUD != null) currencyHUD.UpdateMoney(newAmount);
        }
    }

    public int GetCurrentCurrency()
    {
        int currencySlotIndex = 2; 
        if (currencySlotIndex < equipmentSlots.Count && equipmentSlots[currencySlotIndex].quantityText != null)
            if (int.TryParse(equipmentSlots[currencySlotIndex].quantityText.text, out int amount)) return amount;
        return 0;
    }

    public bool SpendCurrency(int cost) { if (GetCurrentCurrency() >= cost) { AddCurrency(-cost); return true; } return false; }

    void SyncHUDInitial() { if (currencyHUD != null) currencyHUD.UpdateMoney(GetCurrentCurrency()); }

    // =========================================================
    // PHẦN CODE LƯU TRỮ (SAVE SYSTEM INTEGRATION)
    // =========================================================

    // Hàm 1: Trích xuất trạng thái mở khóa để gửi cho GlobalManager lưu
    public List<bool> GetSlotStates()
    {
        List<bool> states = new List<bool>();
        foreach (var slot in equipmentSlots)
        {
            if(slot != null) states.Add(slot.isUnlocked);
            else states.Add(false);
        }
        return states;
    }

    // Hàm 2: Nhận dữ liệu từ GlobalManager để cập nhật lại giao diện khi qua màn
    public void LoadFromGlobalData(GameData data)
    {
        // 1. Khôi phục tiền
        // Tìm slot tiền (index 2) và cập nhật số lượng
        if (equipmentSlots.Count > 2 && equipmentSlots[2] != null)
        {
             equipmentSlots[2].UpdateCurrency(data.currentCoin);
             
             // Đồng bộ ra HUD luôn
             if (currencyHUD != null) currencyHUD.UpdateMoney(data.currentCoin);
        }

        // 2. Khôi phục trạng thái mở khóa Item
        if (data.slotsUnlocked != null && data.slotsUnlocked.Count > 0)
        {
            for (int i = 0; i < equipmentSlots.Count; i++)
            {
                if (i < data.slotsUnlocked.Count)
                {
                    bool unlocked = data.slotsUnlocked[i];
                    equipmentSlots[i].SetUnlocked(unlocked);
                }
            }
        }
    }
}