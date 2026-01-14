using UnityEngine;
using System.Collections;
using Unity.Cinemachine;

public class PlayerParrySkill : MonoBehaviour
{
    [Header("Cai dat Co ban")]
    public KeyCode parryKey = KeyCode.K;
    public float parryCooldown = 1f;
    public float parryRadius = 1.2f;
    public Transform parryPoint;
    public LayerMask enemyAttackLayer;

    [Header("Hieu ung Thanh cong")]
    public GameObject successVfxPrefab;
    public float manaRestoreAmount = 2f;

    [Header("Luc Phan hoi (Knockback)")]
    // Thay vi Force, gio ta dung toc do truc tiep (Velocity)
    public float knockbackSpeed = 15f; // Tang so nay len (vd: 15 hoac 20)

    [Header("Hit Stop (Khung hinh)")]
    // Dung han thoi gian lai se luc hon la tua cham
    public float freezeDuration = 0.15f; // Thoi gian dung hinh (0.1 -> 0.15 la dep)

    [Header("Rung Camera")]
    public float shakeForce = 2f; // Tang len 2 hoac 3

    // TRANG THAI
    private bool isParryWindowOpen = false;
    private float cooldownTimer = 0f;
    private bool parrySuccessful = false;

    // KET NOI
    private Animator anim;
    private PlayerHealth health;
    private PlayerMana mana;
    private Rigidbody2D rb;
    private CinemachineImpulseSource impulseSource;

    void Start()
    {
        anim = GetComponent<Animator>();
        health = GetComponent<PlayerHealth>();
        mana = GetComponent<PlayerMana>();
        rb = GetComponent<Rigidbody2D>();
        impulseSource = GetComponent<CinemachineImpulseSource>();
    }

    void Update()
    {
        if (cooldownTimer > 0) cooldownTimer -= Time.deltaTime;

        if (Input.GetKeyDown(parryKey) && cooldownTimer <= 0 && !health.isDead)
        {
            AudioManager.Instance.PlaySFX("Parry");
            anim.SetTrigger("Parry");
            cooldownTimer = parryCooldown;
            parrySuccessful = false;
        }

        if (isParryWindowOpen && !parrySuccessful)
        {
            CheckForEnemyAttacks();
        }
    }

    // --- ANIMATION EVENTS ---
    public void OpenParryWindow() { isParryWindowOpen = true; }
    public void CloseParryWindow() { isParryWindowOpen = false; }

    void CheckForEnemyAttacks()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(parryPoint.position, parryRadius, enemyAttackLayer);
        foreach (Collider2D hit in hits)
        {
            OnParrySuccess();
            return;
        }
    }

    void OnParrySuccess()
    {
        parrySuccessful = true;
        isParryWindowOpen = false;
        Debug.Log("PARRY SUCCESS!");

        // 1. VFX
        if (successVfxPrefab != null) Instantiate(successVfxPrefab, parryPoint.position, Quaternion.identity);
        AudioManager.Instance.PlaySFX("ParrySuccess");
        
        // 2. Bat tu & Hoi Mana
        if (health != null) health.SetInvincible(0.5f);
        if (mana != null) mana.RestoreMana(manaRestoreAmount);

        // 3. DAY LUI "GAT" HON (Dung Velocity thay vi AddForce)
        if (TryGetComponent<Movement>(out var movement))
        {
            // Dung di chuyen lau hon xiu de cam nhan luc day
            movement.StopMoveForKnockback(0.2f); 
        }

        if (rb != null)
        {
            float recoilDirection = transform.localScale.x > 0 ? -1f : 1f;
            
            // Unity 6: rb.linearVelocity. Unity cu: rb.velocity
            // Gan thang van toc = bay tuc thi (Snappy)
            rb.linearVelocity = new Vector2(recoilDirection * knockbackSpeed, 0f); 
        }

        // 4. RUNG CAMERA
        if (impulseSource != null)
        {
            // Reset van toc rung cu de rung cai moi manh hon
            impulseSource.GenerateImpulseWithForce(shakeForce); 
        }

        // 5. HIT STOP (Dung hinh thay vi Slow Mo)
        StartCoroutine(HitStopRoutine());
    }

    IEnumerator HitStopRoutine()
    {
        // Dung thoi gian hoan toan
        Time.timeScale = 0f; 
        
        // Cho bang thoi gian thuc (Realtime)
        yield return new WaitForSecondsRealtime(freezeDuration);
        
        // Tra lai binh thuong
        Time.timeScale = 1f;
    }

    void OnDrawGizmosSelected()
    {
        if (parryPoint != null)
        {
            Gizmos.color = isParryWindowOpen ? Color.red : Color.yellow;
            Gizmos.DrawWireSphere(parryPoint.position, parryRadius);
        }
    }
}