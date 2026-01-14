using UnityEngine;
using UnityEngine.U2D; 
using System.Collections;
using System.Collections.Generic; 
using Unity.Cinemachine; 

public class LamppostController : MonoBehaviour
{
    [System.Serializable]
    public class RegionData
    {
        public string regionName = "Vùng 1";
        // public Transform torchPosition; // KHÔNG CẦN DÙNG ĐỂ LIA CAM NỮA (nhưng vẫn giữ nếu bạn cần vị trí để spawn lửa)
        public Transform torchPosition; 
        public GameObject torchFireVFX;            
        public SpriteShapeRenderer darknessOverlay; 
    }

    [Header("UI Nhắc nhở")]
    public GameObject promptUI;

    [Header("Cấu hình Đèn Chính")]
    public GameObject smallGem;     
    public GameObject bigLightGem;
    
    [Header("Cấu hình VFX")]
    public GameObject installVFXPrefab;    
    public GameObject transformVFXPrefab;  

    [Header("Cấu hình Camera")]
    [Tooltip("Kéo Virtual Camera RỖNG vào đây.")]
    public CinemachineCamera cutsceneCam; 

    [Tooltip("Kéo Transform của vị trí NHÌN TOÀN CẢNH vào đây (Tạo 1 Empty GameObject đặt ở giữa map)")]
    public Transform panoramaPoint; // <--- BIẾN MỚI QUAN TRỌNG

    [Header("Cấu hình Các Vùng")]
    public List<RegionData> regions; 

    [Header("Cấu hình Thời gian")]
    public float cameraPanDuration = 3.0f;   // Thời gian cam bay ra vị trí toàn cảnh
    public float lightingInterval = 1.5f;    // Thời gian chờ giữa mỗi lần thắp sáng vùng tiếp theo
    public float delayBeforeLighting = 1.0f; 

    [Header("Tinh chỉnh")]
    public float fireVfxHeightOffset = 2.0f; 

    private bool isPlayerClose = false;
    private bool isActivated = false;

    void Start()
    {
        if (promptUI != null) promptUI.SetActive(false);
        if (smallGem != null) smallGem.SetActive(false);
        if (bigLightGem != null) bigLightGem.SetActive(false);
        if (cutsceneCam != null) cutsceneCam.gameObject.SetActive(false);

        foreach (var region in regions)
        {
            if (region.torchFireVFX != null) region.torchFireVFX.SetActive(false);
        }
    }

    void Update()
    {
        if (isPlayerClose && Input.GetKeyDown(KeyCode.E) && !isActivated)
        {
            // Giả sử logic check đá ok
            if (LamppostManager.Instance != null && LamppostManager.Instance.TryUseStone())
            {
                StartCoroutine(LightUpRoutine());
            }
        }
    }

    private IEnumerator LightUpRoutine()
    {
        isActivated = true;
        if (promptUI != null) promptUI.SetActive(false);

        // --- GIAI ĐOẠN 1: GẮN ĐÁ ---
        if (installVFXPrefab != null && smallGem != null)
            Instantiate(installVFXPrefab, smallGem.transform.position, Quaternion.identity);

        yield return new WaitForSeconds(0.2f);
        if (smallGem != null) smallGem.SetActive(true);
        
        yield return new WaitForSeconds(delayBeforeLighting);

        // --- GIAI ĐOẠN 2: DI CHUYỂN CAMERA RA VỊ TRÍ TOÀN CẢNH ---
        
        // 1. Tạo điểm ảo để cam follow mượt mà
        GameObject camTargetPoint = new GameObject("CinemachineTarget_Temp");
        if (Camera.main != null)
            camTargetPoint.transform.position = Camera.main.transform.position;
        else 
            camTargetPoint.transform.position = transform.position;

        // 2. Kích hoạt cam cutscene
        if (cutsceneCam != null)
        {
            cutsceneCam.Follow = camTargetPoint.transform;
            cutsceneCam.Priority = 999; 
            cutsceneCam.gameObject.SetActive(true);
        }

        // 3. Di chuyển điểm ảo đến vị trí Panorama (Nếu chưa gán thì đứng yên tại chỗ)
        if (panoramaPoint != null)
        {
            Debug.Log("Camera đang di chuyển đến vị trí toàn cảnh...");
            yield return StartCoroutine(MoveTargetSmoothly(camTargetPoint.transform, panoramaPoint.position, cameraPanDuration));
        }
        else
        {
            Debug.LogWarning("Chưa gán Panorama Point! Camera sẽ đứng yên tại chỗ.");
        }

        // --- GIAI ĐOẠN 3: THẮP SÁNG TỪNG VÙNG (CAMERA ĐỨNG YÊN) ---
        
        foreach (var region in regions)
        {
            // A. Bật lửa
            if (region.torchFireVFX != null)
            {
                // Nếu có vị trí đuốc cụ thể thì spawn tại đó, không thì spawn tại transform của VFX gốc
                Vector3 spawnPos = region.torchFireVFX.transform.position;
                if (region.torchPosition != null)
                {
                    spawnPos = region.torchPosition.position + new Vector3(0, fireVfxHeightOffset, 0);
                }
                
                region.torchFireVFX.transform.position = spawnPos;
                region.torchFireVFX.SetActive(true);
            }

            // B. Fade bóng tối (Chạy song song, không wait coroutine này để code chạy tiếp xuống dưới wait time)
            if (region.darknessOverlay != null)
            {
                StartCoroutine(FadeRegionDarkness(region.darknessOverlay, 2.0f)); // Fade trong 2s
            }

            // C. Chờ một chút rồi mới qua vùng tiếp theo (tạo hiệu ứng lan tỏa)
            yield return new WaitForSeconds(lightingInterval);
        }

        // Chờ thêm 1 chút sau khi thắp sáng hết để người chơi nhìn thành quả
        yield return new WaitForSeconds(1.0f);

        // --- GIAI ĐOẠN 4: TRẢ CAMERA VỀ MẶC ĐỊNH ---
        if (cutsceneCam != null)
        {
            cutsceneCam.Priority = 0; 
            cutsceneCam.gameObject.SetActive(false);
            cutsceneCam.Follow = null;
        }

        Destroy(camTargetPoint);

        //
                   //  Hiển thị quest khi vào gameplay
        if (QuestManager.Instance != null)
            QuestManager.Instance.SetQuest("New quest!", "Lấy mảnh chìa khoá thứ hai.");

    }

    private IEnumerator MoveTargetSmoothly(Transform targetObj, Vector3 destination, float duration)
    {
        Vector3 startPos = targetObj.position;
        // Giữ nguyên Z
        Vector3 endPos = new Vector3(destination.x, destination.y, startPos.z);
        
        float timer = 0f;
        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = timer / duration;
            t = t * t * (3f - 2f * t); // SmoothStep
            
            targetObj.position = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }
        targetObj.position = endPos;
    }

    private IEnumerator FadeRegionDarkness(SpriteShapeRenderer overlay, float duration)
    {
        float timer = 0f;
        Color startColor = overlay.color;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float newAlpha = Mathf.Lerp(startColor.a, 0f, timer / duration);
            overlay.color = new Color(startColor.r, startColor.g, startColor.b, newAlpha);
            yield return null;
        }

        overlay.color = new Color(startColor.r, startColor.g, startColor.b, 0f);
        overlay.gameObject.SetActive(false); 
  
    }

    // Trigger Enter/Exit giữ nguyên
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isActivated)
        {
            if (LamppostManager.Instance != null && LamppostManager.Instance.hasLightStone)
            {
                isPlayerClose = true;
                if (promptUI != null) promptUI.SetActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerClose = false;
            if (promptUI != null) promptUI.SetActive(false);
        }

    }
}