using UnityEngine;

public class MoveCutsceneObjectsToCamera : MonoBehaviour
{
    [Header("Kéo Transform 'CutsceneAnchor' (con của Main Camera) vào đây")]
    public Transform cameraAnchor;

    [Header("Kéo các object cần luôn ở trước mắt player vào đây")]
    public Transform[] objectsToMove;

    private void Start()
    {
        if (cameraAnchor == null)
        {
            // Tự tìm CutsceneAnchor nếu bạn đặt đúng tên
            var cam = Camera.main;
            if (cam != null)
            {
                Transform found = cam.transform.Find("CutsceneAnchor");
                if (found != null) cameraAnchor = found;
            }
        }

        if (cameraAnchor == null)
        {
            Debug.LogError("[MoveCutsceneObjectsToCamera] Chưa gán cameraAnchor (CutsceneAnchor).");
            return;
        }

        if (objectsToMove == null || objectsToMove.Length == 0)
        {
            Debug.LogWarning("[MoveCutsceneObjectsToCamera] Chưa gán objectsToMove.");
            return;
        }

        for (int i = 0; i < objectsToMove.Length; i++)
        {
            if (objectsToMove[i] == null) continue;

            // Giữ nguyên vị trí hiện tại trong world khi chuyển parent
            objectsToMove[i].SetParent(cameraAnchor, true);
        }
    }
}
