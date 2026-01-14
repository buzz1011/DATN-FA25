using UnityEngine;
using UnityEngine.Playables;

public class BossTimelineTrigger : MonoBehaviour
{
    public PlayableDirector timeline;
    public MonoBehaviour bossAI;

    public GameObject CameraCutScene;   
    public GameObject mainCamera;

    private bool isPlayed = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isPlayed)
        {
            isPlayed = true;
            timeline.enabled = true;
            StartTimeline();
        }
    }

    void StartTimeline()
    {
        if (CameraCutScene != null)
            CameraCutScene.SetActive(true);

        if (mainCamera != null)
            mainCamera.SetActive(false);


        if (bossAI != null)
            bossAI.enabled = false;

        timeline.Play();


        timeline.stopped += OnTimelineFinished;
    }

    void OnTimelineFinished(PlayableDirector director)
    {
        if (bossAI != null)
            bossAI.enabled = true;

        if (CameraCutScene != null)
            CameraCutScene.SetActive(false);
        if (mainCamera != null)
            mainCamera.SetActive(true);
        timeline.stopped -= OnTimelineFinished;

        

    }
}
