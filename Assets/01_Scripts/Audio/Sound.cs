using UnityEngine;

[System.Serializable]
public class Sound
{
    public string name;           // Tên nhạc (ví dụ: "nen", "ban")
    public AudioClip clip;        // File âm thanh
    
    [Range(0f, 1f)]
    public float volume = 1f;     // Độ lớn
    [Range(0.1f, 3f)]
    public float pitch = 1f;      // Tốc độ/Độ cao
    
    [HideInInspector]
    public AudioSource source;    // Không cần chỉnh, code tự xử lý
    
    public bool loop;             // Tích vào nếu muốn lặp lại
}