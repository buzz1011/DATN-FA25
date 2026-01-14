using UnityEngine;

public class TestShake : MonoBehaviour
{
    public CameraShake shake;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
            StartCoroutine(shake.Shake(0.4f, 0.2f));
    }
}
