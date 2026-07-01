using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class MissionRowUI : MonoBehaviour
{
    [Header("Referências UI")]
    [SerializeField] private Image           iconImage;
    [SerializeField] private TextMeshProUGUI missionNameText;
    [SerializeField] private Image           progressBarFill;
    [SerializeField] private TextMeshProUGUI progressText;
    [SerializeField] private Button          claimButton;
    [SerializeField] private TextMeshProUGUI claimButtonText;
    [SerializeField] private Image           claimButtonImage;

    private MissionData         missionData;
    private Action<MissionData> onClaimCallback;

    private static readonly Color colorComplete   = new Color(0.26f, 0.63f, 0.28f);
    private static readonly Color colorIncomplete = new Color(0.38f, 0.38f, 0.38f);
    private static readonly Color colorClaimed    = new Color(0.25f, 0.25f, 0.25f);

    public void Setup(MissionData data, Action<MissionData> claimCallback)
    {
        missionData     = data;
        onClaimCallback = claimCallback;

        if (iconImage != null && data.icon != null)
            iconImage.sprite = data.icon;

        missionNameText.text = data.missionName;
        claimButton.onClick.AddListener(() => onClaimCallback?.Invoke(missionData));

        Refresh();
    }

    public void Refresh()
    {
        if (missionData == null || MissionManager.Instance == null) return;

        double progress = MissionManager.Instance.GetProgress(missionData);
        bool   complete = MissionManager.Instance.IsMissionComplete(missionData);
        bool   claimed  = MissionManager.Instance.IsAlreadyClaimed(missionData);

        // Barra de progresso
        float ratio = (float)Math.Min(progress / missionData.targetValue, 1.0);
        if (progressBarFill != null)
            progressBarFill.fillAmount = ratio;

        // Texto de progresso
        progressText.text = FormatProgress(progress, missionData);

        // Estado do botão
        if (claimed)
        {
            claimButton.interactable = false;
            claimButtonText.text     = "COMPLETA";
            if (claimButtonImage != null)
                claimButtonImage.color = colorClaimed;
        }
        else if (complete)
        {
            claimButton.interactable = true;
            claimButtonText.text     = "RESGATAR";
            if (claimButtonImage != null)
                claimButtonImage.color = colorComplete;
        }
        else
        {
            claimButton.interactable = false;
            claimButtonText.text     = $"{(int)(ratio * 100)}%";
            if (claimButtonImage != null)
                claimButtonImage.color = colorIncomplete;
        }
    }

    private string FormatProgress(double progress, MissionData mission)
    {
        switch (mission.missionType)
        {
            case MissionType.CollectWatts:
                return $"{UIManager.FormatWatts(progress)} / {UIManager.FormatWatts(mission.targetValue)}";
            case MissionType.BuyItems:
                return $"{(int)progress} / {(int)mission.targetValue} itens";
            case MissionType.LoginDays:
                return $"{(int)progress} / {(int)mission.targetValue} dias";
            default:
                return $"{progress} / {mission.targetValue}";
        }
    }

    private void OnDestroy()
    {
        claimButton.onClick.RemoveAllListeners();
    }
}