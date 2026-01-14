using UnityEngine;

public class FollowVisual : MonoBehaviour
{
    [Tooltip("Kéo object Visual vào đây")]
    public Transform visual;

    void LateUpdate()
    {
        if (visual != null)
        {
            transform.position = visual.position;
        }
    }
}
