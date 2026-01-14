// File: EnergyAbsorbManager.cs
using UnityEngine;
using System.Collections;

// ----------------------------------------------------------------------
// EnergyAbsorbManager
// ----------------------------------------------------------------------
// Quản lý toàn bộ hệ thống Soul của Player khi đánh trúng Enemy.
// Bao gồm:
// - Tạo Soul Orb tại vị trí Enemy trúng đòn / bị chết
// - Cho Soul Orb bay nối đuôi về Player (SoulOrbFX xử lý đường bay)
// - Cập nhật thanh Soul UI (SoulLiquidDriver)
// - Tăng điểm Soul vào hệ thống năng lượng (EnergyResource)
//
// Kết nối script:
// - EnemyHealth / DamageDealer: gọi AbsorbFromHit() hoặc AbsorbFromKill()
// - SoulOrbFX: bay về Player và báo lại OnOrbAbsorbed()
// - EnergyResource: tăng số Soul hiện có của Player
// - SoulLiquidDriver: hiệu ứng UI sáng lên và rung
// ----------------------------------------------------------------------

[DisallowMultipleComponent]
public class EnergyAbsorbManager : MonoBehaviour
{
    [Header("References")]
    public EnergyResource energy;       // Quản lý điểm Soul trong Gameplay (hồi máu / kỹ năng)
    public SoulLiquidDriver liquid;     // UI thanh Soul và hiệu ứng sáng
    public GameObject soulOrbPrefab;    // Prefab Soul Orb
    public Transform absorbTarget;      // Mục tiêu để Soul Orb bay về (UI hoặc player transform)

    [Header("Soul Gain")]
    public int gainOnHit = 3;           // Nhận khi đánh trúng đòn nhưng Enemy chưa chết
    public int gainOnKill = 10;         // Nhận thêm khi Enemy bị tiêu diệt

    [Header("UI FX")]
    public float uiGlowBoost = 1.6f;    // Mức sáng tăng lên khi hấp thụ Soul
    public float uiShakeStrength = 0.08f; // Biên độ rung UI Soul
    public float uiSmooth = 6f;         // Tốc độ làm mượt animation sáng UI

    private float _targetGlow = 1f;     // Mức sáng mục tiêu để Lerp
    private float _currentGlow = 1f;    // Mức sáng hiện tại
    private Vector3 _baseScale;         // Scale UI mặc định để phục hồi

    void Start()
    {
        // Ghi lại scale ban đầu và setup UI sáng mặc định
        if (liquid)
        {
            _baseScale = liquid.transform.localScale;
            liquid.SetGlow(1f);
        }
    }

    void Update()
    {
        if (!liquid) return;

        // Làm mượt hiệu ứng sáng Soul UI trở lại bình thường
        _currentGlow = Mathf.Lerp(_currentGlow, _targetGlow, Time.deltaTime * uiSmooth);
        liquid.SetGlow(_currentGlow);

        // Scale trở lại trạng thái ban đầu
        liquid.transform.localScale =
            Vector3.Lerp(liquid.transform.localScale, _baseScale, Time.deltaTime * uiSmooth);
    }

    // --------------------------------------------------------------
    // Gọi từ EnemyHealth khi Enemy BỊ TRÚNG ĐÒN nhưng chưa chết
    // --------------------------------------------------------------
    public void AbsorbFromHit(Vector3 pos)
    {
        SpawnOrbs(pos, gainOnHit);
        energy.Gain(gainOnHit); // tăng vào gameplay data
    }

    // --------------------------------------------------------------
    // Gọi từ EnemyHealth khi Enemy BỊ CHẾT
    // --------------------------------------------------------------
    public void AbsorbFromKill(Vector3 pos)
    {
        SpawnOrbs(pos, gainOnKill);
        energy.Gain(gainOnKill);
    }

    // Tạo hiệu ứng nhiều Soul Orb nối đuôi bay về Player
    // Cho cảm giác "thu năng lượng giống Hollow Knight"
    private void SpawnOrbs(Vector3 pos, int amount)
    {
        StartCoroutine(CoSpawnOrbs(pos, amount));
    }

    // Coroutine spawn từng orb với delay nhỏ → hiệu ứng mượt hơn
    private IEnumerator CoSpawnOrbs(Vector3 pos, int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            GameObject orb = Instantiate(soulOrbPrefab, pos, Quaternion.identity);

            var fx = orb.GetComponent<SoulOrbFX>();
            fx.Init(absorbTarget, this, 1); // mỗi orb = +1 Soul

            yield return new WaitForSeconds(0.05f); // delay xuất orb tiếp theo
        }
    }

    // --------------------------------------------------------------
    // Gọi từ SoulOrbFX khi MỖI orb chạm UI/Player
    // --------------------------------------------------------------
    public void OnOrbAbsorbed(float intensity)
    {
        // Tăng độ sáng UI
        _targetGlow = uiGlowBoost * intensity;

        // Scale UI Soul lớn nhẹ → hiệu ứng rung sáng
        liquid.transform.localScale = _baseScale * (1f + uiShakeStrength * intensity);

        // Reset sáng sau 0.4 giây
        CancelInvoke(nameof(ResetGlow));
        Invoke(nameof(ResetGlow), 0.4f);
    }

    private void ResetGlow() => _targetGlow = 1f;
}
