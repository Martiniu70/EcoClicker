using UnityEngine;
using System;
using System.IO;
using System.Collections;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    private const string SAVE_FILE_NAME  = "ecoclicker_save.json";
    private const float  AUTO_SAVE_INTERVAL = 30f;
    private const double OFFLINE_CAP_HOURS  = 8.0;

    private string SavePath => Path.Combine(Application.persistentDataPath, SAVE_FILE_NAME);

    // Referência ao popup de offline - atribuída no Inspector
    [SerializeField] private OfflineRewardPopup offlinePopup;

    private SaveData currentSave;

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
        Load();
        StartCoroutine(AutoSaveRoutine());
    }

    // =============================================
    // SAVE
    // =============================================

    public void Save()
    {
        if (EnergyManager.Instance == null) return;

        try
        {
            SaveData data = CollectSaveData();
            string   json = JsonUtility.ToJson(data, prettyPrint: true);
            File.WriteAllText(SavePath, json);
            Debug.Log($"[SaveManager] Jogo guardado em {SavePath}");
        }
        catch (Exception e)
        {
            Debug.LogError($"[SaveManager] Erro ao guardar: {e.Message}");
        }
    }

    private SaveData CollectSaveData()
    {
        EnergyManager em = EnergyManager.Instance;

        SaveData data = new SaveData
        {
            totalWatts              = em.totalWatts,
            totalWattsEverCollected = em.totalWattsEverCollected,
            wattsPerSecond          = em.wattsPerSecond,
            wattsPerTap             = em.wattsPerTap,
            diamonds                = em.diamonds,
            totalItemsBought        = em.totalItemsBought,
            level                   = em.level,
            xp                      = em.xp,
            xpToNextLevel           = em.xpToNextLevel,
            playerName              = PlayerPrefs.GetString("PlayerName", "JOGADOR_X"),
            lastSaveTime            = DateTime.UtcNow.ToString("o"),
            lastLoginDate           = PlayerPrefs.GetString("LastLoginDate", ""),
            loginStreak             = PlayerPrefs.GetInt("LoginStreak", 1),
            isFirstLaunch           = false
        };

        // Itens comprados
        data.SetOwnedItemsDict(em.ownedItems);

        // Missões
        if (MissionManager.Instance != null)
        {
            var (progress, completed) = MissionManager.Instance.GetSaveData();
            data.SetMissionProgressDict(progress);
            data.completedMissions = new System.Collections.Generic.List<string>(completed);
        }

        return data;
    }

    // =============================================
    // LOAD
    // =============================================

    public void Load()
    {
        if (!File.Exists(SavePath))
        {
            Debug.Log("[SaveManager] Nenhum save encontrado — primeiro lançamento.");
            currentSave = new SaveData();
            ApplySaveData(currentSave, isNewGame: true);
            return;
        }

        try
        {
            string   json = File.ReadAllText(SavePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            if (data == null)
            {
                Debug.LogWarning("[SaveManager] Save corrompido — a começar jogo novo.");
                currentSave = new SaveData();
                ApplySaveData(currentSave, isNewGame: true);
                return;
            }

            currentSave = data;
            double offlineWatts = CalculateOfflineProgress(data);
            ApplySaveData(data, isNewGame: false);

            if (offlineWatts > 0)
                offlinePopup?.Show(offlineWatts, GetTimeAway(data.lastSaveTime));

            Debug.Log($"[SaveManager] Save carregado com sucesso. Watts offline: {offlineWatts:0}");
        }
        catch (Exception e)
        {
            Debug.LogError($"[SaveManager] Erro ao carregar save: {e.Message}");
            currentSave = new SaveData();
            ApplySaveData(currentSave, isNewGame: true);
        }
    }

    private void ApplySaveData(SaveData data, bool isNewGame)
    {
        EnergyManager em = EnergyManager.Instance;
        if (em == null) return;

        em.totalWatts              = data.totalWatts;
        em.totalWattsEverCollected = data.totalWattsEverCollected;
        em.wattsPerSecond          = data.wattsPerSecond;
        em.wattsPerTap             = data.wattsPerTap;
        em.diamonds                = data.diamonds;
        em.totalItemsBought        = data.totalItemsBought;
        em.level                   = data.level;
        em.xp                      = data.xp;
        em.xpToNextLevel           = data.xpToNextLevel;
        em.ownedItems              = data.GetOwnedItemsDict();

        PlayerPrefs.SetString("PlayerName",    data.playerName);
        PlayerPrefs.SetString("LastLoginDate", data.lastLoginDate);
        PlayerPrefs.SetInt("LoginStreak",      data.loginStreak);
        if (!data.isFirstLaunch)
            PlayerPrefs.SetInt("IsFirstLaunch", 0);

        if (MissionManager.Instance != null)
            MissionManager.Instance.LoadSaveData(data.GetMissionProgressDict(), data.completedMissions);

        em.NotifyWattsChanged();
        em.NotifyProductionChanged();
    }

    // =============================================
    // OFFLINE PROGRESS
    // =============================================

    private double CalculateOfflineProgress(SaveData data)
    {
        if (string.IsNullOrEmpty(data.lastSaveTime)) return 0;
        if (data.wattsPerSecond <= 0)                return 0;

        try
        {
            DateTime lastSave = DateTime.Parse(data.lastSaveTime, null,
                System.Globalization.DateTimeStyles.RoundtripKind);

            double secondsAway = (DateTime.UtcNow - lastSave).TotalSeconds;
            double cappedSecs  = Math.Min(secondsAway, OFFLINE_CAP_HOURS * 3600);

            double offlineWatts = data.wattsPerSecond * cappedSecs;

            return offlineWatts;
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[SaveManager] Erro ao calcular progresso offline: {e.Message}");
            return 0;
        }
    }

    private TimeSpan GetTimeAway(string lastSaveTime)
    {
        if (string.IsNullOrEmpty(lastSaveTime)) return TimeSpan.Zero;
        try
        {
            DateTime last = DateTime.Parse(lastSaveTime, null,
                System.Globalization.DateTimeStyles.RoundtripKind);
            return DateTime.UtcNow - last;
        }
        catch { return TimeSpan.Zero; }
    }

    // =============================================
    // AUTO-SAVE + PAUSE
    // =============================================

    private IEnumerator AutoSaveRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(AUTO_SAVE_INTERVAL);
        while (true)
        {
            yield return wait;
            Save();
        }
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused) Save();
    }

    private void OnApplicationQuit()
    {
        Save();
    }
}