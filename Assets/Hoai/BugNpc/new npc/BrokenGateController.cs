using UnityEngine;
using System.Collections;

public class BrokenGateController : MonoBehaviour
{
    [Header("Cài đặt Thời gian")]
    public float dialogueCooldown = 120.0f; 
    private float lastDialogueTime = -999f; 

    [Header("Kết nối Mini-game")]
    public GatePuzzleMiniGame puzzleMiniGame; 

    [Header("Cấu hình Cổng & VFX")]
    [Tooltip("Kéo GameObject cổng dịch chuyển (Teleport) vào đây.")]
    public GameObject bossGateObject;   
    
    [Tooltip("Kéo hình ảnh cổng hư vào đây. (Lưu ý: Object này cần có SpriteRenderer để làm mờ)")]
    public GameObject brokenGateVisual; 
    
    [Tooltip("Kéo hình nút E (Prompt) vào đây.")]
    public GameObject promptE;          

    [Tooltip("Kéo Prefab hiệu ứng khói lớn vào đây")]
    public GameObject openGateVFX; 

    [Tooltip("Kéo Transform của GameObject vị trí muốn hiện VFX khói vào đây")]
    public Transform vfxSpawnPoint; 

    [Header("Hội Thoại")]
    [TextArea] public string[] textOneFragment;  
    [TextArea] public string[] textTwoFragments; 
    [TextArea] public string[] textNotEnough;    
    [TextArea] public string[] textReadyToFix;   
    [TextArea] public string[] textSuccess;      

    // Biến trạng thái
    private bool isPlayerClose = false;
    private bool isPuzzleSolved = false;
    private int currentFragments = 0;

    void Start()
    {
        if (promptE != null) promptE.SetActive(false);
        if (bossGateObject != null) bossGateObject.SetActive(false);
        if (brokenGateVisual != null) brokenGateVisual.SetActive(true);
    }

    void Update()
    {
        if (GateFragmentManager.Instance != null)
        {
            currentFragments = GateFragmentManager.Instance.GetCount(); 
        }

        if (isPlayerClose && !isPuzzleSolved && currentFragments >= 3)
        {
            if (promptE != null && !promptE.activeSelf) promptE.SetActive(true);

            if (Input.GetKeyDown(KeyCode.E))
            {
                if (puzzleMiniGame != null)
                {
                    puzzleMiniGame.OpenGame();
                    if (promptE != null) promptE.SetActive(false);
                }
            }
        }
        else
        {
            if (promptE != null && promptE.activeSelf) promptE.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isPuzzleSolved) return;

        if (other.CompareTag("Player"))
        {
            isPlayerClose = true;
            if (Time.time - lastDialogueTime >= dialogueCooldown)
            {
                CheckAndShowDialogue();
                lastDialogueTime = Time.time; 
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerClose = false;
            if (promptE != null) promptE.SetActive(false);
            if (puzzleMiniGame != null) puzzleMiniGame.CloseGame();
        }
    }

    void CheckAndShowDialogue()
    {
        if (DialogueBoxOnly.Instance == null) return;

        if (currentFragments == 1)
        {
            if (textOneFragment.Length > 0) DialogueBoxOnly.Instance.StartDialogue(textOneFragment);
        }
        else if (currentFragments == 2)
        {
            if (textTwoFragments.Length > 0) DialogueBoxOnly.Instance.StartDialogue(textTwoFragments);
        }
        else if (currentFragments >= 3)
        {
            if (textReadyToFix.Length > 0) DialogueBoxOnly.Instance.StartDialogue(textReadyToFix);
        }
        else 
        {
            if (textNotEnough.Length > 0) DialogueBoxOnly.Instance.StartDialogue(textNotEnough);
        }
    }

    public void OnPuzzleSolved()
    {
        isPuzzleSolved = true;
        
        if (GateFragmentManager.Instance != null)
        {
            GateFragmentManager.Instance.ConsumeFragments();
        }

        StartCoroutine(GateOpeningSequence());
    }

    // --- CẬP NHẬT LOGIC MỞ CỔNG (SỬA LỖI FADE) ---
    IEnumerator GateOpeningSequence()
    {
        // 1. Chờ 2 giây sau khi tắt Mini-game
        yield return new WaitForSeconds(2.0f);

        GameObject spawnedVFX = null;

        // 2. Tạo VFX Khói lớn
        if (openGateVFX != null)
        {
            Vector3 spawnPos = transform.position;
            if (vfxSpawnPoint != null) spawnPos = vfxSpawnPoint.position;
            
            spawnedVFX = Instantiate(openGateVFX, spawnPos, Quaternion.identity);
        }

        // 3. Xử lý làm mờ dần (HỖ TRỢ OBJECT CON)
        if (brokenGateVisual != null)
        {
            // Lấy TẤT CẢ SpriteRenderer bao gồm cả ở object cha và các object con
            SpriteRenderer[] allRenderers = brokenGateVisual.GetComponentsInChildren<SpriteRenderer>();
            
            if (allRenderers.Length > 0)
            {
                float fadeDuration = 2.0f; // Thời gian mờ dần
                float timer = 0f;

                // Vòng lặp làm mờ
                while (timer < fadeDuration)
                {
                    timer += Time.deltaTime;
                    float newAlpha = Mathf.Lerp(1f, 0f, timer / fadeDuration);

                    // Duyệt qua từng bộ phận của cái cổng để giảm Alpha
                    foreach (var sr in allRenderers)
                    {
                        if (sr != null)
                        {
                            Color currentColor = sr.color;
                            sr.color = new Color(currentColor.r, currentColor.g, currentColor.b, newAlpha);
                        }
                    }
                    yield return null; // Chờ frame tiếp theo
                }
            }
            else
            {
                Debug.LogWarning("Không tìm thấy SpriteRenderer nào trong brokenGateVisual để làm mờ!");
            }
            
            // Đảm bảo tắt hẳn sau khi fade xong
            brokenGateVisual.SetActive(false);
        }

        // 4. Sau khi cổng ẩn hoàn toàn -> Xóa VFX
        if (spawnedVFX != null)
        {
            Destroy(spawnedVFX);
        }

        // 5. Bật Cổng Boss
        if (bossGateObject != null)
        {
            bossGateObject.SetActive(true);
        }

        // 6. Hiện thoại thành công
        if (DialogueBoxOnly.Instance != null && textSuccess.Length > 0)
        {
            DialogueBoxOnly.Instance.StartDialogue(textSuccess);
            while (DialogueBoxOnly.Instance.IsDialogueActive) yield return null;
        }
        
        if (promptE != null) Destroy(promptE);
    }
}