using UnityEngine;
using UnityEngine.Playables;

public class PressurePlateTimeline : MonoBehaviour
{
    [Header("References")]
    public PressurePlate plate;
    public PlayableDirector timeline;
    public bool playOnlyOnce = true;

    private bool hasPlayed = false;

    void Start()
    {
        if (!plate) plate = GetComponent<PressurePlate>();
    }

    void Update()
    {
        if (!plate) return;
        if (!timeline) return;

        // Khi nút bị pressed
        if (plate.IsPressed() && (!playOnlyOnce || !hasPlayed))
        {
            timeline.Play();
            hasPlayed = true;
        }
    }
}
