using UnityEngine;
using UnityEngine.EventSystems; 
using TMPro;
using UnityEngine.UI;

public class EquipmentSlotUI : MonoBehaviour, IPointerClickHandler
{
    [Header("--- 1. CẤU HÌNH THÔNG TIN ITEM ---")]
    public string itemName;            
    public string itemType;            
    [TextArea(3, 5)] 
    public string itemDescription;     
    [TextArea(2, 4)]
    public string specificStats;       

    [Header("--- 2. CẤU HÌNH RIÊNG CHO TIỀN ---")]
    public bool isCurrency = false;    
    public TextMeshProUGUI quantityText;

    [Header("--- 3. TRẠNG THÁI & HÌNH ẢNH ---")]
    public bool isUnlocked = true;      
    public Sprite itemIcon;             
    public GameObject itemImageObj;     

    [Header("--- 4. HIỆU ỨNG CHỌN ---")]
    [SerializeField] private GameObject selectionIndicator; 
    [SerializeField] private float selectedScale = 1.1f; 
    [SerializeField] private float scaleSpeed = 10f;    

    private Vector3 targetScale;
    private readonly Vector3 defaultScaleVector = Vector3.one;
    private UIEquipmentManager equipmentManager;

    private void Awake()
    {
        targetScale = defaultScaleVector;
    }

    private void Update()
    {
        // Hiệu ứng phóng to khi được chọn
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * scaleSpeed);
    }

    public void Initialize(UIEquipmentManager manager)
    {
        this.equipmentManager = manager;
        Deselect();     
        ApplyUnlockState();   // đảm bảo hiển thị icon đúng ngay khi load
    }

    public void Select()
    {
        if (selectionIndicator != null) selectionIndicator.SetActive(true);
        targetScale = Vector3.one * selectedScale;
    }

    public void Deselect()
    {
        if (selectionIndicator != null) selectionIndicator.SetActive(false);
        targetScale = defaultScaleVector;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (equipmentManager != null) equipmentManager.OnSlotClicked(this); 
    }

    public void UpdateCurrency(int amount)
    {
        if (isCurrency && quantityText != null)
        {
            quantityText.text = amount.ToString();
            specificStats = "Available quantity: " + amount; 
        }
    }

    // ----------------------------------------------------
    // Hàm QUAN TRỌNG – đảm bảo icon luôn hiện chính xác
    // ----------------------------------------------------
    public void SetUnlocked(bool unlocked)
    {
        isUnlocked = unlocked;
        ApplyUnlockState();
    }

    private void ApplyUnlockState()
    {
        if (itemImageObj != null)
            itemImageObj.SetActive(isUnlocked);

        if (isUnlocked && itemIcon != null)
        {
            var img = itemImageObj?.GetComponent<Image>();
            if (img != null) img.sprite = itemIcon;
        }
    }
}
