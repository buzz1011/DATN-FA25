using UnityEngine;
using UnityEngine.EventSystems; 
using TMPro; 
using UnityEngine.UI; // Cần thêm để chỉnh ảnh
using System.Collections;

public class FigureStatSlotUI : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Header("--- 1. UI COMPONENTS ---")]
    [SerializeField] private GameObject selectionImage; 
    [SerializeField] private Image iconImage; // Thêm Icon cho đẹp
    
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI valueText; // MỚI: Hiển thị giá trị thực (vd: 10 damage)
    public TextMeshProUGUI costText;

    [Header("--- 2. FEEDBACK COLORS ---")]
    public Color successColor = Color.green; 
    public Color failColor = Color.red;      
    public Color maxLevelColor = Color.yellow; // Màu khi Max cấp
    public Color normalColor = Color.white;
    
    [Header("--- 3. DATA & SETTINGS ---")]
    public int statIndex; 
    [SerializeField] private float selectedScale = 1.1f; 
    [SerializeField] private float hoverScale = 1.05f; // Scale khi rê chuột
    
    private FigureStatsManager manager;
    private Vector3 baseScale = Vector3.one; 
    private Vector3 currentScaleVelocity; 
    
    // Biến rung lắc
    private Vector3 originalPos;
    private bool isShaking = false;
    private float shakeTimer = 0f;

    // Trạng thái
    private bool isSelected = false;
    private bool isHovered = false;

    private void Awake()
    {
        originalPos = transform.localPosition;
    }

    private void Update()
    {
        // 1. XỬ LÝ SCALE (Ưu tiên: Selected > Hover > Normal)
        float targetSize = 1f;
        if (isSelected) targetSize = selectedScale;
        else if (isHovered) targetSize = hoverScale;

        // Nếu đang animation (Punch) thì bỏ qua targetSize này, logic Punch nằm ở coroutine
        if (!isShaking) 
        {
            // Chỉ chỉnh baseScale về targetSize nếu không đang trong chuỗi hiệu ứng đặc biệt
             baseScale = new Vector3(targetSize, targetSize, 1f);
        }

        transform.localScale = Vector3.SmoothDamp(transform.localScale, baseScale, ref currentScaleVelocity, 0.05f);

        // 2. XỬ LÝ RUNG LẮC (Dùng Sin cho mượt)
        if (isShaking)
        {
            shakeTimer += Time.deltaTime * 50f; // Tốc độ rung
            float x = originalPos.x + Mathf.Sin(shakeTimer) * 5f; // Biên độ 5px
            transform.localPosition = new Vector3(x, originalPos.y, originalPos.z);
        }
        else
        {
            transform.localPosition = Vector3.Lerp(transform.localPosition, originalPos, Time.deltaTime * 10f);
        }
    }

    public void Initialize(FigureStatsManager m)
    {
        manager = m;
        Deselect();
    }

    // --- CẬP NHẬT GIAO DIỆN CHI TIẾT ---
    public void UpdateUI(PlayerStatsSystem playerStats)
    {
        if (playerStats == null || statIndex >= playerStats.stats.Length) return;
        var data = playerStats.stats[statIndex];

        // 1. Tên
        if (nameText) nameText.text = data.statName;
        
        // 2. Level
        if (levelText) levelText.text = $"Lv.{data.currentLevel}";

        // 3. Giá trị thực tế & Preview (MỚI)
        // Tính toán giá trị hiện tại và giá trị cấp tiếp theo
        float currentVal = playerStats.CalculateStatValue(statIndex, data.currentLevel);
        float nextVal = playerStats.CalculateStatValue(statIndex, data.currentLevel + 1);

        if (valueText)
        {
            if (data.currentLevel >= data.maxLevel)
            {
                valueText.text = $"Value: {currentVal}";
            }
            else
            {
                // Hiển thị kiểu: 10 -> 12 (màu xanh)
                valueText.text = $"{currentVal} <color=#{ColorUtility.ToHtmlStringRGB(successColor)}>➜ {nextVal}</color>";
            }
        }

        // 4. Giá tiền
        if (costText)
        {
            if (data.currentLevel >= data.maxLevel)
            {
                costText.text = "MAX";
                costText.color = maxLevelColor;
            }
            else
            {
                int cost = playerStats.GetUpgradeCost(statIndex);
                costText.text = cost.ToString();
                costText.color = normalColor;
            }
        }
    }

    // --- HIỆU ỨNG THÀNH CÔNG ---
    public void PlaySuccessAnim()
    {
        StopAllCoroutines();
        StartCoroutine(SuccessRoutine());
    }

    IEnumerator SuccessRoutine()
    {
        // Phóng to đột ngột (Punch Effect)
        baseScale = Vector3.one * 1.3f; 
        if (costText) costText.color = successColor;
        if (valueText) valueText.color = successColor; // Đổi màu cả chỉ số

        yield return new WaitForSeconds(0.15f);

        // Trả về trạng thái bình thường (logic Update sẽ tự lo việc về selectedScale)
        if (costText) costText.color = normalColor;
        if (valueText) valueText.color = normalColor;
    }

    // --- HIỆU ỨNG THẤT BẠI ---
    public void PlayFailAnim()
    {
        StopAllCoroutines();
        StartCoroutine(FailRoutine());
    }

    IEnumerator FailRoutine()
    {
        isShaking = true;
        shakeTimer = 0f;
        
        if (costText) costText.color = failColor;

        yield return new WaitForSeconds(0.25f); 

        isShaking = false;
        transform.localPosition = originalPos; // Reset vị trí ngay lập tức
        
        if (costText) costText.color = normalColor;
    }

    // --- TƯƠNG TÁC CHUỘT ---
    public void Select() 
    { 
        isSelected = true;
        if(selectionImage) selectionImage.SetActive(true); 
    }
    
    public void Deselect() 
    { 
        isSelected = false;
        if(selectionImage) selectionImage.SetActive(false); 
    }
    
    public void OnPointerClick(PointerEventData e) 
    { 
        if(manager) manager.OnSlotClicked(this); 
    }

    // MỚI: Hiệu ứng khi rê chuột vào
    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
    }
}