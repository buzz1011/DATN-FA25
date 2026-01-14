using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class PlayerRespawn : MonoBehaviour
{
    [Header("Game Over UI")]
    public GameObject gameOverUI;
    public CanvasGroup gameOverCanvasGroup;
    public float uiFadeDuration = 1.5f;

    [Header("Loading Screen")]
    public GameObject loadingScreenObj;
    public CanvasGroup loadingGroup;
    public float loadFadeSpeed = 2f;
    public float waitDuration = 1f;

    [Header("Checkpoint")]
    [SerializeField] private Vector3 currentRespawnPoint;

    private bool canRespawn = false;
    private bool isRespawning = false;

    private PlayerHealth health;
    private Animator anim;
    private PlayerHealSystem healSystem;
    private PlayerMana mana;
    private Rigidbody2D rb;
    private Collider2D col;
    private MonoBehaviour[] allScripts;

    void Start()
    {
        health = GetComponent<PlayerHealth>();
        anim = GetComponent<Animator>();
        healSystem = GetComponent<PlayerHealSystem>();
        mana = GetComponent<PlayerMana>();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        allScripts = GetComponents<MonoBehaviour>();

        currentRespawnPoint = transform.position;

        // Lấy checkpoint đã lưu (nếu có) để đảm bảo respawn đúng point
        LoadCheckpointFromGlobalIfAny();

        if (gameOverUI != null) gameOverUI.SetActive(false);
        if (loadingScreenObj != null) loadingScreenObj.SetActive(false);
    }

    void Update()
    {
        if (health != null && health.isDead && canRespawn && !isRespawning)
        {
            if (Input.anyKeyDown)
            {
                StartCoroutine(RespawnWithSimpleLoading());
            }
        }
    }

    void LoadCheckpointFromGlobalIfAny()
    {
        if (GlobalGameManager.Instance == null) return;

        var data = GlobalGameManager.Instance.dataToSave;
        if (data == null) return;

        // Chỉ lấy checkpoint nếu đúng scene hiện tại
        if (data.hasCheckpoint && data.sceneName == SceneManager.GetActiveScene().name)
        {
            currentRespawnPoint = new Vector3(data.pX, data.pY, data.pZ);
        }
    }

    public void Die()
    {
        if (healSystem != null) healSystem.ResetHealState();

        if (anim != null) anim.SetBool("Die", true);

        if (rb != null) rb.linearVelocity = Vector2.zero;

        ToggleScripts(false);
        StartCoroutine(ShowGameOverRoutine());
    }

    IEnumerator ShowGameOverRoutine()
    {
        yield return new WaitForSeconds(1.5f);

        if (gameOverUI != null)
        {
            gameOverUI.SetActive(true);
            if (gameOverCanvasGroup != null)
            {
                gameOverCanvasGroup.alpha = 0f;
                float t = 0f;
                while (t < uiFadeDuration)
                {
                    t += Time.deltaTime;
                    gameOverCanvasGroup.alpha = t / uiFadeDuration;
                    yield return null;
                }
                gameOverCanvasGroup.alpha = 1f;
            }
        }

        canRespawn = true;
    }

    IEnumerator RespawnWithSimpleLoading()
    {
        isRespawning = true;
        canRespawn = false;

        if (gameOverUI != null) gameOverUI.SetActive(false);

        if (loadingScreenObj != null && loadingGroup != null)
        {
            loadingScreenObj.SetActive(true);
            loadingGroup.alpha = 0f;
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * loadFadeSpeed;
                loadingGroup.alpha = t;
                yield return null;
            }
            loadingGroup.alpha = 1f;
        }

        PerformResetLogic();

        yield return new WaitForSeconds(waitDuration);

        if (loadingScreenObj != null && loadingGroup != null)
        {
            float t = 1f;
            while (t > 0f)
            {
                t -= Time.deltaTime * loadFadeSpeed;
                loadingGroup.alpha = t;
                yield return null;
            }
            loadingGroup.alpha = 0f;
            loadingScreenObj.SetActive(false);
        }

        isRespawning = false;
        ToggleScripts(true);
    }

    void PerformResetLogic()
    {
        if (anim != null)
        {
            anim.SetBool("Die", false);
            anim.Play("Idle", 0, 0f);
            anim.Update(0f);
        }

        // LUÔN load lại checkpoint trước khi đặt vị trí (để chắc chắn lấy point mới nhất)
        LoadCheckpointFromGlobalIfAny();

        transform.position = currentRespawnPoint;

        // Bật lại vật lý/collider (vì PlayerHealth đã set Kinematic + disable collider khi chết)
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
        if (col != null) col.enabled = true;

        if (health != null) health.ResetHealth();

        if (healSystem != null) healSystem.ResetHealState();
        if (mana != null) mana.ResetMana();
    }

    void ToggleScripts(bool state)
    {
        foreach (var script in allScripts)
        {
            if (script != this &&
                script != health &&
                script != healSystem &&
                script != mana &&
                script is not PlayerHealFX)
            {
                script.enabled = state;
            }
        }
    }
}
