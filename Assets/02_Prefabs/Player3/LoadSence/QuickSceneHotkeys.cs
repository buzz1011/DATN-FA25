using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class QuickSceneHotkeys : MonoBehaviour
{
    // Nếu bạn có QuickSceneLoader thì kéo vào (không có cũng OK)
    public QuickSceneLoader loader;

    [Header("Hotkeys")]
    public KeyCode toScene1 = KeyCode.F1;
    public KeyCode toScene2 = KeyCode.F2;
    public KeyCode toScene3 = KeyCode.F3;
    public KeyCode toScene4 = KeyCode.F4;
    public KeyCode toScene5 = KeyCode.F5;

    [Header("Target Scenes")]
    public string sceneName1 = "Menu2";
    public string sceneName2 = "Map1";
    public string sceneName3 = "Lava";
    public string sceneName4 = "Map03";
    public string sceneName5 = "Map04";

    bool isLoading;

    void Awake()
    {
        // Tự bắt loader nếu có
        if (loader == null) loader = GetComponent<QuickSceneLoader>();

        // Đảm bảo chạy mọi scene
        DontDestroyOnLoad(gameObject);
        gameObject.hideFlags = HideFlags.HideInHierarchy;
    }

    void Update()
    {
        if (isLoading) return;

        // dùng else-if để tránh bấm nhiều phím 1 frame gây load chồng
        if (Input.GetKeyDown(toScene1)) LoadOrReload(sceneName1);
        else if (Input.GetKeyDown(toScene2)) LoadOrReload(sceneName2);
        else if (Input.GetKeyDown(toScene3)) LoadOrReload(sceneName3);
        else if (Input.GetKeyDown(toScene4)) LoadOrReload(sceneName4);
        else if (Input.GetKeyDown(toScene5)) LoadOrReload(sceneName5);
    }

    void LoadOrReload(string targetScene)
    {
        if (string.IsNullOrWhiteSpace(targetScene)) return;

        // Nếu đang ở đúng scene đó -> reload scene hiện tại
        string current = SceneManager.GetActiveScene().name;
        if (current == targetScene)
        {
            StartCoroutine(LoadRoutineReloadCurrent());
            return;
        }

        // Nếu có loader thì dùng loader (async + fade nếu bạn có)
        if (loader != null)
        {
            isLoading = true;
            Time.timeScale = 1f;
            loader.LoadSceneByName(targetScene);
            // Loader của bạn là async; ta unlock lại sau một khoảng rất ngắn
            StartCoroutine(UnlockAfterSmallDelay());
        }
        else
        {
            // Không có loader -> load async trực tiếp
            StartCoroutine(LoadRoutineByName(targetScene));
        }
    }

    IEnumerator LoadRoutineByName(string sceneName)
    {
        isLoading = true;
        Time.timeScale = 1f;

        var op = SceneManager.LoadSceneAsync(sceneName);
        while (!op.isDone) yield return null;

        isLoading = false;
    }

    IEnumerator LoadRoutineReloadCurrent()
    {
        isLoading = true;
        Time.timeScale = 1f;

        int idx = SceneManager.GetActiveScene().buildIndex;
        var op = SceneManager.LoadSceneAsync(idx);
        while (!op.isDone) yield return null;

        isLoading = false;
    }

    IEnumerator UnlockAfterSmallDelay()
    {
        // tránh trường hợp loader tự xử lý load nhưng isLoading bị kẹt
        yield return new WaitForSecondsRealtime(0.2f);
        isLoading = false;
    }
}
