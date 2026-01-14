using System.Collections.Generic;

[System.Serializable]
public class GameData
{
    public int currentCoin;
    public List<bool> slotsUnlocked = new List<bool>();
    public List<int> statLevels = new List<int>();

    // --- THÊM 2 DÒNG NÀY ---
    public float savedCurrentHealth = -1; // -1 nghĩa là chưa có dữ liệu (New Game)
    public float savedCurrentMana = -1;
    public bool hasCheckpoint; // Kiểm tra xem đã từng lưu chưa
    public float pX, pY, pZ;   // Tọa độ X, Y, Z
    public string sceneName;
    // -----------------------

    public GameData()
    {
        currentCoin = 0;

        slotsUnlocked = new List<bool>();
        statLevels = new List<int>();

        savedCurrentHealth = -1;
        savedCurrentMana = -1;

        hasCheckpoint = false;
        pX = pY = pZ = 0f;
        sceneName = "";
    }

}