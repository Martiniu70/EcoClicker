using UnityEngine;
using System.Collections.Generic;

public class MissionsUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Transform  contentParent;
    [SerializeField] private GameObject missionRowPrefab;

    private readonly List<MissionRowUI> spawnedRows = new List<MissionRowUI>();

    private void OnEnable()
    {
        PopulateMissions();

        if (MissionManager.Instance != null)
            MissionManager.Instance.OnMissionsUpdated += RefreshAllRows;
    }

    private void OnDisable()
    {
        if (MissionManager.Instance != null)
            MissionManager.Instance.OnMissionsUpdated -= RefreshAllRows;
    }

    private void PopulateMissions()
    {
        foreach (Transform child in contentParent)
            Destroy(child.gameObject);
        spawnedRows.Clear();

        if (MissionManager.Instance == null)
        {
            Debug.LogWarning("[MissionsUI] MissionManager.Instance é null.");
            return;
        }

        MissionData[] missions = MissionManager.Instance.GetAllMissions();
        if (missions == null || missions.Length == 0)
        {
            Debug.LogWarning("[MissionsUI] Nenhuma missão encontrada.");
            return;
        }

        foreach (MissionData mission in missions)
        {
            if (mission == null) continue;
            GameObject   rowGO = Instantiate(missionRowPrefab, contentParent);
            MissionRowUI row   = rowGO.GetComponent<MissionRowUI>();
            row.Setup(mission, OnClaimReward);
            spawnedRows.Add(row);
        }
    }

    private void OnClaimReward(MissionData mission)
    {
        if (MissionManager.Instance == null) return;
        bool success = MissionManager.Instance.ClaimReward(mission);
        if (success)
            Debug.Log($"[MissionsUI] Recompensa reclamada: {mission.missionName}");
    }

    private void RefreshAllRows()
    {
        foreach (MissionRowUI row in spawnedRows)
            row?.Refresh();
    }
}