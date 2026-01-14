using UnityEngine;

public class FlameStreamZMover : MonoBehaviour
{
    public float targetZ = -60f;
    public float disableColliderAtZ = -20f; // khi thu tới mức này → tắt collider

    private float startZ;
    private float duration;
    private float timer;
    private bool isMoving = false;

    private Collider2D col;

    void Start()
    {
        startZ = transform.position.z;
        col = GetComponent<Collider2D>();
    }

    public void StartMove(float moveDuration)
    {
        timer = 0f;
        duration = moveDuration;
        startZ = transform.position.z;
        isMoving = true;

        if (col != null)
            col.enabled = true; // bật lại khi bắt đầu phun
    }

    void Update()
    {
        if (!isMoving) return;

        timer += Time.deltaTime;
        float t = Mathf.Clamp01(timer / duration);

        Vector3 pos = transform.position;
        pos.z = Mathf.Lerp(startZ, targetZ, t);
        transform.position = pos;

        // 🔥 TẮT COLLIDER khi Z đủ thấp
        if (col != null && pos.z <= disableColliderAtZ)
        {
            col.enabled = false;
        }

        if (t >= 1f) isMoving = false;
    }
}
