using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneTrans : MonoBehaviour
{
    [Header("References")]
    public Animator circleAnimator;
    public float transitionDelay = 1f; // thời gian chờ trước khi load scene (bằng đúng độ dài anim End)

    [Header("Next Scene")]
    public string nextSceneName = "Map1";

    private bool isTransitioning = false;

    public void PlaySceneTransition()
    {
        if (isTransitioning) return;
        isTransitioning = true;
        StartCoroutine(DoTransition());
    }

    IEnumerator DoTransition()
    {
        // Gọi animation đóng màn hình
        if (circleAnimator != null)
        {
            circleAnimator.SetTrigger("Start");
        }

        // Chờ animation CircleWipe_End chạy xong
        yield return new WaitForSeconds(transitionDelay);

        // Load scene mới
        SceneManager.LoadScene(nextSceneName);
    }

    // Khi scene mới được load → animator sẽ tự động play "CircleWipe_Start"
    void Start()
    {
        if (circleAnimator != null && SceneManager.GetActiveScene().name == nextSceneName)
        {
            // Khi vào scene mới thì phát hoạt ảnh mở màn hình
            circleAnimator.Play("CircleWipe_Start", 0, 0);
        }
    }
}
