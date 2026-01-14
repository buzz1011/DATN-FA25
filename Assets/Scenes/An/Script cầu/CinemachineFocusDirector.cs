using System.Collections;
using UnityEngine;
using Unity.Cinemachine;   // v3 dùng namespace này

public class CinemachineFocusDirector : MonoBehaviour
{
    [Header("References")]
    public CinemachineTargetGroup targetGroup;   // kéo CM_TargetGroup vào
    public Transform player;                     // Player
    public Transform bridgeFocus;                // Empty giữa cầu
    public CinemachineImpulseSource impulse;     // optional: gắn ở Bridge/BridgeFocus để rung

    [Header("Weights")]
    public float bridgeWeight = 3f;              // trọng số cho BridgeFocus khi lia
    public float playerWhileFocus = 0.35f;       // trọng số còn lại cho Player khi lia

    [Header("Timings (s)")]
    public float blendIn  = 0.4f;                // thời gian lia sang cầu
    public float hold     = 1.0f;                // giữ ở cầu
    public float blendOut = 0.6f;                // quay lại Player

    [Header("Shake")]
    public float impulseAmplitude = 1f;

    int _playerIdx = -1, _bridgeIdx = -1;

    void Awake() => EnsureMembers();

    void EnsureMembers()
    {
        if (!targetGroup) return;

        _playerIdx = FindIndex(player);
        if (_playerIdx < 0 && player)
        {
            targetGroup.AddMember(player, 1f, 0f);
            _playerIdx = FindIndex(player);
        }

        _bridgeIdx = FindIndex(bridgeFocus);
        if (_bridgeIdx < 0 && bridgeFocus)
        {
            targetGroup.AddMember(bridgeFocus, 0f, 0f);
            _bridgeIdx = FindIndex(bridgeFocus);
        }
    }

    int FindIndex(Transform t)
    {
        if (!targetGroup || !t) return -1;
        var list = targetGroup.Targets;                   // v3: Targets là List<Target>
        for (int i = 0; i < list.Count; i++)
            if (list[i].Object == t) return i;           // v3: trường tên Object
        return -1;
    }

    public void FocusBridge()
    {
        EnsureMembers();
        Debug.Log("[Camera] FocusBridge() CALLED");
        StopAllCoroutines();
        StartCoroutine(FocusRoutine());
        if (impulse && impulseAmplitude > 0f)
            impulse.GenerateImpulse(impulseAmplitude);
    }

    IEnumerator FocusRoutine()
    {
        if (_playerIdx < 0 || _bridgeIdx < 0) yield break;

        float wp0 = targetGroup.Targets[_playerIdx].Weight;  // v3: Weight/Radius PascalCase
        float wb0 = targetGroup.Targets[_bridgeIdx].Weight;

        // BLEND IN: tăng trọng số cầu, giảm player
        float t = 0f;
        while (t < blendIn)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / Mathf.Max(0.0001f, blendIn));

            var list = targetGroup.Targets;

            var p = list[_playerIdx];
            p.Weight = Mathf.Lerp(wp0, playerWhileFocus, k);
            list[_playerIdx] = p;

            var b = list[_bridgeIdx];
            b.Weight = Mathf.Lerp(wb0, bridgeWeight, k);
            list[_bridgeIdx] = b;

            yield return null;
        }

        // HOLD tại cầu
        yield return new WaitForSeconds(Mathf.Max(0f, hold));

        // BLEND OUT: trả trọng số về
        t = 0f;
        while (t < blendOut)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / Mathf.Max(0.0001f, blendOut));

            var list = targetGroup.Targets;

            var p = list[_playerIdx];
            p.Weight = Mathf.Lerp(playerWhileFocus, 1f, k);
            list[_playerIdx] = p;

            var b = list[_bridgeIdx];
            b.Weight = Mathf.Lerp(bridgeWeight, 0f, k);
            list[_bridgeIdx] = b;

            yield return null;
        }

        // Chốt về mặc định: Player=1, Bridge=0
        {
            var list = targetGroup.Targets;
            var p = list[_playerIdx]; p.Weight = 1f; list[_playerIdx] = p;
            var b = list[_bridgeIdx]; b.Weight = 0f; list[_bridgeIdx] = b;
        }
    }
}
