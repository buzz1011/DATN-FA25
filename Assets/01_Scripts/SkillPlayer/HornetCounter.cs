using UnityEngine;
using System.Collections;

public class HornetCounter : MonoBehaviour
{
    [Header("Parry Settings")]
    public float parryWindow = 0.25f;            // thời gian phản đòn có hiệu lực
    public int counterDamage = 30;
    public float counterKnockback = 12f;

    [Header("References")]
    public Animator anim;
    public Collider2D parryHitbox;               // collider parry riêng

    private bool parryActive = false;

    void Start()
    {
        parryHitbox.enabled = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.L) && !parryActive)
        {
            StartCoroutine(ParryRoutine());
        }
    }

    IEnumerator ParryRoutine()
    {
        parryActive = true;
        anim.SetTrigger("ParryStart");

        parryHitbox.enabled = true;       // bật vùng phản đòn
        yield return new WaitForSeconds(parryWindow);
        parryHitbox.enabled = false;

        parryActive = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!parryActive) return;

        // phản enemy melee
        if (other.CompareTag("Enemy"))
        {
            anim.SetTrigger("ParrySuccess");

            var hp = other.GetComponent<EnemyHealth1>();
            if (hp) hp.TakeDamage(counterDamage);

            var rb = other.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 dir = (other.transform.position - transform.position).normalized;
                rb.linearVelocity = dir * counterKnockback;
            }
        }

        // phản projectile (bắn ngược về hướng người chơi đang nhìn)
        if (other.CompareTag("Projectile"))
        {
            anim.SetTrigger("ParrySuccess");

            var rb = other.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                float face = Mathf.Sign(transform.root.localScale.x);
                rb.linearVelocity = new Vector2(face, 0.35f).normalized * 18f;
            }

            other.tag = "PlayerProjectile"; // để nhằm vào enemy
        }
    }
}
