using UnityEngine;
using UnityEngine.Playables;   // QUAN TRỌNG: để dùng PlayableDirector

public class MinimapAfterCutscene : MonoBehaviour
{
    [Header("Tham chiếu")]
    [Tooltip("GameObject gốc của minimap: gồm camera + canvas minimap")]
    public GameObject minimapRoot;

    [Tooltip("PlayableDirector của cutscene intro đầu game")]
    public PlayableDirector introDirector;

    private void Awake()
    {
        // Khi vừa vào game -> tắt minimap
        if (minimapRoot != null)
            minimapRoot.SetActive(false);
    }

    private void OnEnable()
    {
        if (introDirector != null)
            introDirector.stopped += OnCutsceneFinished;
    }

    private void OnDisable()
    {
        if (introDirector != null)
            introDirector.stopped -= OnCutsceneFinished;
    }

    // Hàm này được gọi khi Timeline kết thúc
    private void OnCutsceneFinished(PlayableDirector director)
    {
        if (minimapRoot != null)
            minimapRoot.SetActive(true);
    }
}
