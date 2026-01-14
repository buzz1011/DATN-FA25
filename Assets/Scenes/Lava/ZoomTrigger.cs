using UnityEngine;
using Unity.Cinemachine;
using System.Collections;

public class ZoomTrigger : MonoBehaviour
{
    public CinemachineCamera cinemachineCam;
    public float zoomedOutSize = 10f;
    public float normalSize = 5f;
    public float zoomSpeed = 2f;

    [Header("Camera Look Offset Change")]
    public CameraLookAround cameraLook;
    public Vector2 newDefaultOffset = new Vector2(0, 17f);  // giá trị theo ảnh bạn gửi
    private Vector2 oldDefaultOffset;

    private void Start()
    {
        if (cameraLook != null)
            oldDefaultOffset = cameraLook.defaultOffset;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // === Zoom ===
            StopAllCoroutines();
            StartCoroutine(ChangeZoom(zoomedOutSize));

            // === Nâng offset camera ===
            if (cameraLook != null)
                cameraLook.defaultOffset = newDefaultOffset;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // === Trả zoom bình thường ===
            StopAllCoroutines();
            StartCoroutine(ChangeZoom(normalSize));

            // === Trả offset camera về cũ ===
            if (cameraLook != null)
                cameraLook.defaultOffset = oldDefaultOffset;
        }
    }

    private IEnumerator ChangeZoom(float targetSize)
    {
        float startSize = cinemachineCam.Lens.OrthographicSize;
        float elapsed = 0f;

        while (elapsed < 1f)
        {
            elapsed += Time.deltaTime * zoomSpeed;
            cinemachineCam.Lens.OrthographicSize =
                Mathf.Lerp(startSize, targetSize, elapsed);
            yield return null;
        }

        cinemachineCam.Lens.OrthographicSize = targetSize;
    }
}
