using UnityEngine;
using System.Collections;

public class PillarStoneItem : MonoBehaviour
{
    [Header("Auto find UI by Tag")]
    [SerializeField] private string uiTag = "StoneUI";

    [Header("Fly Effects")]
    [Tooltip("Thời gian bay")]
    [SerializeField] private float flyDuration = 0.6f; // Tăng lên xíu để nhìn rõ hiệu ứng

    [Tooltip("Độ cong của đường bay (số càng lớn cong càng nhiều)")]
    [SerializeField] private float curveHeight = 2.0f; 

    [Tooltip("Biểu đồ tốc độ bay (Nên để dạng Ease In - Chậm lúc đầu, nhanh lúc sau)")]
    [SerializeField] private AnimationCurve speedCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Scale Effects")]
    [Tooltip("Kích thước khi bay đến đích")]
    [SerializeField] private float targetScaleMul = 0.3f;
    [Tooltip("Hiệu ứng nảy lên trước khi bay (Scale to lên xíu để gây chú ý)")]
    [SerializeField] private float popScale = 1.5f;

    private bool collected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;

        if (other.CompareTag("Player"))
        {
            collected = true;

            // GIỮ NGUYÊN LOGIC CŨ: gọi CollectStone
            if (PillarQuestManager.Instance != null)
            {
                PillarQuestManager.Instance.CollectStone();
            }

            // Bắt đầu hiệu ứng bay
            StartCoroutine(FlyToUIThenDestroy());
        }
    }

    IEnumerator FlyToUIThenDestroy()
    {
        // 1. Setup: Tắt va chạm và vật lý
        var col = GetComponent<Collider2D>();
        if (col) col.enabled = false;

        var rb = GetComponent<Rigidbody2D>();
        if (rb) rb.simulated = false;

        // 2. Tìm điểm đến (UI)
        GameObject uiObj = GameObject.FindGameObjectWithTag(uiTag);
        Camera cam = Camera.main;
#if UNITY_6000_0_OR_NEWER
        if (cam == null) cam = FindFirstObjectByType<Camera>(FindObjectsInactive.Include);
#else
        if (cam == null) cam = FindObjectOfType<Camera>();
#endif

        if (uiObj == null || cam == null)
        {
            Destroy(gameObject);
            yield break;
        }

        Vector3 startPos = transform.position;
        Vector3 startScale = transform.localScale;

        // Tính toán vị trí đích (World Position của UI)
        Vector2 screenPos = RectTransformUtility.WorldToScreenPoint(null, uiObj.transform.position);
        float zDist = Mathf.Abs(cam.transform.position.z - startPos.z);
        Vector3 endPos = cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, zDist));
        endPos.z = startPos.z;

        // Tính toán điểm điều khiển (Control Point) để tạo đường cong
        // Điểm này nằm giữa đường đi nhưng lệch lên trên hoặc sang ngang
        Vector3 midPoint = (startPos + endPos) / 2;
        midPoint.y += curveHeight; // Lệch lên trên để tạo cung vòng
        // Nếu muốn cong ngẫu nhiên trái phải thì dùng: midPoint.x += Random.Range(-1f, 1f);

        // --- GIAI ĐOẠN 1: POP UP (Nảy lên để gây chú ý) ---
        float timer = 0f;
        float popDuration = 0.15f; // Thời gian nảy
        
        while (timer < popDuration)
        {
            timer += Time.deltaTime;
            float t = timer / popDuration;
            // Scale to lên
            transform.localScale = Vector3.Lerp(startScale, startScale * popScale, t);
            yield return null;
        }

        // --- GIAI ĐOẠN 2: BAY VÒNG CUNG (Bezier Curve) ---
        timer = 0f;
        Vector3 currentPopScale = transform.localScale; // Lấy scale hiện tại sau khi pop

        while (timer < flyDuration)
        {
            timer += Time.deltaTime;
            float linearT = Mathf.Clamp01(timer / flyDuration);
            
            // Dùng AnimationCurve để điều chỉnh độ mượt (Ease-In)
            float curvedT = speedCurve.Evaluate(linearT); 

            // Công thức Bezier bậc 2 (Quadratic Bezier) để tạo đường cong
            // P = (1-t)^2 * P0 + 2(1-t)t * P1 + t^2 * P2
            transform.position = CalculateBezierPoint(curvedT, startPos, midPoint, endPos);

            // Thu nhỏ dần về kích thước đích
            transform.localScale = Vector3.Lerp(currentPopScale, startScale * targetScaleMul, curvedT);


            yield return null;
        }

        AudioManager.Instance?.PlaySFX("ItemPickup");

        Destroy(gameObject);
    }

    // Hàm tính toán đường cong Bezier
    Vector3 CalculateBezierPoint(float t, Vector3 p0, Vector3 p1, Vector3 p2)
    {
        float u = 1 - t;
        float tt = t * t;
        float uu = u * u;
        
        Vector3 p = uu * p0; // (1-t)^2 * P0
        p += 2 * u * t * p1; // 2(1-t)t * P1
        p += tt * p2;        // t^2 * P2
        
        return p;
    }
}