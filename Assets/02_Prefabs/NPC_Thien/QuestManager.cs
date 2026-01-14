using UnityEngine;
using TMPro;
using System.Collections;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance;

    [Header("UI")]
    public CanvasGroup questGroup;
    public RectTransform questPanel;
    public TextMeshProUGUI questTitle;
    public TextMeshProUGUI questLog;

    [Header("Settings")]
    public float fadeDuration = 0.6f;

    private bool isFading = false;
    private bool isVisible = false;              // quest đang hiển thị hay không
    public bool IsVisible => isVisible;

    private void Awake()
    {
        Instance = this;

        if (questGroup != null)
            questGroup.alpha = 0;

        if (questPanel != null)
            questPanel.gameObject.SetActive(false);

        isVisible = false;
    }

    // Gọi để set quest mới (và tự fade in/out)
    public void SetQuest(string title, string description)
    {
        StartCoroutine(SwitchQuest(title, description));
    }

    // Ẩn quest ngay lập tức (dùng khi bắt đầu nói chuyện)
    public void HideInstant()
    {
        if (questGroup == null || questPanel == null) return;

        StopAllCoroutines();
        isFading = false;

        questGroup.alpha = 0f;
        questPanel.gameObject.SetActive(false);
        isVisible = false;
    }

    // (Tuỳ chọn) Hiện lại quest ngay lập tức nếu cần
    public void ShowInstant()
    {
        if (questGroup == null || questPanel == null) return;

        questPanel.gameObject.SetActive(true);
        questGroup.alpha = 1f;
        isVisible = true;
    }

    private IEnumerator SwitchQuest(string title, string description)
    {
        if (isFading) yield break;
        isFading = true;

        // 1) Fade out quest cũ
        float t = 0f;
        if (questPanel != null) questPanel.gameObject.SetActive(true); // đề phòng đang tắt

        while (t < fadeDuration)
        {
            if (questGroup != null)
                questGroup.alpha = Mathf.Lerp(1f, 0f, t / fadeDuration);

            t += Time.deltaTime;
            yield return null;
        }

        if (questGroup != null) questGroup.alpha = 0f;
        if (questPanel != null) questPanel.gameObject.SetActive(false);
        isVisible = false;

        // 2) Gán nội dung mới
        if (questTitle != null) questTitle.text = title;
        if (questLog != null) questLog.text = description;

        // 3) Fade in quest mới
        if (questPanel != null) questPanel.gameObject.SetActive(true);
        t = 0f;
        while (t < fadeDuration)
        {
            if (questGroup != null)
                questGroup.alpha = Mathf.Lerp(0f, 1f, t / fadeDuration);

            t += Time.deltaTime;
            yield return null;
        }

        if (questGroup != null) questGroup.alpha = 1f;
        isVisible = true;
        isFading = false;
    }
}
