using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class PauseGame : MonoBehaviour
{
    [Header("UI")]
    public GameObject pauseCanvas;     // màn hình pause
    public GameObject optionCanvas;    // màn hình option
    public RectTransform panel;
    public TextMeshProUGUI pressEscText;

    [Header("Pop Effects")]
    public float popInDuration = 0.25f;
    public float popOutDuration = 0.2f;
    public float popScale = 1.15f;

    private bool isPaused = false;
    private bool isInOption = false;

    void Start()
    {
        pauseCanvas.SetActive(false);
        optionCanvas.SetActive(false);
        if (pressEscText) pressEscText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!isPaused) Pause();
            else
            {
                if (isInOption)
                    CloseOption();
                else
                    Resume();
            }
        }
    }

    // ================= PAUSE =================
    public void Pause()
    {
        pauseCanvas.SetActive(true);
        optionCanvas.SetActive(false);

        Time.timeScale = 0f;
        isPaused = true;
        isInOption = false;

        if (pressEscText) pressEscText.gameObject.SetActive(true);

        StartCoroutine(PopInEffect(panel));
    }

    IEnumerator PopInEffect(RectTransform targetPanel)
    {
        targetPanel.localScale = Vector3.zero;

        float t = 0;
        while (t < popInDuration)
        {
            t += Time.unscaledDeltaTime;
            float p = t / popInDuration;

            float scale;
            if (p < 0.7f)
                scale = Mathf.Lerp(0f, popScale, p / 0.7f);
            else
                scale = Mathf.Lerp(popScale, 1f, (p - 0.7f) / 0.3f);

            targetPanel.localScale = new Vector3(scale, scale, 1);
            yield return null;
        }

        targetPanel.localScale = Vector3.one;
    }

    // ================= RESUME =================
    public void Resume()
    {
        StartCoroutine(PopOutEffect(panel, () =>
        {
            pauseCanvas.SetActive(false);
            optionCanvas.SetActive(false);

            Time.timeScale = 1f;
            isPaused = false;
            isInOption = false;

            if (pressEscText) pressEscText.gameObject.SetActive(false);
        }));
    }

    IEnumerator PopOutEffect(RectTransform targetPanel, System.Action onComplete)
    {
        float t = 0;

        while (t < popOutDuration)
        {
            t += Time.unscaledDeltaTime;
            float p = t / popOutDuration;

            float scale = Mathf.Lerp(1f, 0f, p);
            targetPanel.localScale = new Vector3(scale, scale, 1);

            yield return null;
        }

        targetPanel.localScale = Vector3.zero;

        onComplete?.Invoke();
    }

    // ================= OPTION MENU =================
    public void OpenOption()
    {
        pauseCanvas.SetActive(false);
        optionCanvas.SetActive(true);

        isInOption = true;

        // lấy panel trong OptionCanvas
        RectTransform optionPanel = optionCanvas.transform.GetChild(0).GetComponent<RectTransform>();
        StartCoroutine(PopInEffect(optionPanel));
    }

    public void CloseOption()
    {
        // panel option
        RectTransform optionPanel = optionCanvas.transform.GetChild(0).GetComponent<RectTransform>();

        StartCoroutine(PopOutEffect(optionPanel, () =>
        {
            optionCanvas.SetActive(false);
            Pause(); // quay lại pause menu
        }));
    }

    // ================= RESTART =================
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // ================= QUIT =================
    public void QuitGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }
}
