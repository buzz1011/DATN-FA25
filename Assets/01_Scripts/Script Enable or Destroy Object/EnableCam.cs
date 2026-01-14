using UnityEngine;

public class EnableCam : MonoBehaviour
{
  public Camera cam;

    public void OnEnableCam()
    {
        cam.enabled = true;
    }
}
