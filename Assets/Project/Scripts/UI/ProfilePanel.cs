using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ProfileUI : MonoBehaviour
{
    [Header("Diamantes")]
    [SerializeField] private TextMeshProUGUI diamondText;

    [Header("Avatar & Nome")]
    [SerializeField] private TextMeshProUGUI playerNameText;
    [SerializeField] private TMP_InputField  nameInputField;
    [SerializeField] private TextMeshProUGUI levelText;

    [Header("Stats")]
    [SerializeField] private TextMeshProUGUI totalWattsValue;
    [SerializeField] private TextMeshProUGUI generationValue;

    [Header("XP")]
    [SerializeField] private Image           xpBarFill;
    [SerializeField] private TextMeshProUGUI xpText;

    [Header("Botões")]
    [SerializeField] private Button btnEditProfile;

    private bool editMode = false;
    private bool isSaving = false;

    private void OnEnable()
    {
        RefreshAll();

        if (EnergyManager.Instance != null)
        {
            EnergyManager.Instance.OnWattsChanged      += RefreshAll;
            EnergyManager.Instance.OnProductionChanged += RefreshAll;
        }

        btnEditProfile.onClick.AddListener(ToggleEditMode);

        if (nameInputField != null)
            nameInputField.onEndEdit.AddListener(OnNameSubmitted);

        // Garantir que começa em modo de visualização
        SetEditMode(false);
    }

    private void OnDisable()
    {
        if (EnergyManager.Instance != null)
        {
            EnergyManager.Instance.OnWattsChanged      -= RefreshAll;
            EnergyManager.Instance.OnProductionChanged -= RefreshAll;
        }

        btnEditProfile.onClick.RemoveListener(ToggleEditMode);

        if (nameInputField != null)
            nameInputField.onEndEdit.RemoveListener(OnNameSubmitted);
    }

    private void RefreshAll()
    {
        if (EnergyManager.Instance == null) return;

        EnergyManager em = EnergyManager.Instance;

        // Diamantes
        if (diamondText != null)
            diamondText.text = $"{em.diamonds} Diamantes";

        // Nome e nível
        string savedName = PlayerPrefs.GetString("PlayerName", "JOGADOR_X");
        if (playerNameText != null)
            playerNameText.text = savedName;
        if (levelText != null)
            levelText.text = em.level.ToString();

        // Stats
        if (totalWattsValue != null)
            totalWattsValue.text = $"+{UIManager.FormatWatts(em.totalWattsEverCollected)}";
        if (generationValue != null)
            generationValue.text = $"+{UIManager.FormatWatts(em.wattsPerSecond)}/s";

        // XP
        float xpRatio = (float)(em.xp / em.xpToNextLevel);
        if (xpBarFill != null)
            xpBarFill.fillAmount = Mathf.Clamp01(xpRatio);
        if (xpText != null)
            xpText.text = $"Nível {em.level} — {UIManager.FormatWatts(em.xp)} / {UIManager.FormatWatts(em.xpToNextLevel)} XP";
    }

    private void ToggleEditMode()
    {
        // Se já estamos a meio do processo de guardar, ignora o clique do botão
        if (isSaving) return;
        if (editMode)
        {
            OnNameSubmitted(nameInputField.text);
        }
        else
        {
            SetEditMode(true);
        }
    }

    private void SetEditMode(bool editing)
    {
        editMode = editing;

        if (playerNameText  != null) playerNameText.gameObject.SetActive(!editing);
        if (nameInputField  != null)
        {
            nameInputField.gameObject.SetActive(editing);
            if (editing)
            {
                nameInputField.text = PlayerPrefs.GetString("PlayerName", "JOGADOR_X");
                nameInputField.Select();
                nameInputField.ActivateInputField();
            }
        }

        if (btnEditProfile != null)
        {
            TextMeshProUGUI btnText = btnEditProfile.GetComponentInChildren<TextMeshProUGUI>();
            if (btnText != null)
                btnText.text = editing ? "GUARDAR" : "EDITAR PERFIL";
        }
    }

    private void OnNameSubmitted(string newName)
    {
        if (!editMode || isSaving) return;

        isSaving = true; // Levanta o lock do clique do botão

        string trimmed = newName.Trim();
        if (string.IsNullOrEmpty(trimmed)) trimmed = "JOGADOR_X";

        PlayerPrefs.SetString("PlayerName", trimmed);
        Debug.Log($"[ProfileUI] Nome guardado: {trimmed}");

        SetEditMode(false);
        RefreshAll();

        // Tira lock passado 0.1 segundos (tempo suficiente para o botão já ter registado o clique)
        Invoke(nameof(ResetSaveFlag), 0.1f);
    }

    private void ResetSaveFlag()
    {
        isSaving = false;
    }
}