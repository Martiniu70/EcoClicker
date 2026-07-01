using UnityEngine;
using System;
using System.Collections.Generic;

public class MissionManager : MonoBehaviour
{
    public static MissionManager Instance { get; private set; }

    [Header("Missões — arrasta os MissionData assets aqui")]
    [SerializeField] private MissionData[] missions;

    private readonly Dictionary<string, double> missionProgress  = new Dictionary<string, double>();
    private readonly HashSet<string>            completedMissions = new HashSet<string>();

    private int loginStreak = 1;

    public event Action OnMissionsUpdated;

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
        InitializeProgress();
        CheckLoginStreak();

        if (EnergyManager.Instance != null)
        {
            EnergyManager.Instance.OnWattsChanged  += CheckWattsMissions;
            EnergyManager.Instance.OnItemPurchased += _ => CheckBuyMissions();
        }
    }

    private void OnDestroy()
    {
        if (EnergyManager.Instance != null)
        {
            EnergyManager.Instance.OnWattsChanged  -= CheckWattsMissions;
            EnergyManager.Instance.OnItemPurchased -= _ => CheckBuyMissions();
        }
    }

    // --- INICIALIZAÇÃO ---

    private void InitializeProgress()
    {
        foreach (MissionData mission in missions)
        {
            if (mission == null) continue;
            if (!missionProgress.ContainsKey(mission.missionName))
                missionProgress[mission.missionName] = 0;
        }
    }

    // --- LOGIN STREAK ---

    private void CheckLoginStreak()
    {
        string lastLoginStr = PlayerPrefs.GetString("LastLoginDate", string.Empty);
        string todayStr     = DateTime.UtcNow.Date.ToString("yyyy-MM-dd");
        loginStreak         = PlayerPrefs.GetInt("LoginStreak", 1);

        if (!string.IsNullOrEmpty(lastLoginStr))
        {
            DateTime lastLogin = DateTime.Parse(lastLoginStr);
            TimeSpan diff      = DateTime.UtcNow.Date - lastLogin.Date;

            if (diff.TotalDays == 1)      loginStreak++;  // dia consecutivo
            else if (diff.TotalDays > 1)  loginStreak = 1;// streak quebrado
            // diff == 0: mesmo dia, não altera
        }

        PlayerPrefs.SetString("LastLoginDate", todayStr);
        PlayerPrefs.SetInt("LoginStreak", loginStreak);
        Debug.Log($"[MissionManager] Login streak: {loginStreak} dias.");

        UpdateLoginMissions();
    }

    private void UpdateLoginMissions()
    {
        foreach (MissionData mission in missions)
        {
            if (mission == null || mission.missionType != MissionType.LoginDays) continue;
            missionProgress[mission.missionName] = loginStreak;
        }
        OnMissionsUpdated?.Invoke();
    }

    // --- CHECKS ---

    private void CheckWattsMissions()
    {
        if (EnergyManager.Instance == null) return;
        bool changed = false;

        foreach (MissionData mission in missions)
        {
            if (mission == null) continue;
            if (mission.missionType != MissionType.CollectWatts) continue;
            if (completedMissions.Contains(mission.missionName)) continue;

            double newProgress = EnergyManager.Instance.totalWattsEverCollected;
            if (Math.Abs(newProgress - missionProgress[mission.missionName]) > 0.01)
            {
                missionProgress[mission.missionName] = newProgress;
                changed = true;
            }
        }

        if (changed) OnMissionsUpdated?.Invoke();
    }

    private void CheckBuyMissions()
    {
        if (EnergyManager.Instance == null) return;

        foreach (MissionData mission in missions)
        {
            if (mission == null) continue;
            if (mission.missionType != MissionType.BuyItems) continue;
            if (completedMissions.Contains(mission.missionName)) continue;

            missionProgress[mission.missionName] = EnergyManager.Instance.totalItemsBought;
        }

        OnMissionsUpdated?.Invoke();
    }

    // --- RECOMPENSAS ---

    public bool IsMissionComplete(MissionData mission)
    {
        if (mission == null) return false;
        if (completedMissions.Contains(mission.missionName)) return false;
        return GetProgress(mission) >= mission.targetValue;
    }

    public bool IsAlreadyClaimed(MissionData mission)
    {
        return mission != null && completedMissions.Contains(mission.missionName);
    }

    public bool ClaimReward(MissionData mission)
    {
        if (!IsMissionComplete(mission)) return false;

        completedMissions.Add(mission.missionName);

        if (EnergyManager.Instance != null)
        {
            EnergyManager.Instance.diamonds += mission.diamondReward;
            EnergyManager.Instance.NotifyWattsChanged();
        }

        AudioManager.Instance?.PlayLevelUp();
        HapticManager.Heavy();

        Debug.Log($"[MissionManager] '{mission.missionName}' completa — +{mission.diamondReward} diamantes!");
        OnMissionsUpdated?.Invoke();
        return true;
    }

    // --- GETTERS ---

    public double       GetProgress(MissionData mission)
        => missionProgress.TryGetValue(mission.missionName, out double val) ? val : 0;

    public MissionData[] GetAllMissions() => missions;

    // Para SaveManager recolher dados
    public (Dictionary<string, double> progress, HashSet<string> completed) GetSaveData()
    {
        return (new Dictionary<string, double>(missionProgress),
                new HashSet<string>(completedMissions));
    }

    // Para SaveManager aplicar dados carregados
    public void LoadSaveData(Dictionary<string, double> progress, System.Collections.Generic.List<string> completed)
    {
        missionProgress.Clear();
        
        // 1. Carrega o que vem do ficheiro de save
        foreach (var kvp in progress)
            missionProgress[kvp.Key] = kvp.Value;

        // 2. GARANTIA DE SEGURANÇA: Preenche as missões que faltam (novas ou de save vazio)
        foreach (MissionData mission in missions)
        {
            if (mission != null && !missionProgress.ContainsKey(mission.missionName))
            {
                missionProgress[mission.missionName] = 0;
            }
        }

        completedMissions.Clear();
        foreach (string name in completed)
            completedMissions.Add(name);

        OnMissionsUpdated?.Invoke();
        Debug.Log("[MissionManager] Dados de missões carregados do save.");
    }
}