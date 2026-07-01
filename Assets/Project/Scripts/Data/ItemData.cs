using UnityEngine;

public enum ItemType { Infrastructure, Avatar, Premium }

[CreateAssetMenu(fileName = "NewItem", menuName = "EcoClicker/Item Data")]
public class ItemData : ScriptableObject
{
    [Header("Identificação")]
    public string itemName;
    [TextArea] public string description;
    public Sprite icon;
    public ItemType itemType;

    [Header("Custos")]
    public double wattsCost;
    public int diamondCost;
    public float euroCost;

    [Header("Bónus")]
    public double wattsBonus;        // watts instantâneos ao comprar
    public double productionBonus;   // watts/s adicionados ao comprar
}