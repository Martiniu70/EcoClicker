using UnityEngine;
using System.Collections;
using TMPro;


public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance { get; private set; }

    [Header("Referências UI — arrasta do Canvas")]
    [SerializeField] private TutorialOverlayUI overlayUI;
    [SerializeField] private RectTransform     tapButtonRect;
    [SerializeField] private RectTransform     shopButtonRect;
    [SerializeField] private RectTransform     shopCloseButtonRect;
    [SerializeField] private GameObject        sensorHintPanel;
    [SerializeField] private TextMeshProUGUI   sensorHintText;

    // Estado
    private int  currentStep   = 0;
    private int  tapCount      = 0;
    private bool tutorialActive = false;

    // Flags de condição por step
    private bool shopWasOpened = false;
    private bool shakeDetected = false;
    private bool windDetected  = false;

    // Consultado por TapController e UIManager
    public bool IsTutorialActive => tutorialActive;
    public bool WaitingForTap    => tutorialActive && currentStep == 0;
    public bool WaitingForShop   => tutorialActive && currentStep == 1;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(transform.root.gameObject);
    }

    private void Start()
    {
        StartCoroutine(StartupSequence());
    }

    private IEnumerator StartupSequence()
    {
        // 1. Espera 1 frame para garantir que o SaveManager terminou de carregar os dados
        yield return null; 

        // 2. Verifica se é a primeira vez e arranca o tutorial
        bool isFirst = PlayerPrefs.GetInt("IsFirstLaunch", 1) == 1;
        if (isFirst)
        {
            StartTutorial();
        }

        // 3. Iniciar a rotina de hint de sensores, que corre continuamente em background.
        StartCoroutine(SensorHintRoutine());
    }

    private IEnumerator CheckFirstLaunch()
    {
        yield return null; // espera 1 frame para SaveManager terminar o Load

        bool isFirst = PlayerPrefs.GetInt("IsFirstLaunch", 1) == 1;
        if (isFirst)
            StartTutorial();
    }

    // =============================================
    // TUTORIAL SEQUENCE
    // =============================================

    public void StartTutorial()
    {
        tutorialActive = true;
        currentStep    = 0;
        tapCount       = 0;
        Debug.Log("[TutorialManager] Tutorial iniciado.");
        ShowStep(0);

        // Subscrever eventos para detetar condições
        if (SensorManager.Instance != null)
        {
            SensorManager.Instance.OnShakeActivated += _ => { shakeDetected = true; };
            SensorManager.Instance.OnWindChanged    += active => { if (active) windDetected = true; };
        }
    }

    private void ShowStep(int step)
    {
        switch (step)
        {
            case 0: // TAP para gerar
                overlayUI.Show(
                    "Toca aqui para começar a gerar energia!",
                    tapButtonRect,
                    showNext: false,
                    showSkip: true
                );
                overlayUI.OnNextClicked -= AdvanceStep;
                overlayUI.OnSkipClicked -= SkipTutorial;
                overlayUI.OnNextClicked += AdvanceStep;
                overlayUI.OnSkipClicked += SkipTutorial;
                break;

            case 1: // Abrir loja
                overlayUI.Show(
                    "Usa os teus Watts para comprar upgrades na loja!",
                    shopButtonRect,
                    showNext: false,
                    showSkip: true
                );
                break;

            case 2: // Shake
                overlayUI.Show(
                    "Agita o telemóvel para ativar um multiplicador de 3x!",
                    target: null,
                    showNext: true,
                    showSkip: true
                );
                StartCoroutine(WaitForCondition(() => shakeDetected, onComplete: AdvanceStep));
                break;

            case 3: // Microfone
                overlayUI.Show(
                    "Sopra para o microfone para fazer girar as turbinas e ganhar energia!",
                    target: null,
                    showNext: true,
                    showSkip: true
                );
                StartCoroutine(WaitForCondition(() => windDetected, onComplete: AdvanceStep));
                break;

            case 4: // Fim
                CompleteTutorial();
                break;
        }
    }

    public void AdvanceStep()
    {
        currentStep++;
        Debug.Log($"[TutorialManager] Avançar para step {currentStep}");
        ShowStep(currentStep);
    }

    public void SkipTutorial()
    {
        Debug.Log("[TutorialManager] Tutorial saltado.");
        CompleteTutorial();
    }

    private void CompleteTutorial()
    {
        tutorialActive = false;
        overlayUI.Hide();
        overlayUI.OnNextClicked -= AdvanceStep;
        overlayUI.OnSkipClicked -= SkipTutorial;

        PlayerPrefs.SetInt("IsFirstLaunch", 0);
        SaveManager.Instance?.Save();

        Debug.Log("[TutorialManager] Tutorial completo.");
    }

    // Espera que uma condição seja verdadeira antes de avançar automaticamente
    private IEnumerator WaitForCondition(System.Func<bool> condition, System.Action onComplete)
    {
        float timeout = 15f; // avança automaticamente após 15s se condição não cumprida
        float elapsed = 0f;

        while (!condition() && elapsed < timeout)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }

        if (tutorialActive)
            onComplete?.Invoke();
    }

    // =============================================
    // NOTIFICAÇÕES EXTERNAS
    // =============================================

    // Chamado pelo TapController
    public void NotifyTap()
    {
        if (!tutorialActive || currentStep != 0) return;
        tapCount++;
        if (tapCount >= 3)
            AdvanceStep();
    }

    // Chamado pelo UIManager
    public void NotifyShopOpened()
    {
        if (!tutorialActive || currentStep != 1) return;
        shopWasOpened = true;

        overlayUI.Show(
            "Boa! Agora clica no [X] para fechar a loja e continuar.",
            target: shopCloseButtonRect, 
            showNext: false,
            showSkip: false
        );
    }

    public void NotifyShopClosed()
    {
        if (!tutorialActive || currentStep != 1 || !shopWasOpened) return;
        
        // Só agora é que avançamos para o Shake (Step 2)
        AdvanceStep(); 
    }

    // =============================================
    // HINT DE SENSORES CONTÍNUO
    // =============================================

    private float lastSensorUseTime = 0f;
    private const float SENSOR_HINT_DELAY = 60f;

    private IEnumerator SensorHintRoutine()
    {
        // Aguarda tutorial terminar antes de mostrar hints
        yield return new WaitUntil(() => !tutorialActive);
        yield return new WaitForSeconds(60f); 

        if (SensorManager.Instance != null)
        {
            // Deteta Shake: Atualiza o tempo e esconde o painel 
            SensorManager.Instance.OnShakeActivated += _ => { 
                lastSensorUseTime = Time.time;
                if (sensorHintPanel != null) sensorHintPanel.SetActive(false);
            };

            // Deteta Vento: Atualiza o tempo e esconde o painel
            SensorManager.Instance.OnWindChanged += active => { 
                if (active) {
                    lastSensorUseTime = Time.time;
                    if (sensorHintPanel != null) sensorHintPanel.SetActive(false);
                }
            };
        }

        lastSensorUseTime = Time.time;

        while (true)
        {
            yield return new WaitForSeconds(5f);
            
            bool shouldShow = (Time.time - lastSensorUseTime) > SENSOR_HINT_DELAY;
            
            if (sensorHintPanel != null && shouldShow) 
            {
                // Escolhe à sorte qual a dica a mostrar )
                if (sensorHintText != null)
                {
                    bool showShake = UnityEngine.Random.value > 0.5f;
                    if (showShake)
                        sensorHintText.text = "Agita o telemóvel para um bónus!";
                    else
                        sensorHintText.text = "Sopra para gerar vento!";
                }

                sensorHintPanel.SetActive(true);
            }
        }
    }
}