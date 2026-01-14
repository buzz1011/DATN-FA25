using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class GatePuzzleMiniGame : MonoBehaviour
{
    [Header("UI Components")]
    public GameObject puzzlePanel; 
    
    [Tooltip("Kéo 9 object cha (Button + Image nền) vào đây")]
    public Button[] slotButtons;   

    [Tooltip("Kéo 9 object con (Image hiển thị item) vào đây")]
    public Image[] itemImages;            

    [Header("UI Chiến Thắng")]
    public GameObject successImageObject; 

    // --- PHẦN MỚI: THỜI GIAN & THẤT BẠI ---
    [Header("Cấu hình Thời gian & Thất bại (MỚI)")]
    public float timeLimit = 10.0f; // Thời gian chơi (Ví dụ 10s, bạn chỉnh thành 2s nếu muốn khó)
    public Slider timeSlider;       // Kéo UI Slider vào đây
    public GameObject reloadPanel;  // Kéo Panel thông báo "Thất bại/Thử lại" vào đây
    // ---------------------------------------

    [Header("Sprite Tài nguyên")]
    public Sprite fragmentSprite;      
    public Sprite darkFragmentSprite;  

    [Header("Màu sắc Nền")]
    public Color normalColor = Color.white;
    public Color selectedColor = Color.red; 

    [Header("Kết nối")]
    public BrokenGateController gateController; 

    private bool[] gridState = new bool[9];
    private int firstSelectedIndex = -1;
    
    // Biến quản lý thời gian
    private float currentTime;
    private bool isGameActive = false; // Biến kiểm tra game đang chạy hay dừng

    private readonly int[,] winLines = new int[,] 
    {
        {0,1,2}, {3,4,5}, {6,7,8}, 
        {0,3,6}, {1,4,7}, {2,5,8}, 
        {0,4,8}, {2,4,6}           
    };

    void Start()
    {
        for (int i = 0; i < slotButtons.Length; i++)
        {
            int index = i; 
            slotButtons[i].onClick.AddListener(() => OnSlotClicked(index));
        }
        
        // Đảm bảo ẩn lúc đầu
        if(puzzlePanel != null) puzzlePanel.SetActive(false);
        if(successImageObject != null) successImageObject.SetActive(false);
        if(reloadPanel != null) reloadPanel.SetActive(false);
    }

    // --- HÀM UPDATE ĐỂ ĐẾM GIỜ ---
    void Update()
    {
        // Chỉ đếm giờ khi game đang Active
        if (isGameActive)
        {
            currentTime -= Time.deltaTime;

            // Cập nhật thanh Slider
            if (timeSlider != null)
            {
                timeSlider.value = currentTime / timeLimit;
            }

            // Kiểm tra hết giờ
            if (currentTime <= 0)
            {
                HandleGameOver();
            }
        }
    }

    public void OpenGame()
    {
        if(successImageObject != null) successImageObject.SetActive(false);
        if(reloadPanel != null) reloadPanel.SetActive(false);
        
        puzzlePanel.SetActive(true);
        
        StartNewRound(); // Bắt đầu ván mới
    }

    void StartNewRound()
    {
        SetupRandomGrid();
        
        // Reset thời gian
        currentTime = timeLimit;
        if (timeSlider != null) timeSlider.value = 1f;
        
        isGameActive = true; // Cho phép đếm giờ và bấm nút
    }

    // --- XỬ LÝ KHI HẾT GIỜ ---
    void HandleGameOver()
    {
        isGameActive = false; // Dừng game
        StartCoroutine(ReloadSequence());
    }

    IEnumerator ReloadSequence()
    {
        Debug.Log("Hết giờ! Đang tải lại...");

        // 1. Hiện bảng Reload
        if (reloadPanel != null) reloadPanel.SetActive(true);

        // 2. Chờ 0.5s
        yield return new WaitForSeconds(0.5f);

        // 3. Tắt bảng Reload
        if (reloadPanel != null) reloadPanel.SetActive(false);

        // 4. Xáo bài và chơi lại
        StartNewRound();
    }

    void SetupRandomGrid()
    {
        do
        {
            for (int i = 0; i < 9; i++) gridState[i] = false;
            List<int> availableSlots = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8 };
            for (int i = 0; i < 3; i++)
            {
                int randIndex = Random.Range(0, availableSlots.Count);
                gridState[availableSlots[randIndex]] = true;
                availableSlots.RemoveAt(randIndex);
            }
        } while (CheckWinCondition());

        firstSelectedIndex = -1;
        UpdateUI();
        ResetBackgroundColors();
    }

    void OnSlotClicked(int index)
    {
        // Nếu game đang dừng (hết giờ hoặc thắng) thì không cho bấm
        if (!isGameActive) return;

        if (firstSelectedIndex == -1)
        {
            firstSelectedIndex = index;
            HighlightBackground(index, selectedColor); 
        }
        else
        {
            if (index == firstSelectedIndex)
            {
                HighlightBackground(firstSelectedIndex, normalColor);
                firstSelectedIndex = -1;
                return;
            }

            if (IsAdjacent(firstSelectedIndex, index))
            {
                StartCoroutine(SwapSequence(firstSelectedIndex, index));
            }
            else
            {
                HighlightBackground(firstSelectedIndex, normalColor);
                firstSelectedIndex = index;
                HighlightBackground(index, selectedColor);
            }
        }
    }

    bool IsAdjacent(int indexA, int indexB)
    {
        int rowA = indexA / 3; int colA = indexA % 3;
        int rowB = indexB / 3; int colB = indexB % 3;
        bool sameRow = (rowA == rowB) && (Mathf.Abs(colA - colB) == 1);
        bool sameCol = (colA == colB) && (Mathf.Abs(rowA - rowB) == 1);
        return sameRow || sameCol;
    }

    IEnumerator SwapSequence(int indexA, int indexB)
    {
        HighlightBackground(indexB, selectedColor);
        yield return new WaitForSeconds(0.15f);

        bool temp = gridState[indexA];
        gridState[indexA] = gridState[indexB];
        gridState[indexB] = temp;

        firstSelectedIndex = -1;
        UpdateUI();
        ResetBackgroundColors();

        if (CheckWinCondition())
        {
            StartCoroutine(WinSequence());
        }
    }

    bool CheckWinCondition()
    {
        for (int i = 0; i < winLines.GetLength(0); i++)
        {
            int a = winLines[i, 0]; int b = winLines[i, 1]; int c = winLines[i, 2];
            if (gridState[a] && gridState[b] && gridState[c]) return true;
        }
        return false;
    }

    void UpdateUI()
    {
        for (int i = 0; i < 9; i++)
        {
            itemImages[i].gameObject.SetActive(true);
            itemImages[i].sprite = gridState[i] ? fragmentSprite : darkFragmentSprite;
        }
    }

    void HighlightBackground(int index, Color color)
    {
        slotButtons[index].image.color = color;
    }

    void ResetBackgroundColors()
    {
        foreach (var btn in slotButtons) btn.image.color = normalColor;
    }

    IEnumerator WinSequence()
    {
        isGameActive = false; // Dừng đồng hồ
        Debug.Log("Puzzle Solved!");
        
        if (successImageObject != null) 
            successImageObject.SetActive(true);

        yield return new WaitForSeconds(2.0f);
        
        puzzlePanel.SetActive(false);
        
        if (gateController != null) 
            gateController.OnPuzzleSolved();
    }

    public void CloseGame()
    {
        isGameActive = false;
        puzzlePanel.SetActive(false);
    }
}