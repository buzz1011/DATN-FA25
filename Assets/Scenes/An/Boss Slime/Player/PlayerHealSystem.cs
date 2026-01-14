using UnityEngine;

public class PlayerHealSystem : MonoBehaviour
{
    [Header("Cài đặt Gồng")]
    public float manaCost = 4f;
    public float chargeTimeRequired = 2.0f;
    public float healAmount = 20f;
    
    [Header("Kết nối Di chuyển (Quan trọng)")]
    // Kéo script di chuyển của bạn (VD: PlayerMovement) vào đây để tắt nó khi đang gồng
    public MonoBehaviour movementScript; 

    [Header("Âm thanh (Kéo file vào đây)")]
    public AudioClip chargeClip;      
    public AudioClip healSuccessClip; 
    
    private AudioSource audioSource;

    // Biến theo dõi
    private float chargeTimer = 0f;
    private bool isCharging = false;
    private bool hasFinishedCharging = false; 

    // KẾT NỐI COMPONENT
    private PlayerHealth health;
    private PlayerMana mana;
    private PlayerHealFX healthFX; 
    private Animator anim;
    private Rigidbody2D rb; // [MỚI] Để can thiệp vật lý

    void Start()
    {
        health = GetComponent<PlayerHealth>();
        mana = GetComponent<PlayerMana>();
        healthFX = GetComponent<PlayerHealFX>();
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>(); // [MỚI] Lấy Rigidbody

        // --- TỰ TẠO LOA ---
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.volume = 0.8f; 
    }

    void Update()
    {
        // Nếu chết hoặc đầy máu thì không làm gì
        if (health.isDead || health.currentHealth >= health.maxHealth) 
        {
            if (isCharging) CancelCharge();
            return;
        }

        // ====================================================
        // [MỚI] LOGIC KHÓA DI CHUYỂN KHI ĐANG GỒNG
        // ====================================================
        if (isCharging)
        {
            // 1. Khóa cứng vận tốc (X = 0), giữ nguyên Y (để trọng lực vẫn hút nếu đang rơi nhẹ)
            if (rb != null)
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            }
        }
        // ====================================================

        // 1. BẮT ĐẦU GỒNG (Nhấn xuống)
        if (Input.GetKeyDown(KeyCode.R) && mana.currentMana > 0)
        {
            StartChargingState(); // Gọi hàm xử lý bắt đầu
        }

        // 2. ĐANG GIỮ NÚT
        if (Input.GetKey(KeyCode.R) && isCharging)
        {
            if (!hasFinishedCharging) 
            {
                chargeTimer += Time.deltaTime;
                
                float progress = Mathf.Clamp01(chargeTimer / chargeTimeRequired);
                if (healthFX) healthFX.UpdateChargeFX(progress);
                
                audioSource.pitch = 1f + (progress * 0.5f); 

                if (chargeTimer >= chargeTimeRequired)
                {
                    AttemptHeal();
                }
            }
        }

        // 3. THẢ NÚT (HỦY GỒNG)
        if (Input.GetKeyUp(KeyCode.R))
        {
            if (isCharging && !hasFinishedCharging)
            {
                CancelCharge();
            }
        }
    }

    // --- Tách hàm này ra để dễ quản lý việc khóa/mở khóa ---
    void StartChargingState()
    {
        isCharging = true;
        hasFinishedCharging = false;
        chargeTimer = 0;
        
        anim.SetBool("HealCharge", true);
        if (mana) mana.StartGlow();
        if (healthFX) healthFX.StartChargeFX();

        // [MỚI] Tắt script di chuyển để người chơi không thể đi lại/nhảy
        if (movementScript != null) movementScript.enabled = false;

        // [MỚI] Dừng ngay lập tức quán tính hiện tại
        if (rb != null) rb.linearVelocity = Vector2.zero;

        // Âm thanh
        audioSource.clip = chargeClip;
        audioSource.loop = true;  
        audioSource.pitch = 1f;   
        if (chargeClip != null) audioSource.Play();
    }

    void AttemptHeal()
    {
        if (mana != null)
        {
            if (!mana.ConsumeFloat(manaCost)) 
            { 
                CancelCharge(); 
                return; 
            }
        }

        if (health != null) health.Heal(healAmount);

        hasFinishedCharging = true;
        if (healthFX) healthFX.UpdateChargeFX(1f);
        if (anim != null) anim.SetBool("HealCharge", false);
        if (mana != null) mana.StopGlow();
        
        // --- XỬ LÝ ÂM THANH KHI XONG ---
        audioSource.Stop(); 
        audioSource.loop = false; 
        audioSource.pitch = 1f;   

        if (healSuccessClip != null) 
            audioSource.PlayOneShot(healSuccessClip); 

        SpawnHealEffect();
        
        // [MỚI] Hồi xong thì mở lại di chuyển ngay
        UnlockMovement();
    }

    public void CancelCharge()
    {
        if (!isCharging) return;
        
        audioSource.Stop();
        audioSource.pitch = 1f;
        audioSource.loop = false;

        ResetHealState();
        
        // [MỚI] Hủy gồng thì mở lại di chuyển
        UnlockMovement();
    }

    public void SpawnHealEffect()
    {
        if (healthFX) healthFX.HealImpactFX();
        
        // Không reset isCharging ở đây ngay, để hàm Update xử lý nốt frame cuối
        // Nhưng logic gốc của bạn reset ở đây cũng ổn, tôi giữ nguyên logic biến số
        isCharging = false;
        hasFinishedCharging = false;
        chargeTimer = 0;
    }

    public void ResetHealState()
    {
        isCharging = false;
        hasFinishedCharging = false;
        chargeTimer = 0;
        if (anim != null) anim.SetBool("HealCharge", false);
        if (mana != null) mana.StopGlow();
        if (healthFX != null) healthFX.CancelChargeFX();
    }

    // [MỚI] Hàm mở khóa di chuyển
    void UnlockMovement()
    {
        if (movementScript != null) 
        {
            movementScript.enabled = true;
        }
    }
}