using UnityEngine;

public enum MissionType { CollectWatts, BuyItems, LoginDays }

[CreateAssetMenu(fileName = "NewMission", menuName = "EcoClicker/Mission Data")]
public class MissionData : ScriptableObject
{
    [Header("Identificação")]
    public string missionName;
    [TextArea] public string description;
    public Sprite icon;
    public MissionType missionType;

    [Header("Objetivo e Recompensa")]
    public double targetValue;
    public int diamondReward;
}