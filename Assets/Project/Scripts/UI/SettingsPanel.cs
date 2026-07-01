using UnityEngine;
using UnityEngine.UI;
using System;

public class SettingsUI : MonoBehaviour
{
    [Header("Toggles")]
    [SerializeField] private Toggle soundToggle;
    [SerializeField] private Toggle vibrationToggle;
    [SerializeField] private Toggle visualsToggle;

    // Evento para TapController e GeneratorAnimator
    public static event Action<bool> OnVisualsChanged;

    private void OnEnable()
    {
        // Carregar preferências guardadas
        soundToggle.isOn     = PlayerPrefs.GetInt("SoundEnabled",     1) == 1;
        vibrationToggle.isOn = PlayerPrefs.GetInt("VibrationEnabled", 1) == 1;
        visualsToggle.isOn   = PlayerPrefs.GetInt("VisualsEnabled",   1) == 1;

        // Registar listeners
        soundToggle.onValueChanged.AddListener(OnSoundChanged);
        vibrationToggle.onValueChanged.AddListener(OnVibrationChanged);
        visualsToggle.onValueChanged.AddListener(OnVisualsToggleChanged);
    }

    private void OnDisable()
    {
        soundToggle.onValueChanged.RemoveListener(OnSoundChanged);
        vibrationToggle.onValueChanged.RemoveListener(OnVibrationChanged);
        visualsToggle.onValueChanged.RemoveListener(OnVisualsToggleChanged);
    }

private void OnSoundChanged(bool enabled)
    {
        PlayerPrefs.SetInt("SoundEnabled", enabled ? 1 : 0);
        
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetSFXEnabled(enabled);
            AudioManager.Instance.SetMusicEnabled(enabled); 
        }

        Debug.Log($"[SettingsUI] Som Geral (Música + SFX): {(enabled ? "ON" : "OFF")}");
    }

    private void OnVibrationChanged(bool enabled)
    {
        PlayerPrefs.SetInt("VibrationEnabled", enabled ? 1 : 0);
        Debug.Log($"[SettingsUI] Vibração: {(enabled ? "ON" : "OFF")}");
    }

    private void OnVisualsToggleChanged(bool enabled)
    {
        PlayerPrefs.SetInt("VisualsEnabled", enabled ? 1 : 0);
        OnVisualsChanged?.Invoke(enabled);
        Debug.Log($"[SettingsUI] Visuais: {(enabled ? "ON" : "OFF")}");
    }
}