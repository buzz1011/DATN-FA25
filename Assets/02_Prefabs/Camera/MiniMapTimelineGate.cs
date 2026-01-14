using UnityEngine;
using UnityEngine.Playables;   // dùng cho Timeline

public class MiniMapTimelineGate : MonoBehaviour
{
    [Header("MiniMap Root (UI hoặc Camera)")]
    public GameObject minimapRoot;          // kéo Canvas hoặc MiniMapFrame vào đây

    [Header("Intro Timeline")]
    public PlayableDirector introTimeline;  // kéo PlayableDirector của timeline vào

    private void Awake()
    {
        // Ẩn minimap lúc đầu
        if (minimapRoot != null)
            minimapRoot.SetActive(false);

        // Lắng nghe sự kiện Timeline kết thúc
        if (introTimeline != null)
            introTimeline.stopped += OnTimelineStopped;
    }

    private void OnDestroy()
    {
        if (introTimeline != null)
            introTimeline.stopped -= OnTimelineStopped;
    }

    // Hàm được gọi khi Timeline chạy xong
    private void OnTimelineStopped(PlayableDirector director)
    {
        ShowMiniMap();
    }

    // Nếu muốn gọi bằng Signal trong Timeline thì dùng hàm này
    public void ShowMiniMap()
    {
        if (minimapRoot != null)
            minimapRoot.SetActive(true);
    }
}
