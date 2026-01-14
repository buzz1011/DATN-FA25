using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SettingUI : MonoBehaviour
{
    [System.Serializable]
    public class TabData
    {
        public Button button;                // Nút bấm
        public GameObject panel;             // Panel hiển thị
        public TextMeshProUGUI buttonText;   // Text của nút
    }

    [Header("Tabs Setup")]
    public TabData[] tabs;

    [Header("Default Tab")]
    [Tooltip("Nếu dùng theo chỉ số, đặt index của tab (vd: 0 = tab đầu).")]
    public int defaultTabIndex = 0;

    [Tooltip("Nếu đặt khác rỗng, ưu tiên mở tab có tên khớp (so với buttonText.text hoặc panel.name).")]
    public string defaultTabKey = "Audio";

    private TabData currentTab;

    private Color normalColor = new Color(1f, 1f, 1f, 0.5f); // mờ
    private Color selectedColor = new Color(1f, 1f, 1f, 1f);   // rõ

    private void Start()
    {
        // Ẩn tất cả panel & reset text, gán sự kiện nút
        foreach (var tab in tabs)
        {
            if (tab.panel != null) tab.panel.SetActive(false);
            if (tab.buttonText != null) tab.buttonText.color = normalColor;

            if (tab.button != null)
            {
                TabData tabCopy = tab; // tránh capture biến
                tab.button.onClick.AddListener(() => OpenTab(tabCopy));
            }
        }

        // Gọi mở tab mặc định
        OpenDefaultTab();
    }

    public void OpenDefaultTab()
    {
        // Nếu có key (ví dụ "Audio") thì ưu tiên tìm theo key
        if (!string.IsNullOrEmpty(defaultTabKey))
        {
            string key = defaultTabKey.Trim().ToLowerInvariant();
            foreach (var tab in tabs)
            {
                if (tab == null) continue;

                string btnTxt = tab.buttonText ? tab.buttonText.text.Trim().ToLowerInvariant() : "";
                string pnlNm = tab.panel ? tab.panel.name.Trim().ToLowerInvariant() : "";

                if (btnTxt == key || pnlNm == key)
                {
                    OpenTab(tab);
                    return;
                }
            }
        }

        // Không tìm thấy theo key -> fallback theo index
        if (tabs != null && tabs.Length > 0)
        {
            int i = Mathf.Clamp(defaultTabIndex, 0, tabs.Length - 1);
            OpenTab(tabs[i]);
        }
    }

    private void OpenTab(TabData newTab)
    {
        // Tắt tab cũ (nếu có)
        if (currentTab != null)
        {
            if (currentTab.panel != null) currentTab.panel.SetActive(false);
            if (currentTab.buttonText != null) currentTab.buttonText.color = normalColor;
        }

        // Bật tab mới
        if (newTab != null)
        {
            if (newTab.panel != null) newTab.panel.SetActive(true);
            if (newTab.buttonText != null) newTab.buttonText.color = selectedColor;

            currentTab = newTab;
        }
    }
}
