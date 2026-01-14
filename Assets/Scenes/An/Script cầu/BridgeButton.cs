using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class BridgeButton : MonoBehaviour
{
    public enum ActionMode { Toggle, RetractOnly, ExtendOnly }

    [Header("Hook to the bridge")]
    public RetractableBridge2D bridge;

    [Header("Input")]
    public KeyCode interactKey = KeyCode.E;

    [Header("Behaviour")]
    public ActionMode mode = ActionMode.Toggle;
    public bool oneShot = false;

    [Header("UI (optional)")]
    public GameObject promptUI;

    [Header("Animation (optional)")]
    public Animator animator;
    public string nearBool = "IsNear";
    public string pressTrigger = "Press";

    [Header("FX (optional)")]
    public GameObject vfxPrefab;
    public Transform vfxSpawnPoint;
    public float vfxLifeTime = 1.5f;
    public bool parentVfxToButton = true;
    public AudioSource sfxPress;

    // 🔥 Mini Camera Preview
    //[Header("Mini Camera Preview")]
    //public GameObject bridgePreviewUI;   // RawImage UI (ẩn ban đầu)
    //public Camera bridgeCamera;          // Camera phụ (enable = false ban đầu)
    //public float previewTime = 3f;

    bool _used;

    void Reset()
    {
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (promptUI) promptUI.SetActive(true);
        if (animator) animator.SetBool(nearBool, true);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (promptUI) promptUI.SetActive(false);
        if (animator) animator.SetBool(nearBool, false);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (_used || !other.CompareTag("Player")) return;
        if (!bridge) return;

        if (Input.GetKeyDown(interactKey))   // <-- CHỈ lúc nhấn E mới chạy
        {
            if (animator) animator.SetTrigger(pressTrigger);
            if (sfxPress) sfxPress.Play();
            PlayVfx();

            // Điều khiển cầu
            switch (mode)
            {
                case ActionMode.Toggle: bridge.Toggle(); break;
                case ActionMode.RetractOnly: bridge.Retract(); break;
                case ActionMode.ExtendOnly: bridge.Extend(); break;
            }

            // 🔥 Camera preview chỉ bật tại thời điểm nhấn E
            //StartCoroutine(ShowPreview());

            if (oneShot) _used = true;
            if (promptUI) promptUI.SetActive(false);
            FindObjectOfType<CameraEventTrigger>()?.PlayCutscene();

        }
    }


    void PlayVfx()
    {
        if (!vfxPrefab) return;

        Vector3 pos = vfxSpawnPoint ? vfxSpawnPoint.position : transform.position;

        var fx = Instantiate(vfxPrefab, pos, Quaternion.identity);

        if (parentVfxToButton && fx != null)
            fx.transform.SetParent(transform);

        if (vfxLifeTime > 0f)
            Destroy(fx, vfxLifeTime);
    }

    //System.Collections.IEnumerator ShowPreview()
    //{
    //    if (bridgePreviewUI) bridgePreviewUI.SetActive(true);
    //    if (bridgeCamera) bridgeCamera.enabled = true;

    //    yield return new WaitForSeconds(previewTime);

    //    if (bridgePreviewUI) bridgePreviewUI.SetActive(false);
    //    if (bridgeCamera) bridgeCamera.enabled = false;
    //}
}
