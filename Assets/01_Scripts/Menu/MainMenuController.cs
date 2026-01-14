using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.EventSystems;

public class MainMenuController : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private RectTransform bgRect;          // BG Image RectTransform
    [SerializeField] private TMP_Text pressHintText;        // TMP_Text (Press SPACE...)
    [SerializeField] private RectTransform menuPanel;       // MainMenuPanel
    [SerializeField] private CanvasGroup menuGroup;         // CanvasGroup trên MainMenuPanel
    [SerializeField] private Button firstSelectedButton;    // nút focus đầu tiên

    [Header("Timing")]
    [SerializeField] private float hintFadeOutTime = 0.4f;
    [SerializeField] private float bgShiftTime = 1.0f;
    [SerializeField] private float menuFadeTime = 0.4f;
    [SerializeField] private float menuSlideTime = 0.6f;

    [Header("Positions")]
    [SerializeField] private float bgShiftX = 250f;
    [SerializeField] private float menuOffscreenX = -700f;
    [SerializeField] private float menuOnscreenX = 60f;

    [Header("Blink Effect")]
    [SerializeField] private float blinkSpeed = 2f;
    [SerializeField] private float blinkMinAlpha = 0.25f;
    [SerializeField] private float blinkMaxAlpha = 1f;

    private bool hasPressed = false;
    private Vector2 bgStartPos;
    private Color pressHintColor;

    void Awake()
    {
        bgStartPos = bgRect.anchoredPosition;
        pressHintColor = pressHintText.color;

        // Menu ẩn
        menuGroup.alpha = 0f;
        menuGroup.interactable = false;
        menuGroup.blocksRaycasts = false;
        menuPanel.anchoredPosition = new Vector2(menuOffscreenX, menuPanel.anchoredPosition.y);
    }

    void Start()
    {
        StartCoroutine(BlinkHint());
        AudioManager.Instance.PlayMusic("MainMenuTheme");
    }

    void Update()
    {
        if (!hasPressed && Input.GetKeyDown(KeyCode.Space))
        {
            hasPressed = true;
            StartCoroutine(PlayTransition());
        }
    }

    IEnumerator BlinkHint()
    {
        while (!hasPressed)
        {
            float t = (Mathf.Sin(Time.time * blinkSpeed) + 1f) * 0.5f;
            float alpha = Mathf.Lerp(blinkMinAlpha, blinkMaxAlpha, t);
            pressHintText.color = new Color(pressHintColor.r, pressHintColor.g, pressHintColor.b, alpha);
            yield return null;
        }
    }

    IEnumerator PlayTransition()
    {
        // 1) Fade out dòng chữ
        Color c = pressHintText.color;
        float t = 0f;
        float startAlpha = c.a;
        AudioManager.Instance.PlaySFX("ButtonClick");

        while (t < hintFadeOutTime)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(startAlpha, 0f, t / hintFadeOutTime);
            pressHintText.color = new Color(c.r, c.g, c.b, a);
            yield return null;
        }
        pressHintText.gameObject.SetActive(false);

        // 2) Dịch BG sang phải
        Vector2 from = bgStartPos;
        Vector2 to = bgStartPos + new Vector2(bgShiftX, 0);
        t = 0;
        while (t < bgShiftTime)
        {
            t += Time.deltaTime;
            float s = Mathf.SmoothStep(0, 1, t / bgShiftTime);
            bgRect.anchoredPosition = Vector2.Lerp(from, to, s);
            yield return null;
        }

        // 3) Trượt panel menu + fade in
        float slideT = 0f, fadeT = 0f;
        Vector2 menuFrom = new Vector2(menuOffscreenX, menuPanel.anchoredPosition.y);
        Vector2 menuTo = new Vector2(menuOnscreenX, menuPanel.anchoredPosition.y);

        while (slideT < menuSlideTime || fadeT < menuFadeTime)
        {
            if (slideT < menuSlideTime)
            {
                slideT += Time.deltaTime;
                float s = Mathf.SmoothStep(0f, 1f, slideT / menuSlideTime);
                menuPanel.anchoredPosition = Vector2.Lerp(menuFrom, menuTo, s);
            }

            if (fadeT < menuFadeTime)
            {
                fadeT += Time.deltaTime;
                float f = Mathf.SmoothStep(0f, 1f, fadeT / menuFadeTime);
                menuGroup.alpha = Mathf.Lerp(0, 1, f);
            }

            yield return null;
        }

        menuGroup.interactable = true;
        menuGroup.blocksRaycasts = true;

        if (firstSelectedButton != null)
            EventSystem.current.SetSelectedGameObject(firstSelectedButton.gameObject);
    }
    public void QuitGame()
    {
        AudioManager.Instance.PlaySFX("ButtonClick");
        Debug.Log("Quit clicked -> exiting game.");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
    }

}
