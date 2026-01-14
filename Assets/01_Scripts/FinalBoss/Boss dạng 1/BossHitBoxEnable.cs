using UnityEngine;

public class BossHitBoxEnable : MonoBehaviour
{
    public BoxCollider2D attackCollider;
    public BoxCollider2D attackCollider2;
    public BoxCollider2D attackCollider3;
    private void Start()
    {
        attackCollider.enabled = false;
        attackCollider2.enabled = false;
        attackCollider3.enabled = false;
    }

    public void EnableAttack()
    {
        attackCollider.enabled = true;
        attackCollider2.enabled = true;
        attackCollider3.enabled = true;
    }

    public void DisableAttack()
    {
        attackCollider.enabled = false;
        attackCollider2.enabled = false;
        attackCollider3.enabled = false;

    }
}
