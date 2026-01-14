using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class AudioDirector : MonoBehaviour
{
    [System.Serializable]
    public class SceneMusic
    {
        public string sceneName;   // tên scene trong Build Settings
        public string musicName;   // name trong AudioManager.musicSounds
    }

    [Header("Scene -> Music mapping")]
    public SceneMusic[] mappings;

    [Header("Fallback (nếu scene không nằm trong list)")]
    public string defaultMusic = "";

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(PlayForScene(scene.name));
    }

    private IEnumerator PlayForScene(string sceneName)
    {
        // đợi AudioManager tồn tại (phòng trường hợp scene load nhanh hơn)
        while (AudioManager.Instance == null) yield return null;

        // tìm music theo scene
        for (int i = 0; i < mappings.Length; i++)
        {
            if (mappings[i].sceneName == sceneName)
            {
                AudioManager.Instance.PlayMusic(mappings[i].musicName);
                yield break;
            }
        }

        // không có mapping thì dùng default (nếu có)
        if (!string.IsNullOrEmpty(defaultMusic))
            AudioManager.Instance.PlayMusic(defaultMusic);
    }
}
