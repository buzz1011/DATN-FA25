using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PuzzlePiece : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public int pieceID; // set trong Inspector (1..4)


    private RectTransform rectTransform;
    private Canvas canvas;
    private CanvasGroup canvasGroup;


    // lưu vị trí ban đầu để trả lại khi drop sai
    private Transform startParent;
    private Vector2 startAnchoredPos;
    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        if (canvas == null) canvas = UnityEngine.Object.FindObjectOfType<Canvas>();


        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        // lưu trạng thái
        startParent = transform.parent;
        startAnchoredPos = rectTransform.anchoredPosition;


        canvasGroup.blocksRaycasts = false; // cho phép raycast xuyên qua (để Slot nhận OnDrop)


        // đặt tạm lên root Canvas để không bị Grid Layout "kìm"
        if (canvas != null)
        {
            transform.SetParent(canvas.transform, true);
            transform.SetAsLastSibling();
        }
    }
    public void OnDrag(PointerEventData eventData)
    {
        if (canvas == null) return;
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }
    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true; // bật lại raycast


        // nếu sau khi thả cha vẫn là Canvas root => nghĩa là Slot không tiếp nhận -> trả về
        if (transform.parent == canvas.transform)
        {
            ResetToStart();
        }
    }
    // gọi khi thả vào đúng slot
    public void SnapToSlot(Transform slotTransform)
    {
        transform.SetParent(slotTransform, false);
        rectTransform.anchoredPosition = Vector2.zero;
        rectTransform.localScale = Vector3.one;
        canvasGroup.blocksRaycasts = true;


        // nếu muốn vô hiệu hóa kéo thêm nữa: enabled = false để không thể kéo
        // this.enabled = false;
    }
    // gọi khi cần trả về vị trí ban đầu
    public void ResetToStart()
    {
        transform.SetParent(startParent, false);
        rectTransform.anchoredPosition = startAnchoredPos;
        rectTransform.localScale = Vector3.one;
    }
}