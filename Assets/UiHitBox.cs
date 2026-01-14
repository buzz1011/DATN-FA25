using UnityEngine;

public class UiHitBox : MonoBehaviour
{
    public BoxCollider2D attackCollider;
    public BoxCollider2D attackCollider2;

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
