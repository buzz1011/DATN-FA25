using UnityEngine;

public class BossAttackCollider : MonoBehaviour
{
    public BoxCollider2D attackCollider;
    public CapsuleCollider2D attackCollider2;

    private void Start()
    {
        attackCollider.enabled = false;
        attackCollider2.enabled = false;
    }

    public void EnableAttack()
    {
        attackCollider.enabled = true;
        attackCollider2.enabled = true;
    }

    public void DisableAttack()
    {
        attackCollider.enabled = false;
        attackCollider2.enabled = false;
    }
}
