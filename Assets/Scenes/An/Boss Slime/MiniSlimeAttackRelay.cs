using System.Collections.Generic;
using UnityEngine;

public class MiniSlimeAttackRelay : MonoBehaviour
{
    public List<SlimeSpikeHitbox> spikes = new List<SlimeSpikeHitbox>();

    // GỌI từ Animation Event trong clip "Slime A Attack"
    public void AttackOn()
    {
        foreach (var s in spikes) if (s) s.Arm();
    }

    public void AttackOff()
    {
        foreach (var s in spikes) if (s) s.Disarm();
    }
}
