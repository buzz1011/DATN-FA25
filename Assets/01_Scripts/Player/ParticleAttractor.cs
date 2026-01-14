using UnityEngine;

// ----------------------------------------------------------------------
// ParticleAttractor:
// Hiệu ứng hạt Soul quay quanh Player như vòng aura khi đủ Soul,
// hoặc khi đang tập trung heal.
//
// Vai trò:
// - Điều khiển vị trí từng particle để xoay quanh Player
// - Duy trì khoảng cách nhất định (orbitRadius)
// - Tạo hiệu ứng vòng sáng sống động quanh nhân vật
//
// KẾT NỐI:
// - Player (target) cung cấp vị trí làm tâm xoay
// - Dùng cùng hệ thống hiệu ứng Soul (SoulOrbFX, EnergyAbsorbManager)
// ----------------------------------------------------------------------

[RequireComponent(typeof(ParticleSystem))]
public class ParticleAttractor : MonoBehaviour
{
    public Transform target;            // Player → Tâm của vòng hạt xoay quanh
    public float orbitRadius = 1f;      // Bán kính quỹ đạo hạt bay vòng
    public float orbitSpeed = 120f;     // Tốc độ xoay (độ/giây)
    public float smooth = 6f;           // Mức độ mượt khi chỉnh hạt về đúng khoảng cách

    private ParticleSystem ps;                             // Reference hệ thống particle
    private ParticleSystem.Particle[] particles;           // Buffer lưu tất cả particle đọc ra

    void Start()
    {
        ps = GetComponent<ParticleSystem>();

        // Tạo bộ đệm particle tối đa theo config của ParticleSystem
        particles = new ParticleSystem.Particle[ps.main.maxParticles];
    }

    void LateUpdate()
    {
        if (!target) return; // Nếu Player chết hoặc chưa gán → không xử lý

        // Lấy số lượng particle đang active
        int count = ps.GetParticles(particles);

        Vector3 center = target.position; // player làm tâm xoay

        for (int i = 0; i < count; i++)
        {
            Vector3 pos = particles[i].position;

            // Vector hướng từ particle đến Player
            Vector3 toCenter = center - pos;
            float dist = toCenter.magnitude;

            // Nếu hạt lệch khỏi bán kính quy định → kéo về gần đúng radius
            if (Mathf.Abs(dist - orbitRadius) > 0.05f)
            {
                pos += toCenter.normalized * (dist - orbitRadius) * smooth * Time.deltaTime;
            }

            // Gọi hàm xoay quanh Player theo trục Z (camera top-down 2D)
            pos = RotateAround(pos, center, orbitSpeed * Time.deltaTime);

            // Set lại vị trí particle
            particles[i].position = pos;
        }

        // Ghi đè lại tất cả particle xuống hệ thống
        ps.SetParticles(particles, count);
    }

    // Xoay 2D quanh Player theo góc độ truyền vào
    Vector3 RotateAround(Vector3 point, Vector3 pivot, float angleDeg)
    {
        Vector3 dir = point - pivot;
        float rad = angleDeg * Mathf.Deg2Rad;

        float cos = Mathf.Cos(rad);
        float sin = Mathf.Sin(rad);

        // Công thức xoay vector 2D chuẩn
        float x = dir.x * cos - dir.y * sin;
        float y = dir.x * sin + dir.y * cos;

        return new Vector3(x, y, point.z) + pivot;
    }
}
