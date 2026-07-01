using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class EnergyManager : MonoBehaviour
{
    public static EnergyManager Instance { get; private set; }

    [Header("Watts")]
    public double totalWatts = 0;
    public double totalWattsEverCollected = 0; // tracking para missões
    public double wattsPerSecond = 0;
    public double wattsPerTap = 1;

    [Header("Multiplicadores")]
    public double tapMultiplier = 1;
    public double passiveMultiplier = 1;
    private bool shakeActive = false;

    [Header("Diamantes")]
    public int diamonds = 0;

    [Header("Progresso")]
    public int level = 1;
    public double xp = 0;
    public double xpToNextLevel = 100;
    public int totalItemsBought = 0; // tracking para missões

    [Header("Itens comprados")]
    public Dictionary<string, int> ownedItems = new Dictionary<string, int>();

    // Eventos — subscritos pelo UIManager, MissionManager, etc.
    public event Action OnWattsChanged;
    public event Action OnProductionChanged;
    public event Action<string> OnItemPurchased;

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

    private void Update()
    {
        if (wattsPerSecond <= 0) return;

        double gained = wattsPerSecond * passiveMultiplier * Time.deltaTime;
        totalWatts += gained;
        totalWattsEverCollected += gained;
        OnWattsChanged?.Invoke();
    }

    // --- TAP ---

    public void AddWattsFromTap()
    {
        double gained = wattsPerTap * tapMultiplier;
        totalWatts += gained;
        totalWattsEverCollected += gained;
        AddXP(gained * 0.1); 
        OnWattsChanged?.Invoke();
    }

    public void NotifyProductionChanged() => OnProductionChanged?.Invoke();

    public void NotifyWattsChanged() => OnWattsChanged?.Invoke();
    
    // --- ECONOMIA ---

    public bool CanAfford(double wattsCost, int diamondCost = 0)
    {
        return totalWatts >= wattsCost && diamonds >= diamondCost;
    }

    public void SpendWatts(double amount)
    {
        totalWatts -= amount;
        totalWatts = Math.Max(0, totalWatts);
        OnWattsChanged?.Invoke();
    }

    public void SpendDiamonds(int amount)
    {
        diamonds -= amount;
        diamonds = Math.Max(0, diamonds);
        OnWattsChanged?.Invoke();
    }

    public bool BuyItem(ItemData item)
    {
        // Compras reais (IAP) ficam para depois
        if (item.itemType == ItemType.Premium)
            return false;

        // Verificar se pode comprar
        bool canAfford = item.wattsCost > 0
            ? CanAfford(item.wattsCost)
            : CanAfford(0, item.diamondCost);

        if (!canAfford) return false;

        // Gastar moeda
        if (item.wattsCost > 0)
            SpendWatts(item.wattsCost);
        else if (item.diamondCost > 0)
            SpendDiamonds(item.diamondCost);

        // Aplicar bónus
        if (item.productionBonus > 0)
        {
            wattsPerSecond += item.productionBonus;
            OnProductionChanged?.Invoke();
        }

        if (item.wattsBonus > 0)
        {
            totalWatts += item.wattsBonus;
            totalWattsEverCollected += item.wattsBonus;
        }

        // Registar
        if (ownedItems.ContainsKey(item.itemName))
            ownedItems[item.itemName]++;
        else
            ownedItems[item.itemName] = 1;

        totalItemsBought++;

        // XP proporcional ao custo do item
        AddXP(Math.Max(item.wattsCost * 0.01, 10));

        OnItemPurchased?.Invoke(item.itemName);
        return true;
    }

    // --- SENSORES (implementados na Fase 5) ---

    public void ActivateShakeMultiplier(float duration, double multiplier = 3.0)
    {
        if (shakeActive) return;
        StartCoroutine(ShakeMultiplierRoutine(duration, multiplier));
    }

    private IEnumerator ShakeMultiplierRoutine(float duration, double multiplier)
    {
        shakeActive = true;
        tapMultiplier = multiplier;
        Debug.Log($"[EnergyManager] Shake ativo: {multiplier}x por {duration}s");
        yield return new WaitForSeconds(duration);
        tapMultiplier = 1;
        shakeActive = false;
        Debug.Log("[EnergyManager] Shake terminou.");
    }

    public void ActivateWindBonus(double bonus)
    {
        totalWatts += bonus;
        totalWattsEverCollected += bonus;
        OnWattsChanged?.Invoke();
        Debug.Log($"[EnergyManager] Wind bonus: +{bonus} Watts");
    }

    // --- NÍVEIS ---

    private void AddXP(double amount)
    {
        xp += amount;
        while (xp >= xpToNextLevel)
        {
            xp -= xpToNextLevel;
            level++;
            xpToNextLevel = 100 * Math.Pow(1.5, level);
            Debug.Log($"[EnergyManager] Level up! Nível {level}");
        }
    }
}