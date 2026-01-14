using UnityEngine;
using System.Collections.Generic;

public class ItemListManager : MonoBehaviour
{
    private List<ItemSlotUI> itemSlots = new List<ItemSlotUI>();
    private ItemSlotUI currentSelectedItem;

    void Start()
    {
        GetComponentsInChildren<ItemSlotUI>(true, itemSlots);
        foreach (ItemSlotUI slot in itemSlots)
        {
            slot.Initialize(this);
        }
        if (itemSlots.Count > 0)
        {
            OnItemSelected(itemSlots[0]);
        }
    }

    void Update()
    {
        if (itemSlots.Count == 0) return;

        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            // 1. Lấy index của item đang chọn
            int currentIndex = itemSlots.IndexOf(currentSelectedItem);
            
            // 2. Tính index mới
            int newIndex = currentIndex + 1;

            // 3. Nếu đi quá cuối -> quay lại đầu
            if (newIndex >= itemSlots.Count)
            {
                newIndex = 0; 
            }

            // 4. Chọn item mới
            OnItemSelected(itemSlots[newIndex]);
        }
        // Xử lý phím đi lên
        else if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            // 1. Lấy index của item đang chọn
            int currentIndex = itemSlots.IndexOf(currentSelectedItem);

            // 2. Tính index mới
            int newIndex = currentIndex - 1;

            // 3. Nếu đi quá đầu -> quay lại cuối
            if (newIndex < 0)
            {
                newIndex = itemSlots.Count - 1; 
            }

            // 4. Chọn item mới
            OnItemSelected(itemSlots[newIndex]);
        }
    }

    public void OnItemSelected(ItemSlotUI newSelectedItem)
    {
        if (currentSelectedItem != null)
        {
            currentSelectedItem.Deselect();
        }

        currentSelectedItem = newSelectedItem;
        
        if (currentSelectedItem != null)
        {
            currentSelectedItem.Select();
        }

    }
}