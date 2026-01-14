using UnityEngine;
using System.Collections;

public class ExplosiveCrate : MonoBehaviour
{
    [Header("Cấu hình Nổ")]
    public float timeToExplode = 2.0f;   
    public float explosionRadius = 2.0f; 
    public int damage = 30;              

    [Header("Cấu hình Rung Lắc")]
    public float shakeMin = 0.05f;       
    public float shakeMax = 0.2f;        

    [Header("VFX & SFX")]
    public GameObject explosionVFX;    
    public GameObject khoiVFX;  

    // Biến nội bộ
    private Vector3 originalPos;
    private Coroutine explosionCoroutine;
    private Coroutine cancelCoroutine; // Biến mới để quản lý việc hủy
    private bool hasExploded = false;
    private SpriteRenderer spriteRenderer;
    private Collider2D boxCollider;

    void Start()
    {
        originalPos = transform.position;
        spriteRenderer = GetComponent<SpriteRenderer>();
        boxCollider = GetComponent<Collider2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (hasExploded) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            // Nếu đang trong thời gian chờ hủy -> Hủy lệnh hủy ngay!
            // (Nghĩa là player chỉ bị nảy nhẹ chứ chưa rời đi thật)
            if (cancelCoroutine != null)
            {
                StopCoroutine(cancelCoroutine);
                cancelCoroutine = null;
                return; // Giữ nguyên bộ đếm nổ, không reset
            }

            // Nếu chưa đếm nổ thì bắt đầu đếm
            if (explosionCoroutine == null)
            {
                explosionCoroutine = StartCoroutine(PrepareExplosionRoutine());
            }
        }

        
    }

    //kiểm tra nếu va chạm với tag Shield thì hiện vfx khói và hủy nổ, Shield không có istrigger
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasExploded) return;

        if (collision.gameObject.CompareTag("Shield"))
        {
            // Hiện VFX khói
            if (khoiVFX != null) Instantiate(khoiVFX, transform.position, Quaternion.identity);

            //xóa gameobject
            Destroy(gameObject);

            
        }
    }


    private void OnCollisionExit2D(Collision2D collision)
    {
        if (hasExploded) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            // Thay vì hủy ngay lập tức, ta chờ 0.1s xem sao
            if (cancelCoroutine == null)
            {
                cancelCoroutine = StartCoroutine(CancelExplosionWithDelay());
            }
        }
    }

    // --- LOGIC MỚI: CHỜ MỘT CHÚT TRƯỚC KHI HỦY ---
    IEnumerator CancelExplosionWithDelay()
    {
        // Chờ 0.1 giây (Thời gian ân hạn)
        yield return new WaitForSeconds(0.1f);

        // Nếu sau 0.1s mà player không chạm lại -> Lúc này mới hủy thật
        if (explosionCoroutine != null)
        {
            StopCoroutine(explosionCoroutine);
            explosionCoroutine = null;
        }

        // Trả về vị trí cũ
        transform.position = originalPos;
        if (spriteRenderer != null) spriteRenderer.color = Color.white;
        
        cancelCoroutine = null;
    }

    IEnumerator PrepareExplosionRoutine()
    {
        float timer = 0f;

        while (timer < timeToExplode)
        {
            timer += Time.deltaTime;
            float progress = timer / timeToExplode;
            
            // Rung lắc
            float currentShakeStrength = Mathf.Lerp(shakeMin, shakeMax, progress);
            Vector3 randomOffset = (Vector3)Random.insideUnitCircle * currentShakeStrength;
            transform.position = originalPos + randomOffset;

            // Đổi màu đỏ dần
            if (spriteRenderer != null)
            {
                spriteRenderer.color = Color.Lerp(Color.white, Color.red, progress);
            }

            yield return null; 
        }

        Explode();
    }

    void Explode()
    {
        hasExploded = true;
        if (explosionVFX != null) Instantiate(explosionVFX, transform.position, Quaternion.identity);

        if (spriteRenderer != null) spriteRenderer.enabled = false;
        if (boxCollider != null) boxCollider.enabled = false;

        Collider2D[] objectsHit = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
        foreach (Collider2D obj in objectsHit)
        {
            if (obj.CompareTag("Player"))
            {
                // Tìm script máu (Hỗ trợ cả tên cũ và mới)
                var stats = obj.GetComponent<PlayerHealth>();
                if (stats != null) stats.TakeDamage(damage);
                else 
                {
                    // Đề phòng bạn dùng tên script khác
                    var health = obj.GetComponent<PlayerHealth>(); 
                    if (health != null) health.TakeDamage(damage);
                }
            }
        }
        Destroy(gameObject, 1.0f);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}