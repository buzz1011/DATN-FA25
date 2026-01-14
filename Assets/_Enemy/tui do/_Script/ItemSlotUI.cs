using UnityEngine;
using UnityEngine.EventSystems; 

public class ItemSlotUI : MonoBehaviour, IPointerClickHandler
{
    [Header("Components")]
    [SerializeField]
    private GameObject selectionIndicator; 

    [Header("Scaling Effect")]
    [SerializeField]
    private float selectedScale = 1.05f; 
    [SerializeField]
    private float scaleSpeed = 10f;    

    // --- Biến nội bộ cho hiệu ứng ---
    private Vector3 targetScale;
    private readonly Vector3 defaultScaleVector = Vector3.one;
    private Vector3 selectedScaleVector;
    
    private ItemListManager listManager;


    private void Awake()
    {
        selectedScaleVector = Vector3.one * selectedScale;
        targetScale = defaultScaleVector; // Ban đầu, mục tiêu là kích thước mặc định
        transform.localScale = defaultScaleVector; // Đảm bảo bắt đầu ở kích thước mặc định
    }

    private void Update()
    {
        transform.localScale = Vector3.Lerp(
            transform.localScale, 
            targetScale, 
            Time.deltaTime * scaleSpeed
        );
    }

    // Hàm này được Manager gọi để đăng ký
    public void Initialize(ItemListManager manager)
    {
        this.listManager = manager;
        Deselect(); // Đảm bảo nó luôn tắt khi bắt đầu
    }

    // Hàm BẬT biểu tượng
    public void Select()
    {
        if (selectionIndicator != null)
            selectionIndicator.SetActive(true);
        
        targetScale = selectedScaleVector;
    }

    // Hàm TẮT biểu tượng
    public void Deselect()
    {
        if (selectionIndicator != null)
            selectionIndicator.SetActive(false);
        
        targetScale = defaultScaleVector;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (listManager != null)
        {
            listManager.OnItemSelected(this);
        }
    }
}