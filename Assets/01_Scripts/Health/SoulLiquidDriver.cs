// File: SoulLiquidDriver.cs
// ----------------------------------------------------------------------
// QUẢN LÝ HIỂN THỊ SOUL TRÊN UI (BÌNH LINH HỒN)
//
// Đây là lớp điều khiển trực tiếp Shader hiển thị Soul Liquid
// trên UI (Image) hoặc SpriteRenderer trong World Space.
//
// Chức năng chính:
// - Cập nhật % Soul hiện có (fill01)
// - Điều chỉnh màu Soul theo trạng thái gameplay
// - Tăng giảm độ sáng Soul khi hấp thụ năng lượng (Glow Hightlight)
//
// Đặc điểm kỹ thuật:
// - KHÔNG tạo vật liệu mới cho mỗi đối tượng
// - KHÔNG dùng sharedMaterial gây lỗi batch & memory
// -> Thay vào đó dùng MaterialPropertyBlock (SR) hoặc materialForRendering (UI)
// giúp hiệu năng cao, không rò rỉ material
//
// KẾT NỐI HỆ THỐNG:
// - EnergyAbsorbManager.cs: gọi SetFill() + SetGlow() khi Player hấp thụ Soul
// - FocusHealOneHeart.cs: Soul giảm khi dùng heal
// - Shader yêu cầu 2 property:
//   _FillLevel (float) = 0.0 → rỗng / 1.0 → đầy
//   _Color (Color) → tint Soul Liquid
//
// Lưu ý cho team UI:
// - Chỉ attach lên thành phần hình ảnh của phần liquid (bên trong bình)
// - Không gắn trên icon container/UI mask
// ----------------------------------------------------------------------

using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class SoulLiquidDriver : MonoBehaviour
{
    [Range(0, 1)] public float fill01 = 0.35f;   // Tỷ lệ Soul hiện tại [0..1]
    public Color liquidColor = new Color(0.52f, 0.84f, 0.92f, 1f); // Màu liquid
    public string fillProp = "_FillLevel";       // Tên property Shader
    public string colorProp = "_Color";

    MaterialPropertyBlock _mpb;
    Renderer _sr;         // Khi liquid là SpriteRenderer 2D
    Graphic _uiGraphic;   // Khi liquid là UI Image
    static readonly int PID_Fill = Shader.PropertyToID("_FillLevel");
    static readonly int PID_Color = Shader.PropertyToID("_Color");

    void Awake()
    {
        _sr = GetComponent<Renderer>();
        _uiGraphic = GetComponent<Graphic>();
        _mpb = new MaterialPropertyBlock();
        Apply(); // Áp giá trị ban đầu cho UI & SR
    }

    // ------------------------------------------------------------------
    // Cập nhật phần trăm Soul
    // ------------------------------------------------------------------
    public void SetFill(float v)
    {
        fill01 = Mathf.Clamp01(v);
        Apply();
    }

    // ------------------------------------------------------------------
    // Cập nhật màu UI Liquid theo trạng thái (focus heal / full soul …)
    // ------------------------------------------------------------------
    public void SetColor(Color c)
    {
        liquidColor = c;
        Apply();
    }

    // ------------------------------------------------------------------
    // Viết giá trị shader ra UI/SpriteRenderer
    // chạy khi Soul thay đổi hoặc ONValidate trong thời gian Play
    // ------------------------------------------------------------------
    void Apply()
    {
        if (_sr != null)
        {
            _sr.GetPropertyBlock(_mpb);
            _mpb.SetFloat(PID_Fill, fill01);
            _mpb.SetColor(PID_Color, liquidColor);
            _sr.SetPropertyBlock(_mpb);
        }
        else if (_uiGraphic != null)
        {
            var m = _uiGraphic.materialForRendering; // auto instanced
            if (m != null)
            {
                m.SetFloat(PID_Fill, fill01);
                m.SetColor(PID_Color, liquidColor);
            }
        }
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (Application.isPlaying)
            Apply();
    }
#endif

    // ------------------------------------------------------------------
    // Hiệu ứng tăng sáng (Glow / Emission) khi hấp thụ Soul
    // gọi bởi EnergyAbsorbManager.OnOrbAbsorbed()
    //
    // Tên property phải trùng trong Shader (VD: _Glow hoặc _Brightness)
    // ------------------------------------------------------------------
    public void SetGlow(float intensity)
    {
        const string glowProp = "_Glow"; // chỉnh đúng theo Shader của bạn

        if (_sr != null)
        {
            _sr.GetPropertyBlock(_mpb);
            _mpb.SetFloat(glowProp, intensity);
            _sr.SetPropertyBlock(_mpb);
        }
        else if (_uiGraphic != null)
        {
            var m = _uiGraphic.materialForRendering;
            if (m != null)
                m.SetFloat(glowProp, intensity);
        }
    }
}
