using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections;

public class OpenSettingsOnClick : MonoBehaviour
{
    [Header("Canvas roots")]
    [SerializeField] private GameObject canvasMenuRoot;      // Canvas Menu (GO)
    [SerializeField] private GameObject canvasSettingRoot;   // Canvas Setting (GO)

    [Header("Menu (KHÔNG animate trong script này)")]
    [SerializeField] private Selectable firstMenuSelectable; // Focus khi quay về menu

    [Header("Setting (animate ở đây)")]
    [SerializeField] private RectTransform settingRootRect;  // RectTransform root của Canvas Setting
    [SerializeField] private CanvasGroup settingGroup;       // CanvasGroup trên Canvas Setting
    [SerializeField] private Selectable firstSettingSelectable; // Focus khi vào setting

    [Header("Transition (chỉ áp dụng cho Setting)")]
    [SerializeField] private bool useAnimation = true;
    [SerializeField] private float slideTime = 0.55f;
    [SerializeField] private float fadeTime = 0.35f;
    [SerializeField] private float settingOnX = 60f;      // vị trí khi Setting hiển thị
    [SerializeField] private float offscreenX = -700f;    // vị trí Setting ngoài khung bên trái

    [Header("Canvas layering (chống bị che)")]
    [SerializeField] private int menuSortingOrder = 0;
    [SerializeField] private int settingSortingOrder = 1;   // > menu

    [Header("Back hint in Setting")]
    [SerializeField] private TMP_Text backHintText;          // TMP trong Canvas Setting
    [SerializeField] private KeyCode backKey = KeyCode.Escape;
    [SerializeField] private float blinkSpeed = 2f;
    [SerializeField] private float blinkMinAlpha = 0.25f;
    [SerializeField] private float blinkMaxAlpha = 1f;

    private string backBaseText = "<color=#FFD700>[ESC]</color> Back to Menu";
    private Coroutine blinkCo;
    private bool isAnimating;

    void Start()
    {
        // Layering
        SetupCanvas(canvasMenuRoot, menuSortingOrder);
        SetupCanvas(canvasSettingRoot, settingSortingOrder);

        // Trạng thái ban đầu: Menu bật, Setting tắt
        if (canvasMenuRoot) canvasMenuRoot.SetActive(true);
        if (canvasSettingRoot) canvasSettingRoot.SetActive(false);

        // Chuẩn bị state Setting
        if (settingRootRect) settingRootRect.anchoredPosition = new Vector2(offscreenX, settingRootRect.anchoredPosition.y);
        if (settingGroup) settingGroup.alpha = 0f;

        if (backHintText) backHintText.gameObject.SetActive(false);

        if (firstMenuSelectable)
            EventSystem.current.SetSelectedGameObject(firstMenuSelectable.gameObject);
    }

    void Update()
    {
        // Đang ở Setting và nhấn ESC → quay về Menu
        if (canvasSettingRoot != null && canvasSettingRoot.activeSelf && Input.GetKeyDown(backKey) && !isAnimating)
        {
            BackToMenu();
        }
    }

    // ===== PUBLIC: gọi từ nút Options (KHÔNG animate Menu) =====
    public void OpenSettings()
    {
        AudioManager.Instance.PlaySFX("ButtonClick");
        if (isAnimating) return;

        // Bật cả hai trong lúc chuyển (Menu vẫn giữ nguyên, không animate)
        if (canvasMenuRoot) canvasMenuRoot.SetActive(true);
        if (canvasSettingRoot) canvasSettingRoot.SetActive(true);

        // Chuẩn bị Setting
        SetupCanvas(canvasSettingRoot, settingSortingOrder);
        if (settingRootRect) settingRootRect.anchoredPosition = new Vector2(offscreenX, settingRootRect.anchoredPosition.y);
        if (settingGroup)
        {
            settingGroup.alpha = 0f;
            settingGroup.interactable = false;
            settingGroup.blocksRaycasts = false;
        }

        // Hint ESC
        if (backHintText)
        {
            backHintText.richText = true;
            backHintText.gameObject.SetActive(true);
            if (blinkCo != null) StopCoroutine(blinkCo);
            blinkCo = StartCoroutine(BlinkBackHint());
        }

        if (!useAnimation || settingRootRect == null || settingGroup == null)
        {
            // Bật tức thì
            if (settingRootRect) settingRootRect.anchoredPosition = new Vector2(settingOnX, settingRootRect.anchoredPosition.y);
            if (settingGroup)
            {
                settingGroup.alpha = 1f;
                settingGroup.interactable = true;
                settingGroup.blocksRaycasts = true;
            }
            // Tắt menu ngay (không animate menu)
            if (canvasMenuRoot) canvasMenuRoot.SetActive(false);
            if (firstSettingSelectable) EventSystem.current.SetSelectedGameObject(firstSettingSelectable.gameObject);
            return;
        }

        StartCoroutine(AnimateSettingIn());
    }

    // ===== PUBLIC: gọi khi nhấn ESC hoặc từ hint (Menu không animate) =====
    public void BackToMenu()
    {
        AudioManager.Instance.PlaySFX("ButtonClick");
        if (isAnimating) return;

        StopBackBlink();

        if (!useAnimation || settingRootRect == null || settingGroup == null)
        {
            // Tắt Setting, bật Menu tức thì
            if (canvasSettingRoot) canvasSettingRoot.SetActive(false);
            if (canvasMenuRoot) canvasMenuRoot.SetActive(true);
            if (firstMenuSelectable) EventSystem.current.SetSelectedGameObject(firstMenuSelectable.gameObject);
            return;
        }

        StartCoroutine(AnimateSettingOut());
    }

    // ===== Anim chỉ áp dụng cho Setting =====
    private IEnumerator AnimateSettingIn()
    {
        isAnimating = true;

        float t = 0f;
        Vector2 from = new Vector2(offscreenX, settingRootRect.anchoredPosition.y);
        Vector2 to = new Vector2(settingOnX, settingRootRect.anchoredPosition.y);

        while (t < slideTime || t < fadeTime)
        {
            t += Time.deltaTime;
            float s = EaseOutCubic(Mathf.Clamp01(t / slideTime));
            float f = EaseOutCubic(Mathf.Clamp01(t / fadeTime));

            settingRootRect.anchoredPosition = Vector2.Lerp(from, to, s);
            settingGroup.alpha = Mathf.Lerp(0f, 1f, f);

            yield return null;
        }

        // Kết thúc: Setting hiển thị, Menu tắt (menu không animate)
        if (canvasMenuRoot) canvasMenuRoot.SetActive(false);
        if (canvasSettingRoot) canvasSettingRoot.SetActive(true);

        settingGroup.alpha = 1f;
        settingGroup.interactable = true;
        settingGroup.blocksRaycasts = true;

        if (firstSettingSelectable)
            EventSystem.current.SetSelectedGameObject(firstSettingSelectable.gameObject);

        isAnimating = false;
    }

    private IEnumerator AnimateSettingOut()
    {
        isAnimating = true;

        float t = 0f;
        Vector2 from = new Vector2(settingOnX, settingRootRect.anchoredPosition.y);
        Vector2 to = new Vector2(offscreenX, settingRootRect.anchoredPosition.y);

        // Khoá tương tác Setting trong lúc out
        settingGroup.interactable = false;
        settingGroup.blocksRaycasts = false;

        while (t < slideTime || t < fadeTime)
        {
            t += Time.deltaTime;
            float s = EaseOutCubic(Mathf.Clamp01(t / slideTime));
            float f = EaseOutCubic(Mathf.Clamp01(t / fadeTime));

            settingRootRect.anchoredPosition = Vector2.Lerp(from, to, s);
            settingGroup.alpha = Mathf.Lerp(1f, 0f, f);

            yield return null;
        }

        // Tắt Setting, bật Menu (Menu không animate)
        if (canvasSettingRoot) canvasSettingRoot.SetActive(false);
        if (canvasMenuRoot) canvasMenuRoot.SetActive(true);

        settingGroup.alpha = 0f;

        if (firstMenuSelectable)
            EventSystem.current.SetSelectedGameObject(firstMenuSelectable.gameObject);

        isAnimating = false;
    }

    // ===== Helpers =====
    private void SetupCanvas(GameObject root, int sorting)
    {
        if (!root) return;
        var cvs = root.GetComponent<Canvas>();
        if (cvs)
        {
            cvs.renderMode = RenderMode.ScreenSpaceOverlay;
            cvs.sortingOrder = sorting;
        }
        if (!root.GetComponent<GraphicRaycaster>())
            root.AddComponent<GraphicRaycaster>();
    }

    private float EaseOutCubic(float x) => 1f - Mathf.Pow(1f - x, 3f);

    private void StopBackBlink()
    {
        if (blinkCo != null) { StopCoroutine(blinkCo); blinkCo = null; }
        if (backHintText) backHintText.gameObject.SetActive(false);
    }

    private IEnumerator BlinkBackHint()
    {
        string txt = backBaseText;
        while (canvasSettingRoot != null && canvasSettingRoot.activeSelf)
        {
            float t = (Mathf.Sin(Time.time * blinkSpeed) + 1f) * 0.5f;
            float a = Mathf.Lerp(blinkMinAlpha, blinkMaxAlpha, t);
            backHintText.text = $"<alpha=#{Mathf.RoundToInt(a * 255):X2}>{txt}";
            yield return null;
        }
    }
}
