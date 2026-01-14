using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class CutsceneManager : MonoBehaviour
{
    [System.Serializable]
    public class SceneData
    {
        public Sprite image;
        [TextArea(3, 6)]
        public string text;
    }

    [Header("UI Elements")]
    public Image storyImage;
    public TextMeshProUGUI storyText;
    public Button skipButton;

    [Header("Hiệu ứng")]
    public float typingSpeed = 0.04f;
    public float fadeSpeed = 2f;
    public float textFadeSpeed = 2f;
    public float skipBlinkSpeed = 1.5f;

    [Header("Danh sách cutscene")]
    public SceneData[] scenes;

    [Header("Tên Scene kế tiếp")]
    public string nextSceneName = "Map1";

    [Header("Scene Loading (optional)")]
    public string loadingSceneName = "";

    [Header("Transition Overlay")]
    public CanvasGroup transitionOverlay;
    public float transitionFadeSpeed = 1.5f;

    private int currentScene = 0;
    private bool isTyping = false;
    private bool skipTyping = false;
    private bool nextPressed = false;
    private bool skipAll = false;

    private CanvasGroup skipGroup;
    private Coroutine blinkCoroutine;

    void Start()
    {
        if (transitionOverlay != null)
        {
            transitionOverlay.alpha = 0f;
            transitionOverlay.blocksRaycasts = false; // 🧩 Cho phép click xuyên qua overlay
        }

        if (storyImage != null) storyImage.color = new Color(1, 1, 1, 0);
        if (storyText != null) storyText.alpha = 0;

        if (skipButton != null)
        {
            skipGroup = skipButton.GetComponent<CanvasGroup>();
            if (skipGroup == null)
                skipGroup = skipButton.gameObject.AddComponent<CanvasGroup>();

            skipGroup.alpha = 0f;
            skipButton.interactable = false;
            skipButton.gameObject.SetActive(false);
            skipButton.onClick.AddListener(SkipAllCutscene);
        }

        StartCoroutine(PlayCutscene());
        StartCoroutine(PlayCutsceneMusicWhenReady());
    }
    
    IEnumerator PlayCutsceneMusicWhenReady()
    {
        while (AudioManager.Instance == null) yield return null;
        AudioManager.Instance.PlayMusic("CutsceneTheme"); // đặt tên chuẩn ở Inspector
    }   


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            if (isTyping)
                skipTyping = true;
            else
                nextPressed = true;
        }
    }

    IEnumerator PlayCutscene()
    {
        while (currentScene < scenes.Length)
        {
            if (skipAll) yield break;

            SceneData data = scenes[currentScene];
            bool hasImage = data.image != null;

            // Hiện nút skip ở đoạn thứ 3 trở đi
            if (currentScene == 1 && skipButton != null)
            {
                skipButton.gameObject.SetActive(true);
                skipButton.interactable = true;
                yield return StartCoroutine(FadeSkipButton(1f));
                blinkCoroutine = StartCoroutine(BlinkSkipButton());
            }

            // --- Setup hình ---
            if (hasImage)
            {
                storyImage.gameObject.SetActive(true);
                storyImage.sprite = data.image;
                storyImage.color = new Color(1, 1, 1, 0);
                yield return FadeImage(1f);
            }
            else
            {
                storyImage.gameObject.SetActive(false);
            }

            // --- Hiện text ---
            storyText.text = "";
            storyText.alpha = 1f;
            yield return StartCoroutine(TypeText(data.text));

            // --- Chờ người chơi ---
            nextPressed = false;
            yield return new WaitUntil(() => nextPressed || skipAll);

            if (skipAll) yield break;

            // --- Fade out ---
            if (hasImage)
                yield return FadeImage(0f);
            yield return FadeText(0f);

            currentScene++;
        }

        yield return StartCoroutine(FadeOutAndLoad());
    }

    IEnumerator TypeText(string text)
    {
        isTyping = true;
        skipTyping = false;
        storyText.text = "";
        storyText.alpha = 1f;

        for (int i = 0; i < text.Length; i++)
        {
            if (skipTyping)
            {
                storyText.text = text;
                break;
            }

            storyText.text += text[i];
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }

    // 🟢 Khi người chơi nhấn nút Skip
    public void SkipAllCutscene()
    {
        if (skipAll) return;
        skipAll = true;
        Debug.Log("Skip button pressed ✅");

        if (blinkCoroutine != null)
            StopCoroutine(blinkCoroutine);

        StartCoroutine(SkipTransition());
    }

    IEnumerator SkipTransition()
    {
        Debug.Log("Starting skip transition...");
        if (transitionOverlay != null)
        {
            transitionOverlay.blocksRaycasts = true; // chặn tương tác trong khi fade
            yield return StartCoroutine(FadeCanvasGroup(transitionOverlay, 1f));
        }

        if (!string.IsNullOrEmpty(loadingSceneName))
            SceneManager.LoadScene(loadingSceneName);
        else if (!string.IsNullOrEmpty(nextSceneName))
            SceneManager.LoadScene(nextSceneName);
    }

    IEnumerator FadeOutAndLoad()
    {
        if (transitionOverlay != null)
        {
            transitionOverlay.blocksRaycasts = true;
            yield return StartCoroutine(FadeCanvasGroup(transitionOverlay, 1f));
        }

        if (!string.IsNullOrEmpty(loadingSceneName))
            SceneManager.LoadScene(loadingSceneName);
        else if (!string.IsNullOrEmpty(nextSceneName))
            SceneManager.LoadScene(nextSceneName);
    }

    IEnumerator FadeImage(float target)
    {
        float start = storyImage.color.a;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * fadeSpeed;
            float a = Mathf.Lerp(start, target, t);
            storyImage.color = new Color(1f, 1f, 1f, a);
            yield return null;
        }
    }

    IEnumerator FadeText(float target)
    {
        float start = storyText.alpha;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * textFadeSpeed;
            storyText.alpha = Mathf.Lerp(start, target, t);
            yield return null;
        }
    }

    IEnumerator FadeSkipButton(float target)
    {
        float start = skipGroup.alpha;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * fadeSpeed;
            skipGroup.alpha = Mathf.Lerp(start, target, t);
            yield return null;
        }
        skipGroup.alpha = target;
    }

    IEnumerator BlinkSkipButton()
    {
        while (true)
        {
            float elapsed = 0f;
            while (elapsed < skipBlinkSpeed)
            {
                elapsed += Time.deltaTime;
                float a = Mathf.Lerp(1f, 0.4f, Mathf.PingPong(elapsed * 2f / skipBlinkSpeed, 1));
                skipGroup.alpha = a;
                yield return null;
            }
        }
    }

    IEnumerator FadeCanvasGroup(CanvasGroup group, float targetAlpha)
    {
        float startAlpha = group.alpha;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * transitionFadeSpeed;
            group.alpha = Mathf.Lerp(startAlpha, targetAlpha, t);
            yield return null;
        }
        group.alpha = targetAlpha;
    }
}
