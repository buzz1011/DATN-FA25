using UnityEngine;
using TMPro;
using System.Collections;

[RequireComponent(typeof(CanvasGroup))]
public class CurrencyHUD : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI mainText;    
    public TextMeshProUGUI addText;     

    [Header("Cài đặt")]
    public float startDelay = 0.5f;      
    public float transferSpeed = 0.05f;  

    // Biến lưu trữ dữ liệu
    private CanvasGroup canvasGroup;
    private int currentDisplay = 0; // Số đang hiện trên màn hình
    private int targetTotal = 0;    // Số tiền thực tế nhân vật đang có
    private int pendingDiff = 0;    // Số tiền chênh lệch đang chờ cộng (cho hiệu ứng)

    private Coroutine transferCoroutine;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (addText) addText.text = "";
    }

    // --- ĐÂY LÀ CHÌA KHÓA: Cập nhật ngay khi UI bật lên (Hết Cutscene) ---
    void OnEnable()
    {
        // Khi UI vừa bật lên, đồng bộ ngay lập tức số tiền thực tế
        currentDisplay = targetTotal; 
        
        if (mainText != null) 
            mainText.text = currentDisplay.ToString();

        // Xóa sạch các số dư thừa đang chờ để tránh chạy hiệu ứng lung tung
        pendingDiff = 0; 
        if (addText != null) addText.text = "";

        // Đảm bảo Alpha = 1 để nhìn thấy
        if (canvasGroup != null) canvasGroup.alpha = 1f;
    }
    // ---------------------------------------------------------------------

    void OnDisable()
    {
        StopAllCoroutines();
        transferCoroutine = null;
    }

    // Hàm nhận dữ liệu từ Manager
    public void UpdateMoney(int totalRealMoney)
    {
        // 1. Luôn luôn cập nhật số tổng thực tế (Dù UI đang tắt hay bật)
        // Để khi OnEnable chạy, nó biết số này mà hiển thị
        int oldTotal = targetTotal;
        targetTotal = totalRealMoney;

        // 2. Nếu UI đang TẮT (Đang Cutscene):
        // Chỉ cần lưu targetTotal là xong (bước 1 đã làm). 
        // Khi hết Cutscene, OnEnable sẽ tự lấy targetTotal hiển thị ra.
        if (!gameObject.activeInHierarchy) 
        {
            return; 
        }

        // 3. Nếu UI đang BẬT (Đang chơi bình thường):
        // Tính toán chênh lệch để chạy hiệu ứng "+ Tiền"
        int diff = targetTotal - oldTotal;

        // Nếu là Load Game (từ 0 lên số lớn) -> Gán luôn, không chạy hiệu ứng
        if (oldTotal == 0 && targetTotal > 0 && pendingDiff == 0)
        {
            currentDisplay = targetTotal;
            if(mainText) mainText.text = currentDisplay.ToString();
            return;
        }

        // Nếu là nhặt tiền bình thường -> Chạy hiệu ứng
        if (diff > 0)
        {
            pendingDiff += diff;
            UpdateAddText();

            if (transferCoroutine == null)
            {
                transferCoroutine = StartCoroutine(TransferMoneyRoutine());
            }
        }
    }

    IEnumerator TransferMoneyRoutine()
    {
        yield return new WaitForSeconds(startDelay);

        while (pendingDiff > 0)
        {
            pendingDiff--; 
            UpdateAddText();

            currentDisplay++;
            if(mainText) mainText.text = currentDisplay.ToString();

            // Chạy nhanh nếu số lượng lớn
            float waitTime = (pendingDiff > 10) ? 0.01f : transferSpeed;
            yield return new WaitForSeconds(waitTime);
        }
        
        // Đảm bảo số cuối cùng chính xác tuyệt đối
        currentDisplay = targetTotal;
        if(mainText) mainText.text = currentDisplay.ToString();

        if(addText) addText.text = ""; 
        transferCoroutine = null;
    }

    void UpdateAddText()
    {
        if (addText != null)
        {
            if (pendingDiff > 0) addText.text = "+" + pendingDiff.ToString();
            else addText.text = ""; 
        }
    }
}