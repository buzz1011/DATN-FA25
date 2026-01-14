using UnityEngine;

public class BossControllerGate : MonoBehaviour
{
    public GateController gate;
    private bool isDead = false;

    public void TakeDamage(int damage)
    {
        // ví dụ: nếu máu boss <= 0
        if (!isDead)
        {
            // ... code trừ máu ở đây ...
            // nếu chết:
            Die();
        }
    }

    void Die()
    {
        isDead = true;
        gate.LiftGate(); // khi boss chết → mở cổng
    }
}
