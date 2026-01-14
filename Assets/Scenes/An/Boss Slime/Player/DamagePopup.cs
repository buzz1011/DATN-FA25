using UnityEngine;
using TMPro;

public class DamagePopup : MonoBehaviour
{
    public TextMeshPro text;
    public float riseSpeed = 1.4f;
    public float life = 0.6f;
    public Vector2 randomJitter = new Vector2(0.25f, 0.15f);

    public void Show(int dmg)
    {
        if (!text) text = GetComponentInChildren<TextMeshPro>();
        text.text = dmg.ToString();
        transform.position += (Vector3)new Vector2(
            Random.Range(-randomJitter.x, randomJitter.x),
            Random.Range(0f, randomJitter.y)
        );
        Destroy(gameObject, life);
    }

    void Update(){ transform.position += Vector3.up * (riseSpeed * Time.deltaTime); }
}
