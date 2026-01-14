using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class WarningTrigger : MonoBehaviour
{
    public GameObject warningIcon; // Gán hình dấu chấm than ở đây
    private bool hasShown = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Kiểm tra nếu đối tượng là Player và chưa hiện cảnh báo trước đó
        if (collision.CompareTag("Player") && !hasShown)
        {
            hasShown = true;
            StartCoroutine(ShowWarning());
        }
    }

    IEnumerator ShowWarning()
    {
        warningIcon.SetActive(true);

        // Nhấp nháy 2 lần
        for (int i = 0; i < 2; i++)
        {
            warningIcon.SetActive(true);
            yield return new WaitForSeconds(0.3f);
            warningIcon.SetActive(false);
            yield return new WaitForSeconds(0.3f);
        }

        // Sau khi nháy xong thì tắt hẳn
        warningIcon.SetActive(false);
    }
}
