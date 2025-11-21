using TMPro;
using UnityEngine;

public class SimpleClock : MonoBehaviour
{
    public TMP_Text clockText; // Reference to the UI Text for the clock
    public float timeInSeconds; // Tracks elapsed times

    void Start()
    {
        timeInSeconds = 0; // Initialize time
        if (clockText == null)
        {
            Debug.LogWarning("ClockText is not assigned! Please assign a TMP_Text in the Inspector.");
            return;
        }
        UpdateClockDisplay(); // Initialize display
    }

    void Update()
    {
        if (clockText == null) return;

        timeInSeconds += Time.deltaTime; // Update time
        UpdateClockDisplay(); // Update display
    }

    void OnDisable()
    {
        timeInSeconds = 0; // Reset the timer when the object becomes inactive
        Debug.Log("Timer reset to zero on object deactivation.");
    }

    private void UpdateClockDisplay()
    {
        // Calculate minutes and seconds
        int minutes = Mathf.FloorToInt(timeInSeconds / 60);
        int seconds = Mathf.FloorToInt(timeInSeconds % 60);

        // Format and display the time
        clockText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
