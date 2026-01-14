using UnityEngine;

public class PulseEffect : MonoBehaviour
{
    public float expandSpeed = 2f;
    public float fadeSpeed = 2f;
    public float maxScale = 2f;

    SpriteRenderer sr;

    void Awake() => sr = GetComponent<SpriteRenderer>();

    void OnEnable()
    {
        transform.localScale = Vector3.one * 0.1f;
        var c = sr.color; c.a = 1f; sr.color = c;
    }

    void Update()
    {
        transform.localScale += Vector3.one * expandSpeed * Time.deltaTime;
        var c = sr.color; c.a -= fadeSpeed * Time.deltaTime; sr.color = c;

        if (transform.localScale.x >= maxScale || c.a <= 0f)
            Destroy(gameObject);
    }
}
