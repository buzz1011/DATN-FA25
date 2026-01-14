using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class MenuHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Hover Images")]
    public Image[] hoverImages;

    [Header("Text Effect")]
    public TextMeshProUGUI menuText;
    public Color hoverColor = Color.yellow;

    public float scaleDuration = 1.1f;

    private Color originalColor;
    private Vector3 originalScale;
    private Coroutine scaleRoutine;

    void Start()
    {
        // Ẩn image khi chưa hover
        foreach (var img in hoverImages)
        {
            if (img != null) img.enabled = false;
        }

        if (menuText != null) originalColor = menuText.color;
        originalScale = transform.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        foreach (var img in hoverImages)
        {
            if (img != null) img.enabled = true;
        }

        if (menuText != null)
        {
            menuText.color = hoverColor;
            StartScale(originalScale * scaleDuration);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        foreach (var img in hoverImages)
        {
            if (img != null) img.enabled = false;
        }

        if (menuText != null)
        {
            menuText.color = originalColor;
            StartScale(originalScale);
        }
    }

    private void StartScale(Vector3 targetScale)
    {
        if (scaleRoutine != null) StopCoroutine(scaleRoutine);
        scaleRoutine = StartCoroutine(ScaleOverTime(targetScale, 0.2f));
    }

    private IEnumerator ScaleOverTime(Vector3 target, float duration)
    {
        Vector3 start = transform.localScale;
        float time = 0f;

        while (time < duration)
        {
            transform.localScale = Vector3.Lerp(start, target, time / duration);
            time += Time.deltaTime;
            yield return null;
        }
        transform.localScale = target;
    }
}
