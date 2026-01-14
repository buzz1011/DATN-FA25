using UnityEngine;
using UnityEngine.Playables;

public class SkipTimeline : MonoBehaviour
{
    [Header("Timeline")]
    public PlayableDirector director;

    [Header("Các Object cần xóa khi skip")]
    public GameObject[] cutsceneObjects;

    private void Update()
    {
        // Khi timeline đang chạy thì nghe phím bất kỳ
        if (director != null && director.state == PlayState.Playing)
        {
            if (Input.anyKeyDown)
            {
                Skip();
            }
        }
    }

    public void Skip()
    {
        if (director == null) return;

        // Nhảy timeline tới cuối
        director.time = director.duration;
        director.Evaluate();

        // Xóa tất cả object cutscene
        foreach (var obj in cutsceneObjects)
        {
            if (obj != null)
                Destroy(obj);
        }
    }
}
