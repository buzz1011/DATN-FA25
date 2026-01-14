using FirstGearGames.Utilities.Maths;
using FirstGearGames.Utilities.Objects;
using UnityEngine;

public class MiniMapIconFix : MonoBehaviour
{
    void LateUpdate()
    {
        // luôn giữ scale dương, không lật
        transform.localScale = Vector3.one;
    }
}
