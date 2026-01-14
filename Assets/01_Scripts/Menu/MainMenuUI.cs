using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;

public class MainMenuUI : MonoBehaviour
{
    [Header("Panels (with CanvasGroup)")]
    [SerializeField] private CanvasGroup mainMenuGroup;
    [SerializeField] private CanvasGroup settingGroup;

    [Header("Title (fade trực tiếp, không cần CanvasGroup)")]
    [SerializeField] private GameObject titleObject; // đối tượng chứa chữ title
    private Graphic[] titleGraphics; // chứa Image/Text/TMP_Text để đổi alpha

    [Header("Settings")]
    [SerializeField] private float transitionDuration = 0.5f;
    [SerializeField] private SettingUI settingUI;

    private void Start()
    {
        // Lấy toàn bộ component đồ họa trong title (Image, Text, TMP_Text...)
        if (titleObject != null)
            titleGraphics = titleObject.GetComponentsInChildren<Graphic>(true);

        // Khởi tạo trạng thái
        if (mainMenuGroup != null)
        {
            mainMenuGroup.alpha = 1f;
            mainMenuGroup.interactable = true;
            mainMenuGroup.blocksRaycasts = true;
        }

        if (settingGroup != null)
        {
            settingGroup.alpha = 0f;
            settingGroup.interactable = false;
            settingGroup.blocksRaycasts = false;
            settingGroup.gameObject.SetActive(false);
        }

        // Đảm bảo title hiển thị
        if (titleObject != null)
            SetTitleAlpha(1f);
    }

    public void OpenSetting()
    {
        StartCoroutine(Transition(mainMenuGroup, settingGroup, true));
        if (titleObject != null)
            StartCoroutine(FadeTitle(false)); // fade out
    }

    public void CloseSetting()
    {
        StartCoroutine(Transition(settingGroup, mainMenuGroup, false));
        if (titleObject != null)
            StartCoroutine(FadeTitle(true)); // fade in
    }

    private IEnumerator Transition(CanvasGroup from, CanvasGroup to, bool openingSetting)
    {
        to.gameObject.SetActive(true);
        to.interactable = false;
        to.blocksRaycasts = false;

        float time = 0f;
        float duration = transitionDuration;

        if (from != null) from.alpha = Mathf.Clamp01(from.alpha);
        to.alpha = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = Mathf.Clamp01(time / duration);
            if (from != null) from.alpha = Mathf.Lerp(1f, 0f, t);
            to.alpha = Mathf.Lerp(0f, 1f, t);
            yield return null;
        }

        if (from != null)
        {
            from.alpha = 0f;
            from.interactable = false;
            from.blocksRaycasts = false;
            from.gameObject.SetActive(false);
        }

        to.alpha = 1f;
        to.interactable = true;
        to.blocksRaycasts = true;

        if (openingSetting && settingUI != null)
        {
            settingUI.OpenDefaultTab();
        }
    }

    // Fade riêng cho title (không cần CanvasGroup)
    private IEnumerator FadeTitle(bool fadeIn)
    {
        float time = 0f;
        float duration = transitionDuration;
        float start = fadeIn ? 0f : 1f;
        float end = fadeIn ? 1f : 0f;

        if (fadeIn)
            titleObject.SetActive(true);

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, time / duration);
            float alpha = Mathf.Lerp(start, end, t);
            SetTitleAlpha(alpha);
            yield return null;
        }

        SetTitleAlpha(end);

        if (!fadeIn)
            titleObject.SetActive(false);
    }

    private void SetTitleAlpha(float alpha)
    {
        if (titleGraphics == null) return;
        foreach (var g in titleGraphics)
        {
            if (g == null) continue;
            Color c = g.color;
            c.a = alpha;
            g.color = c;
        }
    }
}
