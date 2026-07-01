using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource musicSource;

    [Header("Volumes")]
    [Range(0f, 1f)] [SerializeField] private float musicVolume = 0.5f;
    [Range(0f, 1f)] [SerializeField] private float sfxVolume = 1f;

    [Header("Música Ambiente")]
    [SerializeField] private AudioClip ambientMusicClip;

    [Header("SFX Clips")]
    [SerializeField] private AudioClip tapClip;
    [SerializeField] private AudioClip windClip;
    [SerializeField] private AudioClip purchaseClip;
    [SerializeField] private AudioClip shakeClip;
    [SerializeField] private AudioClip levelUpClip;

    private bool sfxEnabled   = true;
    private bool musicEnabled = true;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(transform.root.gameObject);

        // Carregar preferências guardadas
        sfxEnabled   = PlayerPrefs.GetInt("SoundEnabled",   1) == 1;
        musicEnabled = PlayerPrefs.GetInt("MusicEnabled",   1) == 1;
    }

    private void Start()
    {
        // Aplicar os volumes iniciais
        if (musicSource != null) musicSource.volume = musicVolume;
        if (sfxSource != null) sfxSource.volume = sfxVolume;

        // Subscrever eventos do SensorManager
        if (SensorManager.Instance != null)
        {
            SensorManager.Instance.OnShakeActivated += _ => PlayShake();
            SensorManager.Instance.OnWindChanged    += OnWindChanged;
        }

        if (ambientMusicClip != null && musicEnabled)
            PlayMusic(ambientMusicClip);
    }

    // --- ATUALIZAR VOLUMES EM TEMPO REAL NO INSPECTOR ---
    private void OnValidate()
    {
        if (musicSource != null) musicSource.volume = musicVolume;
        if (sfxSource != null) sfxSource.volume = sfxVolume;
    }

    // --- MÉTODOS DE CONVENIÊNCIA ---
    public void PlayTap()      => PlaySFX(tapClip);
    public void PlayWind()     => PlaySFX(windClip);
    public void PlayPurchase() => PlaySFX(purchaseClip);
    public void PlayShake()    => PlaySFX(shakeClip);
    public void PlayLevelUp()  => PlaySFX(levelUpClip);

    // --- CORE ---
    public void PlaySFX(AudioClip clip)
    {
        if (!sfxEnabled || clip == null || sfxSource == null) return;
        sfxSource.PlayOneShot(clip, sfxVolume);
    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null || musicSource == null) return;
        musicSource.clip   = clip;
        musicSource.loop   = true;
        musicSource.volume = musicVolume; 
        musicSource.mute   = !musicEnabled;
        
        if (musicEnabled)
            musicSource.Play();
    }

    public void SetSFXEnabled(bool enabled)
    {
        sfxEnabled = enabled;
        if (!enabled && sfxSource != null)
        {
            sfxSource.Stop(); 
        }
        PlayerPrefs.SetInt("SoundEnabled", enabled ? 1 : 0);
    }

    public void SetMusicEnabled(bool enabled)
    {
        musicEnabled = enabled;
        PlayerPrefs.SetInt("MusicEnabled", enabled ? 1 : 0);

        if (musicSource != null)
        {
            musicSource.mute = !enabled;
            
            if (!enabled)
            {
                musicSource.Stop(); 
            }
            else
            {
                if (ambientMusicClip != null && !musicSource.isPlaying)
                    PlayMusic(ambientMusicClip);
            }
        }
    }

    private void OnWindChanged(bool active)
    {
        if (active) PlayWind();
    }
}