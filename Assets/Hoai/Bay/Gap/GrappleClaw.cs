using UnityEngine;

public class GrappleClaw : MonoBehaviour
{
    private GrappleTrap trapController;

    void Start()
    {
        trapController = GetComponentInParent<GrappleTrap>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (trapController == null) return;

        if (other.CompareTag("Player"))
        {
            // Báo cho Base biết đã bắt trúng Player
            trapController.OnClawHitPlayer(other.transform);
        }
        else if (other.CompareTag("Ground") || other.CompareTag("Wall"))
        {
            // Báo cho Base biết đã trúng tường -> Thu về
            trapController.OnClawHitGround();
        }
    }
}