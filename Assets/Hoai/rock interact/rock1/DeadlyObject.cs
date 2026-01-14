using UnityEngine;
using System.Collections; 

public class DeadlyObject : MonoBehaviour
{
    [Tooltip("Tag của các object được xem là mặt đất.")]
    public string groundTag = "Ground";
    
    [Tooltip("Thời gian (giây) chờ trước khi vật này trở nên nguy hiểm.")]
    public float armingTime = 0.5f; 

    // [MỚI] Biến mới để bạn tùy chỉnh thời gian chờ trước khi hủy
    [Tooltip("Thời gian (giây) chờ sau khi chạm đất trước khi bị phá hủy.")]
    public float destroyDelayAfterLand = 2f; 

    private bool hasLanded = false;
    private bool isArmed = false; 
    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        StartCoroutine(ArmRoutine());
    }

    private IEnumerator ArmRoutine()
    {
        yield return new WaitForSeconds(armingTime);
        isArmed = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Nếu đã hạ cánh (và đang chờ hủy) thì không làm gì cả
        if (hasLanded) return;

        // 1. Ưu tiên kiểm tra va chạm với Mặt đất
        if (collision.gameObject.CompareTag(groundTag))
        {
            Land(); // Gọi hàm hạ cánh đã được cập nhật
            return; 
        }

        // 2. Nếu va chạm với Player (và đã "kích hoạt")
        if (isArmed && collision.gameObject.CompareTag("Player"))
        {
            if (rb.linearVelocity.y < -0.1f) 
            {
                Debug.Log("Player bị đè chết!");
                // Gọi hàm xử lý chết của Player ở đây
                // collision.gameObject.GetComponent<PlayerHealth>().Die();
            }
        }
    }

    private void Land()
    {
        // 1. Đánh dấu là đã hạ cánh
        hasLanded = true;
        Debug.Log("Đá đã chạm đất. Sẽ bị phá hủy sau " + destroyDelayAfterLand + "s.");

        // 2. Chuyển thành Static (để nó ngừng di chuyển)
        rb.bodyType = RigidbodyType2D.Static; 
        
        // 3. [THÊM LẠI] Tắt va chạm để Player có thể đi xuyên qua
        // Đây chính là dòng code trong code cũ của bạn
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = false;
        }

        // 4. Tắt script này đi để tiết kiệm hiệu năng
        this.enabled = false; 
        
        // 5. Hẹn giờ phá hủy đối tượng
        Destroy(gameObject, destroyDelayAfterLand);
    }
}