using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Pillar1_Interact : PillarBase
{
    [Header("Interact")]
    public KeyCode interactKey = KeyCode.E;
    public GameObject promptE;
    public string playerTag = "Player";

    [Header("VFX (optional)")]
    [Tooltip("Prefab effect (Particle System, VFX...) sẽ spawn khi kích hoạt cột.")]
    public GameObject vfxPrefab;
    [Tooltip("Nếu để trống thì spawn ngay vị trí cột.")]
    public Transform vfxSpawnPoint;
    [Tooltip("Tự hủy VFX sau thời gian này (<=0 thì không destroy).")]
    public float vfxLifeTime = 1.5f;
    [Tooltip("True = VFX sẽ làm con của Pillar (đi theo Pillar).")]
    public bool parentVfxToPillar = true;

    bool _playerInside = false;

    void Awake()
    {
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
        if (!tintTarget) tintTarget = GetComponentInChildren<SpriteRenderer>();
        if (promptE) promptE.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (activated) return;
        if (other.CompareTag(playerTag))
        {
            _playerInside = true;
            if (promptE) promptE.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            _playerInside = false;
            if (promptE) promptE.SetActive(false);
        }
    }

    void Update()
    {
        if (!_playerInside || activated) return;

        if (Input.GetKeyDown(interactKey))
        {
            if (promptE) promptE.SetActive(false);
            ActivateOnce();   // code cũ giữ nguyên
            PlayVfx();        // ➜ THÊM: spawn VFX sau khi kích hoạt
        }
    }

    void PlayVfx()
    {
        AudioManager.Instance.PlaySFX("Success");
        if (!vfxPrefab) return;

        Vector3 pos = vfxSpawnPoint ? vfxSpawnPoint.position : transform.position;
        var fx = Instantiate(vfxPrefab, pos, Quaternion.identity);

        if (parentVfxToPillar && fx != null)
        {
            fx.transform.SetParent(transform);
        }

        if (vfxLifeTime > 0f)
        {
            Destroy(fx, vfxLifeTime);
        }
    }
}
