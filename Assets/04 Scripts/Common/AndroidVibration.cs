using UnityEngine;

public static class AndroidVibration
{
#if UNITY_ANDROID && !UNITY_EDITOR
    private static readonly AndroidJavaObject vibrator;
    private static readonly AndroidJavaClass vibrationEffectClass;
    private static readonly int sdkInt;
    private static readonly bool hasAmplitudeControl;

    static AndroidVibration()
    {
        if (Application.isEditor) Handheld.Vibrate(); // Force Unity to get vibration permission :)

        using var version = new AndroidJavaClass("android.os.Build$VERSION");
        sdkInt = version.GetStatic<int>("SDK_INT");

        using var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        using var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
        vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");

        if (sdkInt >= 26)
        {
            vibrationEffectClass = new AndroidJavaClass("android.os.VibrationEffect");
            hasAmplitudeControl = vibrator.Call<bool>("hasAmplitudeControl");
        }
    }
#endif

    /// <param name="milliseconds">Duration in ms.</param>
    /// <param name="strength">0..1 (mapped to amplitude 1..255).</param>
    public static void Vibrate(long milliseconds, float strength = 1f)
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (vibrator == null) return;

        if (sdkInt >= 26)
        {
            int amplitude = hasAmplitudeControl
                ? Mathf.Clamp(Mathf.RoundToInt(strength * 255f), 1, 255)
                : -1; // VibrationEffect.DEFAULT_AMPLITUDE
            using var effect = vibrationEffectClass.CallStatic<AndroidJavaObject>(
                "createOneShot", milliseconds, amplitude);
            vibrator.Call("vibrate", effect);
        }
        else
        {
            vibrator.Call("vibrate", milliseconds); // no strength control pre-API 26
        }
#else
        if (PlayerState.Instance.gameData.vibrations.logVibrations)
            Debug.Log($"Vibrate {milliseconds}ms @ {strength:0.00}");
#endif
    }

    public static void Cancel()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        vibrator?.Call("cancel");
#endif
    }
}