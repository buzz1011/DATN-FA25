using UnityEngine;

public class Pillar3_ByPlate : PillarBase
{
    [Header("Hold Mode")]
    [Tooltip("Nếu bật: trụ chỉ xem là kích hoạt khi plate đang bị đè.")]
    public bool holdMode = true;

    bool _isHeld = false;

    [Header("VFX (optional)")]
    [Tooltip("Prefab effect (ParticleSystem, VFX...) sẽ spawn khi plate được nhấn / trụ được kích hoạt.")]
    public GameObject vfxPrefab;
    [Tooltip("Nếu để trống thì spawn theo vị trí Pillar (hoặc tintTarget nếu có).")]
    public Transform vfxSpawnPoint;
    [Tooltip("Tự hủy VFX sau thời gian này (<=0 thì không destroy).")]
    public float vfxLifeTime = 1.5f;
    [Tooltip("True = VFX sẽ làm con của Pillar.")]
    public bool parentVfxToPillar = true;

    // Được gọi từ PressurePlate
    public void SetHeld(bool held)
    {
        if (!holdMode)
        {
            // Chế độ 1-lần: đang nhấn => kích hoạt vĩnh viễn
            if (held && !activated)
            {
                ActivateOnce();
                PlayVfx();      // ➜ VFX khi kích hoạt 1 lần
            }
            return;
        }

        // Chế độ nhấn giữ
        if (_isHeld == held) return;
        _isHeld = held;

        // Cập nhật trạng thái "activated" động để các hệ thống khác (ví dụ cửa) có thể đọc
        activated = _isHeld;

        // Cập nhật bulb/tint theo trạng thái hiện tại (không gọi ActivateOnce để tránh one-shot)
        if (bulbRenderer)
        {
            if (bulbOnSprite || bulbOffSprite) // nếu có 2 sprite
                bulbRenderer.sprite = _isHeld ? bulbOnSprite : bulbOffSprite;

            // nếu bạn dùng đổi màu
            bulbRenderer.color = _isHeld ? bulbOnColor : bulbOffColor;
        }

        if (tintTarget && tintOnActivate)
            tintTarget.color = _isHeld ? activatedTint : Color.white;

        // VFX chỉ chơi khi bắt đầu bị đè (held = true)
        if (_isHeld)
        {
            PlayVfx();
        }
    }

    // Giữ lại API cũ nếu bạn muốn kích 1 lần (không dùng holdMode)
    public void ActivateFromPlate()
    {
        if (!holdMode && !activated)
        {
            ActivateOnce();
            PlayVfx();  // ➜ VFX nếu dùng API cũ để kích
        }
        // nếu holdMode=true, lời gọi này không làm gì
    }

    void PlayVfx()
    {
        AudioManager.Instance.PlaySFX("Success");
        if (!vfxPrefab) return;

        Vector3 pos;

        if (vfxSpawnPoint)
        {
            pos = vfxSpawnPoint.position;
        }
        else if (tintTarget)
        {
            pos = tintTarget.transform.position;
        }
        else
        {
            pos = transform.position;
        }

        var fx = Object.Instantiate(vfxPrefab, pos, Quaternion.identity);

        if (parentVfxToPillar && fx != null)
        {
            fx.transform.SetParent(transform);
        }

        if (vfxLifeTime > 0f)
        {
            Object.Destroy(fx, vfxLifeTime);
        }
    }
}
