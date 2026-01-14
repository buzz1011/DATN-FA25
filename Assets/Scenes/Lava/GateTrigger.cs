using UnityEngine;

public class GateTrigger : MonoBehaviour
{
    public GateController gate; // drag cổng vào đây trong Inspector

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            gate.DropGate();
        }
    }
}
