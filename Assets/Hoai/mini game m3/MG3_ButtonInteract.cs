using UnityEngine;

public class MG3_ButtonInteract : MonoBehaviour
{
    public MG3_BridgeController bridge;
    public MG3_EnemyGuard enemy;
    public float interactRange = 2f;

    private Transform player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        float dist = Vector2.Distance(transform.position, player.position);

        if (dist <= interactRange)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                enemy.bridgeCollapsed = true;
                bridge.LowerBridge();
            }
        }
    }
}
