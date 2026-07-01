using System;
using System.Collections.Generic;
using UnityEngine;

// Nota: JsonUtility não serializa Dictionary<> diretamente.
// Usamos listas paralelas que depois convertemos para Dictionary no load.

[Serializable]
public class SaveData
{
    // --- ECONOMIA ---
    public double totalWatts              = 0;
    public double totalWattsEverCollected = 0;
    public double wattsPerSecond          = 0;
    public double wattsPerTap             = 1;
    public int    diamonds                = 0;
    public int    totalItemsBought        = 0;

    // --- PROGRESSO ---
    public int    level         = 1;
    public double xp            = 0;
    public double xpToNextLevel = 100;

    // --- JOGADOR ---
    public string playerName = "JOGADOR_X";

    // --- ITENS COMPRADOS (Dictionary serializado como listas paralelas) ---
    public List<string> ownedItemKeys   = new List<string>();
    public List<int>    ownedItemValues = new List<int>();

    // --- MISSÕES ---
    public List<string> missionProgressKeys   = new List<string>();
    public List<double> missionProgressValues = new List<double>();
    public List<string> completedMissions     = new List<string>();

    // --- TEMPO ---
    public string lastSaveTime  = "";  // DateTime ISO 8601
    public string lastLoginDate = "";
    public int    loginStreak   = 1;

    // --- FLAGS ---
    public bool isFirstLaunch = true;

    // --- HELPERS de conversão ---

    public Dictionary<string, int> GetOwnedItemsDict()
    {
        var dict = new Dictionary<string, int>();
        for (int i = 0; i < ownedItemKeys.Count && i < ownedItemValues.Count; i++)
            dict[ownedItemKeys[i]] = ownedItemValues[i];
        return dict;
    }

    public void SetOwnedItemsDict(Dictionary<string, int> dict)
    {
        ownedItemKeys.Clear();
        ownedItemValues.Clear();
        foreach (var kvp in dict)
        {
            ownedItemKeys.Add(kvp.Key);
            ownedItemValues.Add(kvp.Value);
        }
    }

    public Dictionary<string, double> GetMissionProgressDict()
    {
        var dict = new Dictionary<string, double>();
        for (int i = 0; i < missionProgressKeys.Count && i < missionProgressValues.Count; i++)
            dict[missionProgressKeys[i]] = missionProgressValues[i];
        return dict;
    }

    public void SetMissionProgressDict(Dictionary<string, double> dict)
    {
        missionProgressKeys.Clear();
        missionProgressValues.Clear();
        foreach (var kvp in dict)
        {
            missionProgressKeys.Add(kvp.Key);
            missionProgressValues.Add(kvp.Value);
        }
    }
}