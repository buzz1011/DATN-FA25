using UnityEngine;

public class DamageObject : MonoBehaviour
{
    public int damage = 1;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            
            other.GetComponent<PlayerHealth>()?.TakeDamage(damage);
        }

        if (other.CompareTag("Boss"))
        {
            other.GetComponent<HealMiniBoss1>()?.TakeDamage(damage);
            other.GetComponent<EnemyHealth>()?.TakeDamage(damage);

        }
        if (other.CompareTag("Enemy"))
        {
            other.GetComponent<HealMiniBoss1>()?.TakeDamage(damage);
            other.GetComponent<EnemyHealth>()?.TakeDamage(damage);

        }
    }

}
