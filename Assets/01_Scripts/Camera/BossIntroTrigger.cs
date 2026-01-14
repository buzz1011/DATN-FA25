using UnityEngine;
using UnityEngine.Playables;
using Unity.Cinemachine;
using System.Collections;
using FirstGearGames.SmoothCameraShaker;

[RequireComponent(typeof(BoxCollider2D))]
public class BossIntroTrigger : MonoBehaviour
{
    [Header("Cameras")]
    public CinemachineCamera followCam;
    public CinemachineCamera bossCam;

    [Header("Boss Animation")]
    public Animator bossAnimator;
    public string roarTrigger = "Roar";
    public float roarDuration = 2f;

    [Header("Timeline")]
    public PlayableDirector timeline;

    [Header("Camera Shake")]
    public ShakeData shakeData;
    public float shakeDelay = 0.6f;

    [Header("Blend Timing")]
    public float camBlendDelay = 0.7f;
    public float roarStartDelay = 1f;

    private bool triggered = false;
    private BossBehavior bossBehavior;
    private Transform cachedPlayer;

    // Start: Chặn Boss ngay lập tức khi vào map
    private void Start()
    {
        if (bossAnimator != null)
            bossBehavior = bossAnimator.GetComponentInParent<BossBehavior>();

        if (bossBehavior != null)
        {
            bossBehavior.isWaitingForIntro = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (!col.CompareTag("Player")) return;
        if (triggered) return;

        triggered = true;
        cachedPlayer = col.transform;

        // Lấy lại ref cho chắc
        if (bossBehavior == null && bossAnimator != null)
            bossBehavior = bossAnimator.GetComponentInParent<BossBehavior>();

        if (bossBehavior != null)
        {
            bossBehavior.isIntroPlaying = true;
            // Nếu BossArea lỡ kích hoạt thì dừng ngay
            bossBehavior.StopMainAIIfRunning();
            bossBehavior.ResetAIOnPlayerDeath();
            
            // Khóa Boss lại
            bossBehavior.isWaitingForIntro = true;
            bossBehavior.enabled = true;
        }

        StartCoroutine(BossIntroRoutine());
    }

    private IEnumerator BossIntroRoutine()
    {
        if (bossCam) bossCam.Priority = 20;
        if (followCam) followCam.Priority = 10;

        yield return new WaitForSeconds(camBlendDelay);
        yield return new WaitForSeconds(roarStartDelay);

        if (bossAnimator)
        {
            bossAnimator.ResetTrigger(roarTrigger);
            bossAnimator.SetTrigger(roarTrigger);
        }

        float t = 0f;
        if (shakeData != null && shakeDelay > 0f)
        {
            yield return new WaitForSeconds(shakeDelay);
            t += shakeDelay;
            CameraShakerHandler.Shake(shakeData);
        }

        float remain = roarDuration - t;
        if (remain > 0f)
            yield return new WaitForSeconds(remain);

        if (timeline != null)
        {
            timeline.gameObject.SetActive(true);
            timeline.stopped -= OnTimelineFinished;
            timeline.stopped += OnTimelineFinished;
            timeline.Play();
        }
        else
        {
            EndIntro();
        }
    }

    void OnTimelineFinished(PlayableDirector director)
    {
        if (timeline != null)
            timeline.stopped -= OnTimelineFinished;

        EndIntro();
    }

    void EndIntro()
    {
        AudioManager.Instance.PlayMusic("GameTheme");

        if (bossCam) bossCam.Priority = 10;
        if (followCam) followCam.Priority = 20;

        if (bossBehavior != null)
        {
            // Mở khóa cho Boss
            bossBehavior.isIntroPlaying = false;
            bossBehavior.isWaitingForIntro = false;

            // Bắt đầu đánh (Hàm ForceStartWithPlayer bên BossBehavior sẽ tự bật UI)
            if (cachedPlayer != null)
            {
                bossBehavior.ForceStartWithPlayer(cachedPlayer);
            }
        }

        Destroy(gameObject);
    }
}