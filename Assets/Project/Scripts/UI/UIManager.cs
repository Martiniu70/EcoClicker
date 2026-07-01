using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Painéis")]
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private GameObject updatesPanel;
    [SerializeField] private GameObject missionsPanel;
    [SerializeField] private GameObject profilePanel;
    [SerializeField] private GameObject settingsPanel;

    [Header("HUD")]
    [SerializeField] private TextMeshProUGUI wattsText;
    [SerializeField] private TextMeshProUGUI productionText;
    [SerializeField] private Image progressBarFill;
    [SerializeField] private GameObject shakeIndicator;
    [SerializeField] private GameObject windIndicator;

    [Header("Outros")]
    [SerializeField] private GameObject tapButton;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        CloseAllPanels();
        HideShakeIndicator();
        SetWindIndicator(false);

        // Subscrever eventos do EnergyManager
        if (EnergyManager.Instance != null)
        {
            EnergyManager.Instance.OnWattsChanged     += RefreshHUD;
            EnergyManager.Instance.OnProductionChanged += RefreshHUD;
        }
        else
        {
            Debug.LogError("[UIManager] EnergyManager.Instance é null no Start. Verifica a ordem de inicialização.");
        }

        if (SensorManager.Instance != null)
        {
            SensorManager.Instance.OnShakeActivated   += ShowShakeIndicator;
            SensorManager.Instance.OnShakeDeactivated += HideShakeIndicator;
            SensorManager.Instance.OnWindChanged      += SetWindIndicator;
        }
        else
        {
            Debug.LogError("[UIManager] SensorManager.Instance é null no Start. Verifica a ordem de inicialização.");
        }

        // Atualizar HUD com valores iniciais
        RefreshHUD();
    }

    private void OnDestroy()
    {
        if (EnergyManager.Instance != null)
        {
            EnergyManager.Instance.OnWattsChanged     -= RefreshHUD;
            EnergyManager.Instance.OnProductionChanged -= RefreshHUD;
        }
        if (SensorManager.Instance != null)
        {
            SensorManager.Instance.OnShakeActivated   -= ShowShakeIndicator;
            SensorManager.Instance.OnShakeDeactivated -= HideShakeIndicator;
            SensorManager.Instance.OnWindChanged      -= SetWindIndicator;
        }
    }

    // --- HUD ---

    private void RefreshHUD()
    {
        if (EnergyManager.Instance == null) return;

        wattsText.text = $"{FormatWatts(EnergyManager.Instance.totalWatts)}";
        productionText.text = $"Produção Atual: {FormatWatts(EnergyManager.Instance.wattsPerSecond)}/s";

        // Barra de progresso — representa progresso para o próximo nível de XP
        if (progressBarFill != null)
        {
            float xpRatio = (float)(EnergyManager.Instance.xp / EnergyManager.Instance.xpToNextLevel);
            progressBarFill.fillAmount = Mathf.Clamp01(xpRatio);
        }
    }

    private void ShowShakeIndicator(float duration)
    {
        if (shakeIndicator != null)
            shakeIndicator.SetActive(true);
    }

    private void HideShakeIndicator()
    {
        if (shakeIndicator != null)
            shakeIndicator.SetActive(false);
    }

    private void SetWindIndicator(bool active)
    {
        if (windIndicator != null)
            windIndicator.SetActive(active);
    }

    // --- PAINÉIS ---

    public void OpenPanel(GameObject panel)
    {
        CloseAllPanels();
        panel.SetActive(true);
        tapButton.SetActive(false);
    }

    public void CloseAllPanels()
    {
        shopPanel.SetActive(false);
        updatesPanel.SetActive(false);
        missionsPanel.SetActive(false);
        profilePanel.SetActive(false);
        settingsPanel.SetActive(false);
        if (tapButton != null)
            tapButton.SetActive(true);

        TutorialManager.Instance?.NotifyShopClosed();
    }

    // Chamados pelos botões da NavBar e TopBar
    public void OpenShop()
    {
        OpenPanel(shopPanel);
        TutorialManager.Instance?.NotifyShopOpened();
    }

    public void OpenUpdates()  => OpenPanel(updatesPanel);
    public void OpenMissions() => OpenPanel(missionsPanel);
    public void OpenProfile()  => OpenPanel(profilePanel);
    public void OpenSettings() => OpenPanel(settingsPanel);

    // --- FORMATAÇÃO DE NÚMEROS ---

    public static string FormatWatts(double value)
    {
        if (value >= 1_000_000_000_000) return $"{value / 1_000_000_000_000:0.#}T";
        if (value >= 1_000_000_000)     return $"{value / 1_000_000_000:0.#}G";
        if (value >= 1_000_000)         return $"{value / 1_000_000:0.#}M";
        if (value >= 1_000)             return $"{value / 1_000:0.#}k";
        return $"{value:0}";
    }
}