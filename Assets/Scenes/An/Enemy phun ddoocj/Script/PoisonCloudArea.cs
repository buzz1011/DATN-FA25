using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class PoisonCloudArea : MonoBehaviour
{
    [Header("Damage")]
    public int damage = 10;
    public string playerTag = "Player";

    [Header("Khói hoạt động")]
    public float activeTime = 0.8f;   // khói tồn tại bao lâu mỗi lần phun

    [Header("Knockback khi dính khói")]
    public float knockbackForce = 6f;   // lực hất ngang
    public float knockUpForce = 2f;     // lực hất lên
    public bool resetVelocity = true;   // có reset vận tốc của player trước khi hất không

    Collider2D _col;
    ParticleSystem _ps;

    void Awake()
    {
        _col = GetComponent<Collider2D>();
        _ps = GetComponentInChildren<ParticleSystem>();

        if (_col != null)
            _col.enabled = false;   // ban đầu tắt collider

        if (_ps != null)
            _ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    // Hàm này cây nấm gọi mỗi lần phun
    public void Activate()
    {
        StopAllCoroutines();
        StartCoroutine(Co_Activate());
    }

    IEnumerator Co_Activate()
    {
        if (_ps != null)
            _ps.Play();

        if (_col != null)
            _col.enabled = true;

        yield return new WaitForSeconds(activeTime);

        if (_col != null)
            _col.enabled = false;
    }

    void OnTriggerEnter2D(Collider2D other)
{
    if (!other.CompareTag(playerTag))
        return;

    // --- Trừ máu ---
    var hp = other.GetComponent<PlayerHealth>();
    if (hp != null)
    {
        hp.TakeDamage(damage);
    }

    // --- Hất văng Player ra ---
    Rigidbody2D rb = other.attachedRigidbody;
    if (rb != null)
    {
        // Lấy hướng ngang: nếu Player ở bên phải khói → đẩy sang phải, bên trái → đẩy sang trái
        float dirX = other.transform.position.x - transform.position.x;
        if (Mathf.Approximately(dirX, 0f))
        {
            // Nếu trùng x luôn thì mặc định đẩy sang phải
            dirX = 1f;
        }
        dirX = Mathf.Sign(dirX);  // -1 hoặc 1

        // Tạo vector lực: ngang mạnh, lên vừa
        Vector2 knockVel = new Vector2(dirX * knockbackForce, knockUpForce);

        if (resetVelocity)
        {
            rb.linearVelocity = Vector2.zero;   // xoá vận tốc cũ cho dễ thấy knockback
        }

        // Gán trực tiếp velocity để thấy đẩy lùi rõ ràng
        rb.linearVelocity += knockVel;
        // Hoặc nếu bạn thích dùng AddForce:
        // rb.AddForce(knockVel, ForceMode2D.Impulse);
    }
}

}
