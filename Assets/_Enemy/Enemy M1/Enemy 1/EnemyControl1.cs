using UnityEngine;
using System.Collections;
public class EnemyControl1 : MonoBehaviour
{
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float speed = 2f; //tốc độ di chuyển
    [SerializeField] private float knockbackForce = 5f; // lực đẩy lùi khi va chạm với Player
    [SerializeField] private Animator animator;
    [SerializeField] private float hitCooldownTime = 1f; // Thời gian miễn nhiễm sau khi bị va chạm 
    [SerializeField] private float khiendowTime = 3f;
    [SerializeField] private float hpEnemy = 20f;
    [SerializeField] private float timeDestroy = 5f;
    private bool canBeHit = true;
    private bool isHit = false;
    private Transform currentTarget;
    private int hitDameTriggerHash;
    private int khienTankHash;
    private int dieHash;


    void Start()
    {
        currentTarget = pointA; // Bắt đầu di chuyển về điểm A
        hitDameTriggerHash = Animator.StringToHash("hitDame");
        khienTankHash = Animator.StringToHash("khien");
        dieHash = Animator.StringToHash("die");
    }


    void FixedUpdate()
    {
        if (currentTarget == null) return;
        if (isHit) return;

        float horizontalDirection = Mathf.Sign(currentTarget.position.x - rb.position.x);
        float horizontalVelocity = horizontalDirection * speed;
        float verticalVelocity = rb.linearVelocity.y;
        rb.linearVelocity = new Vector2(horizontalVelocity, verticalVelocity);

        // Kiểm tra khoảng cách đến mục tiêu hiện tại theo chiều ngang
        if (Mathf.Abs(transform.position.x - currentTarget.position.x) < 0.9f)
        {
            if (currentTarget == pointB)
                currentTarget = pointA;
            else
                currentTarget = pointB;
        }

        if (horizontalDirection > 0)
            transform.localScale = new Vector3(-1, 1, 1);
        else if (horizontalDirection < 0)
            transform.localScale = new Vector3(1, 1, 1);

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("Player") && canBeHit)
        {
            canBeHit = false;
            StartCoroutine(HitCooldown());
            TakeDamage(10f, collision.transform);
        }
    }

    public void TakeDamage(float damage, Transform attacker)
    {
        if (canBeHit) return; // Nếu đang trong trạng thái bị đánh thì không nhận thêm dame
        isHit = true;

        StartCoroutine(Khiendow());

        hpEnemy -= damage;
        Debug.Log("Enemy HP: " + hpEnemy);

        // animator.SetTrigger(hitDameTriggerHash);
        animator.SetBool(khienTankHash, true);

        // Áp dụng lực đẩy lùi
        rb.linearVelocity = Vector2.zero;
        Vector2 knockbackDirection = (transform.position - attacker.position).normalized;
        rb.AddForce(knockbackDirection * knockbackForce, ForceMode2D.Impulse);

        SetStaticBody(); //sau khi bị đẩy lùi thì khóa lại, không cho player đẩy

        if (hpEnemy <= 0)
        {
            Die();
        }
    }

    // Coroutine để đếm ngược thời gian cooldown
    private IEnumerator HitCooldown()
    {
        yield return new WaitForSeconds(hitCooldownTime);
        canBeHit = true;
    }
    private IEnumerator Khiendow()
    {
        yield return new WaitForSeconds(khiendowTime);
        isHit = false;
        animator.SetBool(khienTankHash, false);
    }

    [System.Obsolete]
    public void Die()
    {
        StopAllCoroutines(); // dừng tất cả coroutine đang chạy để k lỗi
        animator.SetTrigger(dieHash);
        rb.linearVelocity = Vector2.zero;
        rb.isKinematic = true; // Tắt vật lý để tránh va chạm
        GetComponent<Collider2D>().enabled = false;
        this.enabled = false;
        Destroy(gameObject, timeDestroy);
    }



    //cập nhật âm thanh


    //thêm hiệu ứng khi bị đánh


    //khóa tránh bị đẩy lùi liên tục khi chạm vào player
    public void SetStaticBody()
    {
        StartCoroutine(StartStaticBody(1f));
        StartCoroutine(EndStaticBody(khiendowTime));
    }

    private IEnumerator EndStaticBody(float delay)
    {
        yield return new WaitForSeconds(delay);
        rb.bodyType = RigidbodyType2D.Kinematic;
    }
    private IEnumerator StartStaticBody(float delay)
    {
        yield return new WaitForSeconds(delay);
        rb.bodyType = RigidbodyType2D.Static;
    }



    //quái 1 gồm: di chuyển, bị đánh, chết, phòng thủ. 
    //khi va chạm/bị đánh với player thì player bị đẩy lùi và -10 hp, đồng thời chuyển trạng thái phòng thủ
    //miễn dame trong 0.5s, biến mất sau 5s

    // cơ chế là khi quái bị đánh lần đầu thì sẽ bị đẩy lùi + chuyển trạng thái phòng thủ + miễn dame trong x giây, lần đánh 2 quái sẽ chết
}