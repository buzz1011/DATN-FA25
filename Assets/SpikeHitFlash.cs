using UnityEngine;
using System.Collections;

public class SpikeHitFlash : MonoBehaviour
{
    private SpriteRenderer[] sprites;
    private Color[] originalColors;

    public Color flashColor = Color.white;
    public float flashDuration = 0.1f;
    public int flashCount = 3;

    private bool isFlashing;

    void Start()
    {
        sprites = GetComponentsInChildren<SpriteRenderer>();

        originalColors = new Color[sprites.Length];
        for (int i = 0; i < sprites.Length; i++)
            originalColors[i] = sprites[i].color;
    }

    public void Flash()
    {
        if (!isFlashing)
            StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        isFlashing = true;

        for (int i = 0; i < flashCount; i++)
        {
            foreach (var s in sprites)
                s.color = flashColor;

            yield return new WaitForSeconds(flashDuration);

            for (int j = 0; j < sprites.Length; j++)
                sprites[j].color = originalColors[j];

            yield return new WaitForSeconds(flashDuration);
        }

        isFlashing = false;
    }
}
