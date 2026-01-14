using UnityEngine;

public class MoveVFX : MonoBehaviour
{
    public float moveSpeed = 0.5f;
    public Vector3 direction = Vector3.left;

    void Update()
    {
        transform.position += direction * moveSpeed * Time.deltaTime;
    }
}
