using UnityEngine;

public class GateOpenOnBossDeath : MonoBehaviour
{
    public BossMap1Health boss;
    public Animator gateAnimator;
    public string openTrigger = "OpenGate";

    void Start()
    {
        if (boss != null)
            boss.OnDeathStarted += OpenGate;
    }

    void OpenGate()
    {
        if (gateAnimator != null)
        {
            gateAnimator.SetTrigger(openTrigger);
            Debug.Log("Gate opened!");
        }
    }
}
