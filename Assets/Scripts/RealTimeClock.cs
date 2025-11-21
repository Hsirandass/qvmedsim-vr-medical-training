using UnityEngine;
using UnityEngine.UI;
using System;
using TMPro;

public class RealTimeClock : MonoBehaviour
{
    public TMP_Text timeDisplay;
    private TimeZoneInfo estZone;

    void Start()
    {
        estZone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
    }

    void Update()
    {
        DateTime utcTime = DateTime.UtcNow;
        DateTime estTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, estZone);
        string formattedTime = estTime.ToString("HH:mm:ss");
        timeDisplay.text = formattedTime;
    }
}
