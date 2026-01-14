using UnityEngine;

public class WindZone : MonoBehaviour
{
    public float windForce = 15f;
    public Vector2 windDirection = Vector2.left;
    private bool blocked = false;

    public void SetBlocked(bool value)
    {
        blocked = value;
        Debug.Log(blocked ? "🌬️ Wind BLOCKED" : "🌬️ Wind ACTIVE");
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (blocked) return;
        if (!other.CompareTag("Player")) return;

        Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.AddForce(windDirection.normalized * windForce, ForceMode2D.Force);
    }
}
