using UnityEngine;

public class CustomCursor : MonoBehaviour
{
    [Header("Custom Cursor Settings")]
    [SerializeField] private Texture2D cursorTexture; // ảnh con trỏ
    [SerializeField] private Vector2 hotspot = Vector2.zero; // tâm click (0,0) = góc trên trái
    [SerializeField] private CursorMode cursorMode = CursorMode.Auto;

    private void Start()
    {
        if (cursorTexture != null)
        {
            Cursor.SetCursor(cursorTexture, hotspot, cursorMode);
        }
    }

    // Nếu muốn reset về mặc định
    public void ResetCursor()
    {
        Cursor.SetCursor(null, Vector2.zero, cursorMode);
    }
}
