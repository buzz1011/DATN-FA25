using UnityEngine;

public class RockTrigger : MonoBehaviour
{
    [Header("Kéo cục đá cần điều khiển vào đây")]
    public FallingRock rockToDrop;

    private bool triggered = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!triggered && collision.CompareTag("Player"))
        {
            triggered = true;
            rockToDrop.DropRock();
        }
    }
}
