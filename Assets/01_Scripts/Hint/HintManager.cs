    using System.Collections;
    using UnityEngine;
    using TMPro;

    public class HintManager : MonoBehaviour
    {
        public static HintManager Instance;

        [Header("UI Elements")]
        public GameObject hintCanvas;
        public TextMeshProUGUI hintText;
        public float fadeSpeed = 2f;
        public float typingSpeed = 0.05f; // tốc độ hiện từng ký tự

        private CanvasGroup canvasGroup;
        private Coroutine fadeCoroutine;
        private Coroutine typingCoroutine;

        void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);

            canvasGroup = hintCanvas.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = hintCanvas.AddComponent<CanvasGroup>();

            hintCanvas.SetActive(false);
            canvasGroup.alpha = 0f;
        }

        public void ShowHint(string message, float displayTime = 3f)
        {
            hintCanvas.SetActive(true);
            if (fadeCoroutine != null)
                StopCoroutine(fadeCoroutine);
            if (typingCoroutine != null)
                StopCoroutine(typingCoroutine);

            fadeCoroutine = StartCoroutine(FadeCanvas(1f));
            typingCoroutine = StartCoroutine(TypeText(message));

            CancelInvoke(nameof(HideHint));
            Invoke(nameof(HideHint), displayTime);
        }

        public void HideHint()
        {
            if (fadeCoroutine != null)
                StopCoroutine(fadeCoroutine);
            if (typingCoroutine != null)
                StopCoroutine(typingCoroutine);
            fadeCoroutine = StartCoroutine(FadeCanvas(0f));
        }

        IEnumerator FadeCanvas(float target)
        {
            float start = canvasGroup.alpha;
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * fadeSpeed;
                canvasGroup.alpha = Mathf.Lerp(start, target, t);
                yield return null;
            }
            canvasGroup.alpha = target;
            if (target == 0f)
                hintCanvas.SetActive(false);
        }

        IEnumerator TypeText(string message)
        {
            hintText.text = "";
            foreach (char c in message)
            {
                hintText.text += c;
                yield return new WaitForSeconds(typingSpeed);
            }
        }
    }
