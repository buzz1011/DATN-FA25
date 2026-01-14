using UnityEngine;
using System;

public class BossDetection : MonoBehaviour
{
    public Transform player;
    public float detectRange = 8f;

    public event Action OnPlayerDetected;
    public event Action OnPlayerLost;

    private bool isPlayerDetected;

    void Start()
    {
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        float distance = Vector2.Distance(transform.position, player.position);

        if (!isPlayerDetected && distance <= detectRange)
        {
            isPlayerDetected = true;
            OnPlayerDetected?.Invoke();
        }
        else if (isPlayerDetected && distance > detectRange + 2f) // thêm buffer
        {
            isPlayerDetected = false;
            OnPlayerLost?.Invoke();
        }
    }

}
