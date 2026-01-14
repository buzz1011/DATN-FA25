using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ScreenFader : MonoBehaviour
{
    public Image fadeImage;         // Ảnh đen phủ full màn
    public float fadeDuration = 1f; // Thời gian fade

    void Start()
    {
        fadeImage.gameObject.SetActive(true);
    }

    private void Awake()
    {
        if (fadeImage != null)
            fadeImage.color = new Color(0, 0, 0, 0);
        
    }

    public IEnumerator FadeOut()
    {
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            if (fadeImage != null)
                fadeImage.color = new Color(0, 0, 0, Mathf.Lerp(0, 1, t / fadeDuration));
            yield return null;
        }
    }

    public IEnumerator FadeIn()
    {
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            if (fadeImage != null)
                fadeImage.color = new Color(0, 0, 0, Mathf.Lerp(1, 0, t / fadeDuration));
            yield return null;
        }
    }
}
