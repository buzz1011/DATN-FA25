using UnityEngine;

public class DoorController : MonoBehaviour
{
    public Animator doorAnim;
    public string openTrigger = "Door";

    public void OpenDoor()
    {
        if (doorAnim != null)
            doorAnim.SetTrigger(openTrigger);
    }
}
