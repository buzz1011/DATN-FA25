using UnityEngine;

public class PuzzleActivator : MonoBehaviour
{
    [Header("Puzzle Settings")]
    public int id;
    public PuzzleManager manager;

    [Header("Visuals")]
    public GameObject bulb;
    public GameObject interactIconClose;
    public GameObject interactIconOpen;
    public Color activatedColor = Color.cyan;
    public Color defaultColor = Color.white;

    private bool isPlayerNear = false;
    private bool isActivated = false;

    private SpriteRenderer bulbRenderer;

    void Start()
    {
        // Lấy SpriteRenderer của bóng đèn nếu có
        if (bulb != null)
            bulbRenderer = bulb.GetComponent<SpriteRenderer>();

        // Ẩn icon tương tác lúc đầu
        if (interactIconClose != null)
            interactIconClose.SetActive(false);

        if (interactIconOpen != null)
            interactIconOpen.SetActive(false);

        // Đặt màu mặc định
        if (bulbRenderer != null)
            bulbRenderer.color = defaultColor;
    }

    void Update()
    {
        if (isPlayerNear && !isActivated && Input.GetKeyDown(KeyCode.E))
        {
            isActivated = true;

            // Đổi màu bóng đèn
            if (bulbRenderer != null)
                bulbRenderer.color = activatedColor;

            // Báo cho PuzzleManager
            if (manager != null)
                manager.Activate(this);

            // Cập nhật hiển thị icon
            if (interactIconClose != null)
                interactIconClose.SetActive(false);

            if (interactIconOpen != null)
                interactIconOpen.SetActive(true);
        }
    }

    public void SetActivatedColor()
    {
        if (bulbRenderer != null)
            bulbRenderer.color = activatedColor;
    }

    public void ResetBulb()
    {
        isActivated = false;

        if (bulbRenderer != null)
            bulbRenderer.color = defaultColor;

        // Nếu người chơi vẫn đang gần → bật lại icon "E"
        if (isPlayerNear && interactIconClose != null)
            interactIconClose.SetActive(true);

        if (interactIconOpen != null)
            interactIconOpen.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = true;

            if (!isActivated && interactIconClose != null)
                interactIconClose.SetActive(true);
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = true;

            if (!isActivated && interactIconClose != null && !interactIconClose.activeSelf)
                interactIconClose.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = false;

            if (interactIconClose != null)
                interactIconClose.SetActive(false);

            if (interactIconOpen != null)
                interactIconOpen.SetActive(false);
        }
    }

    public void SetTempColor(Color color)
    {
        if (bulbRenderer != null)
            bulbRenderer.color = color;
    }
}
