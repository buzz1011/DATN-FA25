using UnityEngine;

public class MG3_FallZone : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D col)
    {
        MG3_EnemyGuard enemy = col.GetComponent<MG3_EnemyGuard>();
        if (enemy != null)
            enemy.FallAndDie();
    }
}
