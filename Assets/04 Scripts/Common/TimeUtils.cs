using UnityEngine;

public static class TimeUtils
{
    public static string FormatToTimer(this float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time - minutes * 60);
        int centiseconds = Mathf.FloorToInt((time - seconds) * 100f) % 100;

        return $"{minutes:00}:{seconds:00}:{centiseconds:00}";
    }
}