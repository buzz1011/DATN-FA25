using UnityEngine;

public class AfterimageEffect : MonoBehaviour
{
    public float fadeSpeed = 7f;
    private SpriteRenderer sr;
    private Color color;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        color = sr.color;
    }

    void Update()
    {
        color.a -= fadeSpeed * Time.deltaTime;
        sr.color = color;
        if (color.a <= 0f) Destroy(gameObject);
    }
}
