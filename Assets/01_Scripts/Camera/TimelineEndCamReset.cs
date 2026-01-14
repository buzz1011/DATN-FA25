using UnityEngine;
using Unity.Cinemachine;

public class TimelineEndCamReset : MonoBehaviour
{
    public CinemachineCamera playerCam;

    public void ResetCamera()
    {
        playerCam.Priority = 50;
        Debug.Log("🔁 Camera reset về FollowCam");
    }
}
