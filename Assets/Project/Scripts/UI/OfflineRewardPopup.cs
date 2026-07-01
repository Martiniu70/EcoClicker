using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OfflineRewardPopup : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI timeAwayText;
    [SerializeField] private TextMeshProUGUI wattsEarnedText;
    [SerializeField] private Button          claimButton;

    private double pendingWatts = 0;

    private void Awake()
    {
        claimButton.onClick.AddListener(OnClaim);
        gameObject.SetActive(false);
    }

    public void Show(double wattsEarned, System.TimeSpan timeAway)
    {
        pendingWatts         = wattsEarned;
        wattsEarnedText.text = $"+{UIManager.FormatWatts(wattsEarned)} Watts";
        timeAwayText.text    = FormatTimeAway(timeAway);
        titleText.text       = "Bem-vindo de volta!";

        gameObject.SetActive(true);
    }

    private void OnClaim()
    {
        if (EnergyManager.Instance != null && pendingWatts > 0)
        {
            EnergyManager.Instance.totalWatts += pendingWatts;
            EnergyManager.Instance.totalWattsEverCollected += pendingWatts;
            EnergyManager.Instance.NotifyWattsChanged(); // Atualiza o texto do topo do ecrã
        }
        
        AudioManager.Instance?.PlayLevelUp();
        HapticManager.Medium();
        gameObject.SetActive(false);
    }

    private string FormatTimeAway(System.TimeSpan t)
    {
        if (t.TotalSeconds < 60)
            return $"Estiveste ausente {(int)t.TotalSeconds}s";
        if (t.TotalMinutes < 60)
            return $"Estiveste ausente {(int)t.TotalMinutes}m";
        if (t.TotalHours < 24)
            return $"Estiveste ausente {(int)t.TotalHours}h {t.Minutes}m";
        return $"Estiveste ausente {(int)t.TotalDays}d {t.Hours}h";
    }

    private void OnDestroy()
    {
        claimButton.onClick.RemoveListener(OnClaim);
    }
}