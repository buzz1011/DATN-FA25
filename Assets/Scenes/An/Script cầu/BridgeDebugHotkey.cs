using UnityEngine;

public class FocusBridgeHotkey : MonoBehaviour {
    public CinemachineFocusDirector director;
    public KeyCode key = KeyCode.F;
    void Reset() { if (!director) director = GetComponent<CinemachineFocusDirector>(); }
    void Update() { if (director && Input.GetKeyDown(key)) director.FocusBridge(); }
}
