using UnityEngine;
using System.Collections;

public class BridgePreviewTrigger : MonoBehaviour
{
    public GameObject bridgePreviewUI; // RawImage UI
    public Camera bridgeCamera;
    public float showTime = 3f;
    bool triggered = false;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!triggered && collision.CompareTag("Player"))
        {
            triggered = true;
            StartCoroutine(ShowPreview());
            // Gọi animation sập cầu ở đây
        }
    }

    IEnumerator ShowPreview()
    {
        bridgePreviewUI.SetActive(true);
        bridgeCamera.enabled = true;

        yield return new WaitForSeconds(showTime);

        bridgePreviewUI.SetActive(false);
        bridgeCamera.enabled = false;
    }
}
