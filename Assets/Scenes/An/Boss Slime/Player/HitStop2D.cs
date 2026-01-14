using System.Collections;
using UnityEngine;
public class KeepAlive : MonoBehaviour { void Awake(){ DontDestroyOnLoad(gameObject); } }
public class HitStop2D : MonoBehaviour
{
    public static HitStop2D I;
    [Range(0f, 1f)] public float minTimeScale = 0.0f;

    void Awake() { if (!I) I = this; }

    public void Stop(float duration, float timeScale = 0f)
    {
        if (!isActiveAndEnabled) return;
        StopAllCoroutines();
        StartCoroutine(CoStop(Mathf.Max(0f, duration), Mathf.Max(minTimeScale, timeScale)));
    }

    IEnumerator CoStop(float d, float ts)
    {
        float prev = Time.timeScale;
        Time.timeScale = ts;
        yield return new WaitForSecondsRealtime(d);
        Time.timeScale = prev;
    }
}
