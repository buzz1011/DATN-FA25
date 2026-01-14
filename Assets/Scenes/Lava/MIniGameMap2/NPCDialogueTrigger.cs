using UnityEngine;

public class NPCDialogueTrigger : MonoBehaviour
{
    public Transform player;
    public GameObject pressE_UI;
    public GameObject dialoguePanel;

    public Animator npcAnim;
    public float turnSpeed = 10f;

    private bool playerInRange = false;
    private bool isTalking = false;

    void Start()
    {
        if (pressE_UI) pressE_UI.SetActive(false);
        if (dialoguePanel) dialoguePanel.SetActive(false);
    }

    void Update()
    {
        if (playerInRange && !isTalking)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                StartDialogue();
            }
        }

        // NPC quay sang player khi đang nói chuyện
        if (isTalking)
        {
            FacePlayer();
        }
    }

    void StartDialogue()
    {
        isTalking = true;

        if (pressE_UI) pressE_UI.SetActive(false);
        if (dialoguePanel) dialoguePanel.SetActive(true);

        if (npcAnim)
            npcAnim.SetTrigger("Talk");  // animation nói chuyện

        Debug.Log("NPC bắt đầu nói chuyện...");
    }

    void FacePlayer()
    {
        if (player == null) return;

        Vector3 direction = player.position - transform.position;

        if (direction.x > 0)   // Player bên phải NPC
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0, 0, 0), Time.deltaTime * turnSpeed);
        else                   // Player bên trái NPC
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0, 180, 0), Time.deltaTime * turnSpeed);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = true;
            if (pressE_UI) pressE_UI.SetActive(true);

            player = collision.transform;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = false;
            if (pressE_UI) pressE_UI.SetActive(false);
            if (dialoguePanel && isTalking == false)
                dialoguePanel.SetActive(false);
        }
    }
}
