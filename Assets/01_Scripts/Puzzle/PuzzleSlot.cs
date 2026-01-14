using UnityEngine;
using UnityEngine.EventSystems;


public class PuzzleSlot : MonoBehaviour, IDropHandler
{
    public int slotID; // set trong Inspector (1..4)
    public bool isFilled = false;


    public void OnDrop(PointerEventData eventData)
    {
        var piece = eventData.pointerDrag?.GetComponent<PuzzlePiece>();
        if (piece == null) return;


        // Nếu đúng slot và slot chưa có piece
        if (!isFilled && piece.pieceID == slotID)
        {
            piece.SnapToSlot(this.transform);
            isFilled = true;
            PuzzleGameManager.Instance.CheckWin();
        }
        else
        {
            // trả về chỗ cũ
            piece.ResetToStart();
        }
    }
}