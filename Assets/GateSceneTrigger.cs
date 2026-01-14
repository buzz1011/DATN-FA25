using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(BoxCollider2D))]
public class GateSceneTrigger : MonoBehaviour
{
    [Header("Boss cần chết để mở cửa")]
    public BossMap1Health bossHealth;   // Kéo boss vào đây

    [Header("Scene sẽ load khi player đi qua cửa")]
    public string targetSceneName;

    [Header("Có cần nhấn phím để đi qua không?")]
    public bool requireKeyPress = false;
    public KeyCode interactKey = KeyCode.UpArrow;

    private BoxCollider2D doorCollider;
    private bool doorOpen = false;
    private bool playerInside = false;

    // ================== INIT ==================
    void Awake()
    {
        doorCollider = GetComponent<BoxCollider2D>();
        doorCollider.isTrigger = true;
        doorCollider.enabled = false;   // lúc đầu cửa khóa
    }

    void OnEnable()
    {
        // Nếu chưa gán boss, tự tìm trong scene (optional)
        if (bossHealth == null)
            bossHealth = FindAnyObjectByType<BossMap1Health>();

        // Đăng ký nghe sự kiện boss chết
        if (bossHealth != null)
            bossHealth.OnDeathStarted += OnBossDeath;
        else
            Debug.LogWarning("BossDoorScenePortal: Chưa gán BossMap1Health!");
    }

    void OnDisable()
    {
        if (bossHealth != null)
            bossHealth.OnDeathStarted -= OnBossDeath;
    }

    // ================== KHI BOSS CHẾT ==================
    void OnBossDeath()
    {
        doorOpen = true;
        if (doorCollider != null)
            doorCollider.enabled = true;

        Debug.Log("BossDoorScenePortal: Boss chết -> Mở cửa chuyển scene.");
    }

    // ================== TRIGGER PLAYER ==================
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!doorOpen) return;
        if (!other.CompareTag("Player")) return;

        playerInside = true;

        if (!requireKeyPress)
        {
            LoadScene();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        playerInside = false;
    }

    void Update()
    {
        if (!doorOpen || !requireKeyPress) return;
        if (!playerInside) return;

        if (Input.GetKeyDown(interactKey))
        {
            LoadScene();
        }
    }

    // ================== LOAD SCENE ==================
    void LoadScene()
    {
        if (string.IsNullOrEmpty(targetSceneName))
        {
            Debug.LogWarning("BossDoorScenePortal: targetSceneName trống!");
            return;
        }

        Debug.Log("BossDoorScenePortal: Load scene " + targetSceneName);
        SceneManager.LoadScene(targetSceneName);
    }
}
