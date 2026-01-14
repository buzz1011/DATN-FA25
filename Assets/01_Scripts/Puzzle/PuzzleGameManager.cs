using UnityEngine;


public class PuzzleGameManager : MonoBehaviour
{
    public static PuzzleGameManager Instance;


    public PuzzleSlot[] slots; // kéo 4 slot vào đây
    public GameObject winPanel; // panel hiện khi win


    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);


        if (winPanel != null) winPanel.SetActive(false);
    }


    public void CheckWin()
    {
        foreach (var s in slots)
        {
            if (!s.isFilled) return;
        }


        // tất cả slot đã filled
        if (winPanel != null) winPanel.SetActive(true);
        Debug.Log("🎉 Puzzle hoàn thành!");
    }
}