using UnityEngine;

public class FallingRocks : MonoBehaviour
{
    public int damage = 20;
    public float lifeTime = 4f;

    void Start() => Destroy(gameObject, lifeTime);

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            col.GetComponent<PlayerHealth>()?.TakeDamage(damage);
        }
    }
}
