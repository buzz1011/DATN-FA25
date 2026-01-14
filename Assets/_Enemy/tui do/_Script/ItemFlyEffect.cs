using UnityEngine;
using System.Collections;

public class ItemFlyEffect : MonoBehaviour
{
    public float flyDuration = 0.5f; // Thời gian bay (giây)
    public float arcHeight = 2.0f;   // Độ cao của vòng cung

    // Hàm bắt đầu bay
    public void FlyToTarget(Transform target, System.Action onComplete)
    {
        StartCoroutine(FlyCurve(target, onComplete));
    }

    IEnumerator FlyCurve(Transform target, System.Action onComplete)
    {
        Vector3 startPos = transform.position;
        float time = 0;

        while (time < 1)
        {
            time += Time.deltaTime / flyDuration;

            // --- CÔNG THỨC BEZIER BẬC 2 (Tạo đường cong) ---
            // 1. Lấy vị trí đích hiện tại (đề phòng nhân vật di chuyển)
            Vector3 endPos = target.position;

            // 2. Tính điểm giữa (Control Point) để bẻ cong đường đi
            // Nó nằm giữa điểm đầu và điểm cuối, nhưng cao hơn một chút
            Vector3 midPoint = (startPos + endPos) / 2;
            midPoint += Vector3.up * arcHeight; 

            // 3. Tính vị trí hiện tại trên đường cong
            // Công thức: (1-t)^2 * P0 + 2(1-t)t * P1 + t^2 * P2
            Vector3 currentPos = 
                Mathf.Pow(1 - time, 2) * startPos + 
                2 * (1 - time) * time * midPoint + 
                Mathf.Pow(time, 2) * endPos;

            transform.position = currentPos;
            
            // Tùy chọn: Làm item nhỏ dần khi bay
            transform.localScale = Vector3.Lerp(Vector3.one, Vector3.zero, time);

            yield return null;
        }

        // Bay xong thì gọi hàm hoàn tất (để cộng tiền/skill)
        onComplete?.Invoke();
        
        // Tự hủy object hiệu ứng
        Destroy(gameObject);
    }
}