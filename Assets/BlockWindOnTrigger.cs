using UnityEngine;

public class BlockWindOnTrigger : MonoBehaviour
{
    public WindZone windZone;
    public string pushableTag = "Pushable";
    private int pushableInside = 0;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(pushableTag)) return;

        pushableInside++;
        windZone.SetBlocked(pushableInside > 0);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag(pushableTag)) return;

        pushableInside--;
        windZone.SetBlocked(pushableInside > 0);
    }
}
