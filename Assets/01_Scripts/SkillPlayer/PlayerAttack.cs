using UnityEngine;
using System.Collections;

public class PlayerAttack : MonoBehaviour
{
    [Header("Slash Effect")]
    public GameObject slashPrefab;
    
    // [MỚI] Điểm xuất hiện vệt chém (kéo GameObject rỗng vào đây)
    public Transform slashPoint; 

    // Vẫn giữ lại offset để phòng hờ bạn quên kéo point
    public float slashOffset = 1f; 
    public float slashDelay = 0.2f;

    [Header("Attack Settings")]
    public Transform attackPoint; // Điểm gây damage (hitbox)
    public float attackRadius = 1f;
    public int attackDamage = 25;
    public LayerMask enemyMask;
    public float attackCooldown = 0.5f;

    [Header("Hit Effect")]
    public GameObject hitEffectPrefab;

    [Header("Mana Settings")]
    public float manaGainPerHit = 0.5f;
    public float manaGainCooldownPerEnemy = 0.5f;

    private bool facingRight = true;
    private Animator animator;
    private float cooldownTimer = 0f;
    private PlayerMana playerMana;

    private bool damageDealtThisAttack = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        playerMana = GetComponent<PlayerMana>();
    }

    void Update()
    {
        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
            return;
        }

        if (Input.GetKeyDown(KeyCode.J))
            Attack();
    }

    void Attack()
    {
        damageDealtThisAttack = false;

        // if (animator) animator.SetTrigger("Attack");

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX("Attack");

        StartCoroutine(SpawnSlashAfterDelay());
        cooldownTimer = attackCooldown;
    }

    IEnumerator SpawnSlashAfterDelay()
    {
        yield return new WaitForSeconds(slashDelay);

        // --- [LOGIC MỚI] XÁC ĐỊNH VỊ TRÍ SLASH ---
        Vector3 spawnPos;

        if (slashPoint != null)
        {
            // Nếu đã gán slashPoint, lấy vị trí của nó
            spawnPos = slashPoint.position;
        }
        else
        {
            // Nếu chưa gán, dùng công thức cũ (tính toán offset)
            spawnPos = transform.position + (facingRight ? Vector3.right : Vector3.left) * slashOffset;
        }
        // -----------------------------------------

        if (slashPrefab != null)
        {
            GameObject slash = Instantiate(slashPrefab, spawnPos, Quaternion.identity);
            
            // Xoay vệt chém nếu đang quay trái
            if (!facingRight) 
            {
                slash.transform.Rotate(0f, 180f, 0f);
            }
        }

        DealDamageEvent();
    }

    public void DealDamageEvent()
    {
        if (damageDealtThisAttack) return;
        damageDealtThisAttack = true;

        Vector3 center = (attackPoint != null) ? attackPoint.position : transform.position;

        Collider2D[] enemiesHit = Physics2D.OverlapCircleAll(center, attackRadius, enemyMask);
        if (enemiesHit == null || enemiesHit.Length == 0) return;

        foreach (Collider2D enemyCol in enemiesHit)
        {
            if (enemyCol == null) continue;

            EnemyHealth enemyHealth = enemyCol.GetComponentInParent<EnemyHealth>();
            if (enemyHealth != null) enemyHealth.TakeDamage(attackDamage, this.gameObject);

            BossMap1Health boss = enemyCol.GetComponentInParent<BossMap1Health>();
            if (boss != null) boss.TakeDamage(attackDamage, this.gameObject);

            HealMiniBoss1 miniBoss = enemyCol.GetComponentInParent<HealMiniBoss1>();
            if (miniBoss != null) miniBoss.TakeDamage(attackDamage);

            HealthBossFinal HealthBossFinal = enemyCol.GetComponentInParent<HealthBossFinal>();
            if (HealthBossFinal != null) HealthBossFinal.TakeDamage(attackDamage);

            HealthBossFinal2 HealthBossFinal2 = enemyCol.GetComponentInParent<HealthBossFinal2>();
            if (HealthBossFinal2 != null) HealthBossFinal2.TakeDamage(attackDamage);

            if (hitEffectPrefab != null)
            {
                Destroy(Instantiate(hitEffectPrefab, enemyCol.transform.position, Quaternion.identity), 1f);
            }

            EnemyControl2 ec = enemyCol.GetComponentInParent<EnemyControl2>();
            if (ec != null) ec.StopMoveForKnockback(0.4f);

            EnemyManaStamp stamper = enemyCol.GetComponent<EnemyManaStamp>();
            if (stamper == null) stamper = enemyCol.gameObject.AddComponent<EnemyManaStamp>();

            EnemyHealthBoss EnemyHealthBoss = enemyCol.GetComponentInParent<EnemyHealthBoss>();
            if (EnemyHealthBoss != null) EnemyHealthBoss.TakeDamage(attackDamage, this.gameObject);

            if (Time.time >= stamper.nextManaTime)
            {
                if (playerMana != null)
                {
                    playerMana.RestoreMana(manaGainPerHit);
                    playerMana.StartGlow();
                }
                stamper.nextManaTime = Time.time + manaGainCooldownPerEnemy;
            }
        }
    }

    public void SetFacingDirection(bool isFacingRight)
    {
        facingRight = isFacingRight;
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 center = (attackPoint != null) ? attackPoint.position : transform.position;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(center, attackRadius);

        // Vẽ thêm cái điểm Slash để dễ nhìn trong Editor
        if (slashPoint != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(slashPoint.position, 0.2f);
        }
    }
}

// KHÔNG ĐỤNG TỚI
public class EnemyManaStamp : MonoBehaviour
{
    public float nextManaTime = 0f;
}