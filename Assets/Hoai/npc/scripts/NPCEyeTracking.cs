using UnityEngine;

public class NPCEyeTracking : MonoBehaviour
{
    [Header("Thành phần bắt buộc")]
    public Transform eyeSprite;   // Kéo cái hình con mắt vào đây
    public Transform eyeAnchor;   // Kéo cái Empty GameObject (Mốc) vào đây

    [Header("Cài đặt")]
    public float detectionRange = 10f;
    public float eyeRadius = 0.15f; // Bán kính tròng mắt được phép di chuyển
    public float smoothSpeed = 20f; // Tốc độ liếc

    private Transform player;

    void Start()
    {
        // Tìm Player
        
    }

    void Update()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
        if (eyeSprite == null || eyeAnchor == null || player == null) return;

        // 1. Mặc định đích đến là tâm hốc mắt (Mốc)
        Vector3 targetPos = eyeAnchor.position;

        // 2. Tính khoảng cách
        float distance = Vector2.Distance(eyeAnchor.position, player.position);

        if (distance < detectionRange)
        {
            // 3. Tính hướng từ MỐC tới Player (Theo hệ tọa độ thế giới)
            Vector3 direction = player.position - eyeAnchor.position;
            
            // Chỉ lấy phương ngang (World X), triệt tiêu độ cao (World Y)
            // Điều này đảm bảo mắt chỉ chạy ngang màn hình, không chạy lên xuống
            direction.y = 0; 
            direction.z = 0;

            // 4. Giới hạn khoảng cách (Clamp)
            // Cộng hướng đã giới hạn vào vị trí MỐC
            targetPos = eyeAnchor.position + Vector3.ClampMagnitude(direction, eyeRadius);
        }

        // 5. Di chuyển con mắt thật tới vị trí tính toán
        eyeSprite.position = Vector3.Lerp(eyeSprite.position, targetPos, Time.deltaTime * smoothSpeed);
    }

    // Vẽ gizmos để bạn thấy cái vùng giới hạn của mắt
    private void OnDrawGizmos()
    {
        if (eyeAnchor != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(eyeAnchor.position, eyeRadius);
        }
    }
}