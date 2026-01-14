using UnityEngine;
using System.Collections;

public class DeadFishInteraction : MonoBehaviour
{
    [Header("Cấu hình Cá sống")]
    public GameObject liveFishInScene;

    [Header("Cấu hình Xác Cá (MỚI)")]
    [Tooltip("Kéo Object cha chứa toàn bộ hình ảnh xác cá vào đây")]
    public GameObject deadFishVisual; 
    
    // --- MỚI: Dùng mảng để chứa NHIỀU Sprite ---
    private SpriteRenderer[] allRenderers; 
    private Color[] originalColors; 
    // -------------------------------------------

    [Header("Cấu hình Hồi sinh")]
    public float holdDuration = 3.0f;
    public GameObject reviveVFXPrefab; 
    public GameObject smokeVFXPrefab;  

    [Header("UI Hướng dẫn")]
    public GameObject instructionUI;   

    [Header("Hội thoại")]
    [TextArea] public string[] successDialogue; 

    // Biến nội bộ
    private bool isPlayerClose = false;
    private float holdTimer = 0f;
    private bool isRevived = false;

    private GameObject currentReviveVFXInstance; 

    private void Start()
    {
        // 1. TÌM TẤT CẢ SPRITE TRONG OBJECT VISUAL
        if (deadFishVisual != null)
        {
            // GetComponentsInChildren sẽ lấy cả ở cha và tất cả các con
            allRenderers = deadFishVisual.GetComponentsInChildren<SpriteRenderer>();

            if (allRenderers.Length > 0)
            {
                // Lưu lại màu gốc của từng bộ phận (để nhỡ bộ phận này màu đỏ, bộ phận kia màu trắng)
                originalColors = new Color[allRenderers.Length];
                for (int i = 0; i < allRenderers.Length; i++)
                {
                    originalColors[i] = allRenderers[i].color;
                }
            }
            else
            {
                Debug.LogError("LỖI: Không tìm thấy bất kỳ SpriteRenderer nào trong Dead Fish Visual!");
            }
        }
        else
        {
            Debug.LogError("Chưa kéo Dead Fish Visual vào script!");
        }

        // 2. Ẩn cá sống và UI
        if (liveFishInScene != null) liveFishInScene.SetActive(false);
        if (instructionUI != null) instructionUI.SetActive(false);
    }

    private void Update()
    {
        if (!isRevived)
        {
            if (isPlayerClose)
            {
                HandleReviveInput();
            }
        }
        else
        {
            HandlePetToggle();
        }
    }

    void HandleReviveInput()
    {
        if (DialogueBoxOnly.Instance != null && DialogueBoxOnly.Instance.IsDialogueActive) return;

        if (Input.GetKey(KeyCode.E))
        {
            holdTimer += Time.deltaTime;

            // --- LOGIC MỚI: LÀM MỜ TẤT CẢ ---
            if (allRenderers != null && allRenderers.Length > 0)
            {
                float progress = holdTimer / holdDuration;
                float alpha = Mathf.Clamp01(1f - progress); // 1 -> 0

                // Duyệt qua từng bộ phận để chỉnh Alpha
                for (int i = 0; i < allRenderers.Length; i++)
                {
                    if (allRenderers[i] != null)
                    {
                        Color startColor = originalColors[i];
                        allRenderers[i].color = new Color(startColor.r, startColor.g, startColor.b, alpha);
                    }
                }
            }
            // --------------------------------

            if (currentReviveVFXInstance == null && reviveVFXPrefab != null)
            {
                currentReviveVFXInstance = Instantiate(reviveVFXPrefab, transform.position, Quaternion.identity);
            }

            if (holdTimer >= holdDuration)
            {
                FinishRevive();
            }
        }
        else
        {
            if (holdTimer > 0)
            {
                ResetReviveState();
            }
        }

    }

    void ResetReviveState()
    {
        holdTimer = 0f;
        if (currentReviveVFXInstance != null) Destroy(currentReviveVFXInstance);

        // --- TRẢ LẠI MÀU GỐC CHO TẤT CẢ ---
        if (allRenderers != null)
        {
            for (int i = 0; i < allRenderers.Length; i++)
            {
                if (allRenderers[i] != null)
                {
                    allRenderers[i].color = originalColors[i];
                }
            }
        }
    }

    void FinishRevive()
    {
        isRevived = true;

        if (instructionUI != null) instructionUI.SetActive(false);
        if (currentReviveVFXInstance != null) Destroy(currentReviveVFXInstance);
        
        SpawnSmokeVFX(transform.position);

        if (liveFishInScene != null)
        {
            liveFishInScene.transform.position = transform.position;
            liveFishInScene.SetActive(true);

            FishController fishCtrl = liveFishInScene.GetComponent<FishController>();
            if (fishCtrl != null)
            {
                GameObject p = GameObject.FindGameObjectWithTag("Player");
                if (p != null) fishCtrl.playerTarget = p.transform;
            }
        }

        // Tắt hẳn Visual xác cá
        if (deadFishVisual != null)
        {
            deadFishVisual.SetActive(false);
        }

        if (DialogueBoxOnly1.Instance != null && successDialogue.Length > 0)
        {
            DialogueBoxOnly1.Instance.StartDialogue(successDialogue);
        }

        Debug.Log("Hồi sinh thành công!");
    }

    void HandlePetToggle()
    {
        if (DialogueBoxOnly1.Instance != null && DialogueBoxOnly1.Instance.IsDialogueActive) return;

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            if (liveFishInScene != null)
            {
                SpawnSmokeVFX(liveFishInScene.transform.position);
                bool newState = !liveFishInScene.activeSelf;
                liveFishInScene.SetActive(newState);
            }
        }
    }

    void SpawnSmokeVFX(Vector3 position)
    {
        if (smokeVFXPrefab != null)
            Instantiate(smokeVFXPrefab, position, Quaternion.identity);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isRevived) return; 

        if (other.CompareTag("Player"))
        {
            isPlayerClose = true;
            if (instructionUI != null) instructionUI.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerClose = false;
            if (instructionUI != null) instructionUI.SetActive(false);
            ResetReviveState();
        }
   
    }
}