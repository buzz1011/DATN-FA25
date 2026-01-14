using UnityEngine;
using TMPro;

// ----------------------------------------------------------------------
// SoulOrbFX: Hiệu ứng Soul (hạt năng lượng) bay về Player để hồi Soul.
// - Spawn khi Enemy trúng đòn hoặc bị tiêu diệt (do AbsorbManager gọi)
// - Tìm đến Player (target) theo đường xoắn ốc
// - Khi chạm Player → tăng Soul + popup số Soul
//
// Kết nối:
// - EnergyAbsorbManager.cs: cung cấp target + gọi OnOrbAbsorbed()
// - PopupText (TextMeshPro): hiển thị số Soul nhận được
// ----------------------------------------------------------------------

public class SoulOrbFX : MonoBehaviour
{
    public Transform target;         // Mục tiêu để Soul bay về (vị trí UI hoặc player transform)
    public GameObject popupPrefab;   // Prefab hiển thị số Soul tăng thêm
    public int popupValue = 1;       // Số Soul hiển thị trên popup

    [Header("Movement")]
    public float speed = 12f;        // Tốc độ hút Soul về Player
    public float spiralRadius = 1.2f; // Bán kính quỹ đạo xoắn ốc
    public float rotateSpeed = 900f; // Tốc độ xoay (độ/giây)
    public float lifeTime = 2f;      // Thời gian di chuyển trước khi biến mất nếu chưa chạm Player

    private float timer;             // Đếm thời gian sống của Soul Orb
    private Vector3 startOffset;     // Offset ngẫu nhiên tạo chuyển động xoắn
    private EnergyAbsorbManager absorb; // Quản lý UI linh hồn & hiệu ứng khi hấp thụ

    // Khởi tạo Soul Orb từ AbsorbManager lúc spawn
    public void Init(Transform tgt, EnergyAbsorbManager manager, int value)
    {
        target = tgt;        // Player UI vị trí hút Soul
        absorb = manager;    // Gọi lại để tăng UI hiệu ứng
        popupValue = value;  // Số Soul hiển thị
    }

    void Start()
    {
        // Random vị trí ban đầu trong hình cầu → tạo cảm giác tự nhiên
        startOffset = Random.insideUnitSphere * spiralRadius;
        startOffset.z = 0f; // Game 2D nên khoá Z

        // Bắt đầu rất nhỏ → thu hút khi bay đến gần Player hơn
        transform.localScale = Vector3.one * 0.12f;
    }

    void Update()
    {
        // Nếu Player biến mất (ví dụ chết) → hủy luôn
        if (!target)
        {
            Destroy(gameObject);
            return;
        }

        timer += Time.deltaTime;
        float t = timer / lifeTime;  // 0→1 theo thời gian sống

        // Công thức tăng lực hút theo thời gian → càng gần càng hút mạnh
        float pull = Mathf.Pow(t, 1.4f);

        // Vector hướng đến mục tiêu
        Vector3 dir = (target.position - transform.position).normalized;

        // Di chuyển đến mục tiêu
        Vector3 center = transform.position + dir * speed * pull * Time.deltaTime;

        // Giảm dần bán kính xoắn cho đến khi ổn định
        float currentRadius = spiralRadius * (1 - t);

        // Tạo chuyển động xoắn ốc quanh trục Z
        startOffset = Quaternion.Euler(0, 0, rotateSpeed * Time.deltaTime)
                    * startOffset.normalized * currentRadius;

        // Cập nhật vị trí thực → xoắn + bị hút
        transform.position = center + startOffset;

        // Thu nhỏ dần khi đến gần mục tiêu → đẹp hơn khi hấp thụ vào Soul UI
        transform.localScale = Vector3.Lerp(transform.localScale,
                                            Vector3.zero,
                                            Time.deltaTime * 6f);

        // Nếu chạm vào Player → hấp thụ
        if (Vector3.Distance(transform.position, target.position) < 0.2f)
        {
            // Gọi hiệu ứng UI Soul sáng lên
            absorb?.OnOrbAbsorbed(1f);

            // Hiện số Soul nhận được
            if (popupPrefab)
            {
                var p = Instantiate(popupPrefab,
                    target.position + Vector3.up * 0.4f,
                    Quaternion.identity);

                p.GetComponent<TMP_Text>().text = "+" + popupValue;
            }

            // Trễ 1 chút để hiệu ứng được nhìn thấy → rồi hủy
            Destroy(gameObject, 0.05f);
        }
    }
}
