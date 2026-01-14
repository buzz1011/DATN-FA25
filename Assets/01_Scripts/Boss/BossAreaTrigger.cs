using UnityEngine;
using System;

[DisallowMultipleComponent]
public class BossAreaTrigger : MonoBehaviour
{
    [Tooltip("Tag của player")]
    public string playerTag = "Player";

    public bool IsPlayerInside { get; private set; }

    public event Action<Transform> OnPlayerEntered;
    public event Action OnPlayerExited;

    private Transform cachedPlayer;

    private void SetInside(Transform player)
    {
        if (IsPlayerInside) return;
        IsPlayerInside = true;
        cachedPlayer = player;
        OnPlayerEntered?.Invoke(player);
    }

    private void SetOutside()
    {
        if (!IsPlayerInside) return;
        IsPlayerInside = false;
        cachedPlayer = null;
        OnPlayerExited?.Invoke();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
            SetInside(other.transform);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
            SetOutside();
    }

    // Quan trọng: nếu player respawn ngay trong vùng (không phát Enter),
    // OnTriggerStay sẽ bắt và kích hoạt lại.
    private void OnTriggerStay2D(Collider2D other)
    {
        if (!IsPlayerInside && other.CompareTag(playerTag))
            SetInside(other.transform);
    }
}
