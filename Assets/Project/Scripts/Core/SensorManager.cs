using UnityEngine;
using System;
using System.Collections;

public class SensorManager : MonoBehaviour
{
    public static SensorManager Instance { get; private set; }

    // --- EVENTOS subscritos pelo UIManager ---
    public event Action<float> OnShakeActivated;  // float = duração do bónus
    public event Action        OnShakeDeactivated;
    public event Action<bool>  OnWindChanged;     // true = sopro ativo

    // --- ACELERÓMETRO ---
    [Header("Acelerómetro")]
    [SerializeField] private float shakeThreshold        = 2.5f;
    [SerializeField] private float shakeDurationRequired = 0.3f;
    [SerializeField] private float shakeBonusDuration    = 5f;
    [SerializeField] private float shakeCooldown         = 10f;
    [SerializeField] private float shakeMultiplier       = 3f;

    private float shakeTimer          = 0f;
    private float shakeCooldownTimer  = 0f;
    private bool  shakeCooldownActive = false;

    // --- MICROFONE ---
    [Header("Microfone")]
    [SerializeField] private float micThreshold    = 0.02f;
    [SerializeField] private float micTimeout      = 2f;
    [SerializeField] private int   micSampleWindow = 256;

    private AudioClip micClip;
    private string    micDevice;
    private bool      micActive    = false;
    private bool      windActive   = false;
    private float     silenceTimer = 0f;
    private Coroutine micRoutine;

    // --- SETTINGS ---
    [HideInInspector] public bool accelerometerEnabled = true;
    [HideInInspector] public bool microphoneEnabled    = true;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(transform.root.gameObject);
    }

    private void Start()
    {
        RequestMicrophonePermission();
    }

    // =============================================
    // ACELERÓMETRO
    // =============================================

    private void Update()
    {
        HandleAccelerometer();
        HandleShakeCooldown();
    }

    private void HandleAccelerometer()
    {
        if (!accelerometerEnabled) return;
        if (shakeCooldownActive)   return;

#if UNITY_EDITOR
        // No Editor: primir a tecla S para simular shake (sensores não funcionam no Editor)
        if (Input.GetKeyDown(KeyCode.S))
        {
            Debug.Log("[SensorManager] Shake simulado pelo teclado (S).");
            ActivateShake();
        }
        return;
#endif

        float magnitude = Input.acceleration.magnitude;

        if (magnitude > shakeThreshold)
        {
            shakeTimer += Time.deltaTime;
            if (shakeTimer >= shakeDurationRequired)
                ActivateShake();
        }
        else
        {
            shakeTimer = 0f;
        }
    }

    private void HandleShakeCooldown()
    {
        if (!shakeCooldownActive) return;
        shakeCooldownTimer -= Time.deltaTime;
        if (shakeCooldownTimer <= 0f)
        {
            shakeCooldownActive = false;
            shakeCooldownTimer  = 0f;
            OnShakeDeactivated?.Invoke();
            Debug.Log("[SensorManager] Cooldown do shake terminou.");
        }
    }

    private void ActivateShake()
    {
        shakeTimer          = 0f;
        shakeCooldownActive = true;
        shakeCooldownTimer  = shakeCooldown;

        if (EnergyManager.Instance != null)
            EnergyManager.Instance.ActivateShakeMultiplier(shakeBonusDuration, shakeMultiplier);
        
        HapticManager.Heavy();

        OnShakeActivated?.Invoke(shakeBonusDuration);
        Debug.Log($"[SensorManager] Shake ativado! {shakeMultiplier}x por {shakeBonusDuration}s. Cooldown: {shakeCooldown}s");
    }

    // =============================================
    // MICROFONE
    // =============================================

    private void RequestMicrophonePermission()
    {
    #if UNITY_ANDROID && !UNITY_EDITOR
            if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Microphone))
            {
                UnityEngine.Android.Permission.RequestUserPermission(UnityEngine.Android.Permission.Microphone);
            }
            StartCoroutine(WaitAndStartMicrophone());
    #else
            StartMicrophone();
    #endif
    }

    private IEnumerator WaitAndStartMicrophone()
    {
        // Espera pacientemente que o jogador clique em "Permitir" na janela do Android
        yield return new WaitUntil(() => UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Microphone));
        
        StartMicrophone();
        Debug.Log("[SensorManager] Permissão de microfone validada no Android.");
    }

    private IEnumerator PermissionRoutine()
    {
        yield return Application.RequestUserAuthorization(UserAuthorization.Microphone);

        if (Application.HasUserAuthorization(UserAuthorization.Microphone))
        {
            StartMicrophone();
            Debug.Log("[SensorManager] Permissão de microfone concedida.");
        }
        else
        {
            Debug.LogWarning("[SensorManager] Permissão de microfone negada — soprar desativado.");
            microphoneEnabled = false;
        }
    }

    private void StartMicrophone()
    {
        if (Microphone.devices.Length == 0)
        {
            Debug.LogWarning("[SensorManager] Nenhum microfone encontrado no dispositivo.");
            microphoneEnabled = false;
            return;
        }

        micDevice = Microphone.devices[0];
        micClip   = Microphone.Start(micDevice, true, 1, 44100);
        micActive = true;
        micRoutine = StartCoroutine(SampleMicrophoneRoutine());
        Debug.Log($"[SensorManager] Microfone iniciado: {micDevice}");
    }

    private void StopMicrophone()
    {
        if (micRoutine != null)
        {
            StopCoroutine(micRoutine);
            micRoutine = null;
        }
        if (Microphone.IsRecording(micDevice))
            Microphone.End(micDevice);

        micActive = false;
        SetWindActive(false);
    }

    private IEnumerator SampleMicrophoneRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(0.1f);

        while (micActive)
        {
            if (microphoneEnabled && EnergyManager.Instance != null)
            {
                float amplitude = GetMicAmplitude();

                if (amplitude > micThreshold)
                {
                    silenceTimer = 0f;
                    double bonus = CalculateWindBonus(amplitude);
                    EnergyManager.Instance.ActivateWindBonus(bonus);
                    SetWindActive(true);
                }
                else
                {
                    silenceTimer += 0.1f;
                    if (silenceTimer >= micTimeout)
                        SetWindActive(false);
                }
            }

            yield return wait;
        }
    }

    private float GetMicAmplitude()
    {
        if (micClip == null) return 0f;

        int position = Microphone.GetPosition(micDevice);
        if (position < micSampleWindow) return 0f;

        float[] samples = new float[micSampleWindow];
        micClip.GetData(samples, position - micSampleWindow);

        float sum = 0f;
        foreach (float s in samples)
            sum += s * s;

        return Mathf.Sqrt(sum / micSampleWindow); // amplitude RMS
    }

    private double CalculateWindBonus(float amplitude)
    {
        // Escala com intensidade: sopro mais forte = mais watts
        float intensity = Mathf.Clamp(amplitude / micThreshold, 1f, 10f);
        return EnergyManager.Instance.wattsPerTap * intensity * 0.1;
    }

    private void SetWindActive(bool active)
    {
        if (windActive == active) return;
        windActive = active;
        OnWindChanged?.Invoke(active);
        Debug.Log($"[SensorManager] Vento: {(active ? "ATIVO" : "inativo")}");
    }

    // Para e reinicia o microfone quando o jogo vai para segundo plano
    private void OnApplicationPause(bool paused)
    {
        if (paused) StopMicrophone();
        else        RequestMicrophonePermission();
    }

    private void OnDestroy()
    {
        StopMicrophone();
    }
}