using UnityEngine;
using System.Collections.Generic;

public class ShopUI : MonoBehaviour
{
    [Header("Dados — arrasta os ItemData assets aqui")]
    [SerializeField] private ItemData[] items;

    [Header("UI")]
    [SerializeField] private Transform contentParent;  // o Content do ScrollView
    [SerializeField] private GameObject itemCardPrefab;

    private readonly List<ItemCardUI> spawnedCards = new List<ItemCardUI>();

    private void OnEnable()
    {
        // Sempre que o painel abre, reconstrói os cards com dados atuais
        PopulateShop();

        if (EnergyManager.Instance != null)
            EnergyManager.Instance.OnWattsChanged += RefreshAllCards;
    }

    private void OnDisable()
    {
        if (EnergyManager.Instance != null)
            EnergyManager.Instance.OnWattsChanged -= RefreshAllCards;
    }

    private void PopulateShop()
    {
        // Limpar cards anteriores
        foreach (Transform child in contentParent)
            Destroy(child.gameObject);
        spawnedCards.Clear();

        if (items == null || items.Length == 0)
        {
            Debug.LogWarning("[ShopUI] Nenhum item atribuído no Inspector.");
            return;
        }

        foreach (ItemData item in items)
        {
            if (item == null) continue;
            GameObject cardGO = Instantiate(itemCardPrefab, contentParent);
            ItemCardUI card   = cardGO.GetComponent<ItemCardUI>();

            if (card == null)
            {
                Debug.LogError("[ShopUI] O prefab ItemCard não tem o componente ItemCardUI.");
                continue;
            }

            card.Setup(item, OnBuyItem);
            spawnedCards.Add(card);
        }
    }

    private void OnBuyItem(ItemData item)
    {
        if (EnergyManager.Instance == null) return;

        bool success = EnergyManager.Instance.BuyItem(item);

        if (success)
        {
            AudioManager.Instance?.PlayPurchase(); // <- adiciona
            HapticManager.Medium(); 
            Debug.Log($"[ShopUI] Comprado com sucesso: {item.itemName}");
            RefreshAllCards();
        }
        else
        {
            Debug.Log($"[ShopUI] Compra falhada: {item.itemName} — watts ou diamantes insuficientes.");
            //AudioManager.Instance?.PlayFailedPurchase();
        }
    }

    private void RefreshAllCards()
    {
        foreach (ItemCardUI card in spawnedCards)
            card?.RefreshAffordability();
    }
}