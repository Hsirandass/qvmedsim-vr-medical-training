using UnityEngine;
using TMPro;

public class CountdownTimer : MonoBehaviour
{
    public TMP_Text timerText; 
    public float startTime = 120f; 
    private float remainingTime; 
    public bool isRunning;

    public GameObject NoPULSEPRFCPR_SFX;
    public SimpleClock clockScript;
    public TMP_Text ActionNote;

    bool isPlaying;
    void Start()
    {
        isPlaying = false;
        ResetTimer();
    }

    void Update()
    {
        if (clockScript.timeInSeconds > 44 && !isPlaying)
        {
            ActionNote.text = "PERFORM CPR";
            StartTimer();
            Debug.Log("CPR Call Time");
            

        }
        if (isRunning && remainingTime > 0)
        {
            remainingTime -= Time.deltaTime; 
            UpdateTimerDisplay();

            if (remainingTime <= 0)
            {
                remainingTime = 0;
                isRunning = false;
                TimerEnded(); 
            }
        }
    }

    // Start the timer
    public void StartTimer()
    {
        isRunning = true;
        NoPULSEPRFCPR_SFX.SetActive(true);
        isPlaying = true;
    }

    // Stop the timer
    public void StopTimer()
    {
        isRunning = false;
    }

    // Reset the timer
    public void ResetTimer()
    {
        remainingTime = startTime;
        UpdateTimerDisplay();
    }

    private void UpdateTimerDisplay()
    {
        int minutes = Mathf.FloorToInt(remainingTime / 60); 
        int seconds = Mathf.FloorToInt(remainingTime % 60); 
        timerText.text = $"CPR {minutes:00}:{seconds:00}"; 
    }

    private void TimerEnded()
    {
        Debug.Log("Time's up!");
    }
}
