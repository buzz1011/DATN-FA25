using UnityEngine;
using System.Collections;

public class PlayerHealFX : MonoBehaviour
{
    // =========================================================
    // 1. HIT FX (BỊ ĐÁNH)
    // =========================================================
    [Header("HIT FX (Bị đánh)")]
    public Material whiteFlashMat;
    public float hitStopDuration = 0.12f;
    public float impactFlashTime = 0.15f;
    public int flickerCount = 6;
    public float flickerDuration = 0.08f;
    [Range(0f, 1f)] public float flickerAlpha = 0.2f;
    public GameObject hitVfxPrefab;
    public Transform hitVfxSpawnPoint;

    // =========================================================
    // 2. HEAL FX (TỤ KHÍ TỪ CHÂN)
    // =========================================================
    [Header("HEAL FX (Đang tụ khí)")]
    public Color chargeGlowColor = new Color(1f, 1f, 1f, 1f); 
    
    [Tooltip("Prefab hiệu ứng chạy liên tục khi đang gồng (Khí bốc từ chân lên)")]
    public GameObject chargeLoopPrefab; 

    [Tooltip("Kéo cái GameObject nằm ở dưới chân nhân vật vào đây")]
    public Transform feetPoint; // <--- TẤT CẢ HIỆU ỨNG SẼ RA Ở ĐÂY

    [Header("HEAL COMPLETE (Hồi xong)")]
    public GameObject healUpPacketPrefab; 
    public GameObject pulsePrefab; 

    // BIẾN NỘI BỘ
    private SpriteRenderer sr;
    private Material defaultMat;
    private Color originalColor;
    
    private GameObject currentLoopInstance; 
    private bool isHitFXRunning = false;
    private bool isCharging = false;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        if (sr != null)
        {
            defaultMat = sr.material;
            originalColor = sr.color;
        }
    }

    // --- PHẦN HIT ---
    public void PlayHitFX()
    {
        CancelChargeFX(); 
        if (hitVfxPrefab != null)
        {
            AudioManager.Instance?.PlaySFX("PlayerHit");
            // Hit FX thì vẫn dùng vị trí cũ hoặc tâm người
            Vector3 pos = hitVfxSpawnPoint != null ? hitVfxSpawnPoint.position : transform.position;
            Destroy(Instantiate(hitVfxPrefab, pos, Quaternion.identity), 2f);
        }
        if (!isHitFXRunning && sr != null) StartCoroutine(HollowKnightHitRoutine());
    }

    IEnumerator HollowKnightHitRoutine()
    {
        isHitFXRunning = true;
        if (whiteFlashMat != null) sr.material = whiteFlashMat;
        else sr.color = Color.white; 

        Time.timeScale = 0.0f;
        yield return new WaitForSecondsRealtime(hitStopDuration);
        Time.timeScale = 1f;

        if (impactFlashTime > 0) yield return new WaitForSeconds(impactFlashTime);

        sr.material = defaultMat;
        sr.color = originalColor;

        for (int i = 0; i < flickerCount; i++)
        {
            Color faded = originalColor; faded.a = flickerAlpha; 
            sr.color = faded;
            yield return new WaitForSeconds(flickerDuration);
            sr.color = originalColor;
            yield return new WaitForSeconds(flickerDuration);
        }
        sr.color = originalColor;
        sr.material = defaultMat;
        isHitFXRunning = false;
    }

    // --- PHẦN HEAL ---
    
    // 1. BẮT ĐẦU GỒNG (TẠI CHÂN)
    public void StartChargeFX()
    {
        isCharging = true;
        if(sr) { sr.material = defaultMat; sr.color = originalColor; }

        // --- SPAWN PREFAB GỒNG TẠI CHÂN ---
        if (chargeLoopPrefab != null && currentLoopInstance == null)
        {
            // Lấy vị trí chân (hoặc transform gốc nếu chưa gán)
            Transform targetParent = feetPoint != null ? feetPoint : transform;

            // Sinh ra tại chân và BÁM THEO nhân vật
            currentLoopInstance = Instantiate(chargeLoopPrefab, targetParent.position, Quaternion.identity, targetParent);
        }
    }

    // 2. ĐANG GỒNG
    public void UpdateChargeFX(float progress)
    {
        if (!isCharging) return;
        if (sr != null) sr.color = Color.Lerp(originalColor, chargeGlowColor, progress); 
    }

    // 3. HỦY
    public void CancelChargeFX()
    {
        ResetVisuals();
    }
    
    // 4. XONG (CŨNG TẠI CHÂN)
    public void HealImpactFX()
    {
        ResetVisuals(); // Tắt vòng gồng

        // Lấy vị trí chân
        Vector3 spawnPos = feetPoint != null ? feetPoint.position : transform.position;
        Vector3 spawnPos2 = hitVfxSpawnPoint != null ? hitVfxSpawnPoint.position : transform.position;

        // A. Luồng khí bay lên
        if (healUpPacketPrefab != null)
            Instantiate(healUpPacketPrefab, spawnPos2, Quaternion.identity);

        // B. Vòng tròn tỏa ra
        if (pulsePrefab != null) 
            Instantiate(pulsePrefab, spawnPos2, Quaternion.identity);
    }

    void ResetVisuals()
    {
        isCharging = false;
        
        // --- HỦY PREFAB GỒNG ---
        if (currentLoopInstance != null)
        {
            Destroy(currentLoopInstance);
            currentLoopInstance = null;
        }

        if (sr != null) { sr.color = originalColor; sr.material = defaultMat; }
    }
    
    void OnDisable() => Time.timeScale = 1f; 
}