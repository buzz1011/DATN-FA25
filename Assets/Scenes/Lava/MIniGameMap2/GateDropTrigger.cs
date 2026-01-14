using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class GateMiniGameTrigger : MonoBehaviour
{
    [Header("Gate")]
    public Rigidbody2D gateRb;
    private bool gateDropped = false;

    [Header("UI Countdown")]
    public GameObject countdownUI;
    public TMP_Text countdownText;

    [Header("Mini Game")]
    public GameObject trapsController;
    public float startCountdown = 3f;   // 3 → 2 → 1
    public float miniGameTime = 20f;    // thời gian minigame

    private void Start()
    {
        countdownUI.SetActive(false);

        if (trapsController != null)
            trapsController.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (gateDropped) return;

        if (collision.CompareTag("Player"))
        {
            gateDropped = true;

            gateRb.bodyType = RigidbodyType2D.Dynamic;

            StartCoroutine(StartCountdown());
        }
    }

    IEnumerator StartCountdown()
    {
        countdownUI.SetActive(true);

        // ----------------------------
        // Đếm 3 → 2 → 1
        // ----------------------------
        float t = startCountdown;
        while (t > 0)
        {
            countdownText.text = Mathf.Ceil(t).ToString();
            t -= Time.deltaTime;
            yield return null;
        }

        countdownText.text = "GO!";
        yield return new WaitForSeconds(0.5f);

        // Bắt đầu minigame
        if (trapsController != null)
            trapsController.SetActive(true);

        // ----------------------------
        // BẮT ĐẦU ĐẾM NGƯỢC 20S
        // ----------------------------
        StartCoroutine(MiniGameTimer());
    }

    IEnumerator MiniGameTimer()
    {
        float t = miniGameTime;

        while (t > 0)
        {
            countdownText.text = Mathf.Ceil(t).ToString();
            t -= Time.deltaTime;
            yield return null;
        }

        // Hết giờ
        countdownText.text = "TIME UP!";
        yield return new WaitForSeconds(1f);

        countdownUI.SetActive(false);

        // Bạn muốn khi hết giờ thì làm gì: mở cổng, kill player, teleport?
        // Mình có thể làm tiếp theo ý bạn.
    }
}
