using UnityEngine;
using UnityEngine.Playables;

public class EnablePortalAfterCutscene : MonoBehaviour
{
    [Header("Cutscene director")]
    public PlayableDirector director;

    [Header("Portal to enable after cutscene")]
    public GameObject portal;

    private void Awake()
    {
        if (director != null)
            director.stopped += OnCutsceneStopped;
    }

    private void OnDestroy()
    {
        if (director != null)
            director.stopped -= OnCutsceneStopped;
    }

    private void Start()
    {
        if (portal != null)
            portal.SetActive(false); // đảm bảo vào game là tắt
    }

    private void OnCutsceneStopped(PlayableDirector d)
    {
        if (portal != null)
            portal.SetActive(true);
    }
}
