using UnityEngine;

public static class HapticManager
{
    // Tap leve (cada toque)
    public static void Light() => Vibrate(25L);

    // Médio (compra de item, bónus)
    public static void Medium() => Vibrate(60L);

    // Forte (shake ativado, level up)
    public static void Heavy() => Vibrate(150L);

    private static void Vibrate(long milliseconds)
    {
        // Respeitar setting de vibração
        if (!PlayerPrefs.GetInt("VibrationEnabled", 1).Equals(1)) return;

#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            AndroidJavaClass  unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            AndroidJavaObject activity    = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
            AndroidJavaObject vibrator    = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
            vibrator.Call("vibrate", milliseconds);
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"[HapticManager] Falha ao vibrar: {e.Message}");
        }
#endif
    }
}