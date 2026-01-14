using UnityEngine;

public class fa : MonoBehaviour
{
        private UIFade objectFader;
    private bool isInventoryOpen = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            isInventoryOpen = !isInventoryOpen;
            if (isInventoryOpen)
            {
                objectFader.FadeIn();
                Debug.Log("Fade In");
            }
            else
            {
                objectFader.FadeOut();
            }
        }
    }
}
