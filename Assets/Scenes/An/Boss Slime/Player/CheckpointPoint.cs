using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class CheckpointPoint : MonoBehaviour
{
    [Header("UI")]
    public GameObject pressEPrompt; // Bạn có thể bỏ trống hoặc dùng để hiện text "Đã lưu!"

    [Header("Cores (Core1 -> Core2 -> Core3)")]
    public SpriteRenderer[] cores;

    [Header("Colors")]
    public Color inactiveColor = new(1f, 1f, 1f, 0.15f);
    public Color stepColor = Color.cyan;
    public Color activeColor = Color.green;

    [Header("Sequence")]
    public float stepDelay = 0.12f;

    bool isActivated; // Biến này quan trọng để chặn kích hoạt nhiều lần
    Coroutine seqCo;

    void Start()
    {
        // Ẩn UI lúc đầu
        if (pressEPrompt) pressEPrompt.SetActive(false);
        
        SetCores(inactiveColor);
        TrySyncActivatedFromGlobal();
    }

    // Đã xóa Update() vì không cần bấm phím nữa

    void TrySyncActivatedFromGlobal()
    {
        var gm = GlobalGameManager.Instance;
        if (gm == null || gm.dataToSave == null) return;

        var d = gm.dataToSave;
        if (!d.hasCheckpoint) return;
        if (d.sceneName != SceneManager.GetActiveScene().name) return;

        Vector3 saved = new(d.pX, d.pY, d.pZ);

        // Nếu vị trí lưu khớp với checkpoint này -> Đánh dấu đã kích hoạt
        if (Vector3.SqrMagnitude(saved - transform.position) <= 0.01f)
        {
            isActivated = true;
            if (pressEPrompt) pressEPrompt.SetActive(false);
            SetCores(activeColor);
        }
    }

    void ActivateCheckpoint()
    {
        // CHẶN KÍCH HOẠT LẠI: Nếu đã kích hoạt rồi thì thoát luôn
        if (isActivated) return;

        var gm = GlobalGameManager.Instance;
        if (gm == null)
        {
            Debug.LogError("Không tìm thấy GlobalGameManager!");
            return;
        }

        // Lưu dữ liệu
        gm.SaveCheckpointData(transform.position, SceneManager.GetActiveScene().name);

        // Đánh dấu đã xong để không kích hoạt lại lần sau
        isActivated = true;
        
        // Ẩn UI nếu đang hiện
        if (pressEPrompt) pressEPrompt.SetActive(false);

        // Chạy hiệu ứng màu
        if (seqCo != null) StopCoroutine(seqCo);
        seqCo = StartCoroutine(CoreSequence());
    }

    IEnumerator CoreSequence()
    {
        if (cores == null || cores.Length == 0) yield break;

        SetCores(inactiveColor);

        for (int i = 0; i < cores.Length; i++)
        {
            if (!cores[i]) continue;
            cores[i].color = stepColor;
            yield return new WaitForSeconds(stepDelay);
        }

        SetCores(activeColor);
    }

    void SetCores(Color c)
    {
        if (cores == null) return;
        for (int i = 0; i < cores.Length; i++)
            if (cores[i]) cores[i].color = c;
    }

    // LOGIC MỚI: Tự động kích hoạt khi chạm
    void OnTriggerEnter2D(Collider2D c)
    {
        // Chỉ Player mới kích hoạt VÀ chỉ khi chưa kích hoạt (isActivated == false)
        if (c.CompareTag("Player") && !isActivated)
        {
            ActivateCheckpoint();
        }
    }
}