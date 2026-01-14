using System.Collections;
using UnityEngine;

public class EnemyHealthS5 : MonoBehaviour
{
    [Header("Cài đặt Máu")]
    [SerializeField] private float maxHealth = 3f;
    [SerializeField] private Animator animator;
    [SerializeField] private OptimizedEnemyAI2D enemyAI;
    [SerializeField] private float destroyDelay = 1f;
    private int dieTriggerHash;
    [SerializeField] private float currentHealth;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        dieTriggerHash = Animator.StringToHash("die");
    }

    public void TakeDamage(float damageAmount)
    {
        if (currentHealth <= 0 || isDead)
            return;

        currentHealth -= damageAmount;
        Debug.Log(gameObject.name + " nhận " + damageAmount + " sát thương. Máu còn lại: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
            StartCoroutine(DestroyAfterDelay());
        }
    }

    private void Die()
    {

        animator.SetTrigger(dieTriggerHash);
        isDead = true;
        if (enemyAI != null)
        {
            enemyAI.enabled = false; // Vô hiệu hóa AI
        }
        // Vô hiệu hóa collider để tránh va chạm sau khi chết
        Collider2D collider = GetComponent<Collider2D>();
        if (collider != null)
        {
            collider.enabled = false;
        }
        // Vô hiệu hóa Rigidbody2D để tránh bị ảnh hưởng bởi vật lý
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.linearVelocity = Vector2.zero; // Dừng mọi chuyển động
        }

    }

    IEnumerator DestroyAfterDelay()
    {
        yield return new WaitForSeconds(destroyDelay);
        Destroy(gameObject);
    }


}