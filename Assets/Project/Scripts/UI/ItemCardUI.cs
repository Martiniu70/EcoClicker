using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class ItemCardUI : MonoBehaviour
{
    [Header("Referências UI")]
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI bonusText;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private Button buyButton;
    [SerializeField] private Image buyButtonImage;

    private ItemData itemData;
    private Action<ItemData> onBuyCallback;

    private static readonly Color colorCanAfford    = new Color(0.26f, 0.63f, 0.28f); // verde
    private static readonly Color colorCannotAfford = new Color(0.38f, 0.38f, 0.38f); // cinza

    public void Setup(ItemData data, Action<ItemData> buyCallback)
    {
        itemData      = data;
        onBuyCallback = buyCallback;

        // Ícone
        if (iconImage != null && data.icon != null)
            iconImage.sprite = data.icon;

        // Nome
        nameText.text = data.itemName;

        // Bónus
        if (data.productionBonus > 0)
            bonusText.text = $"Geração +{UIManager.FormatWatts(data.productionBonus)}/s";
        else if (data.wattsBonus > 0)
            bonusText.text = $"+{UIManager.FormatWatts(data.wattsBonus)} Watts";
        else if (data.itemType == ItemType.Avatar)
            bonusText.text = "Visual Único";
        else
            bonusText.text = string.Empty;

        // Preço
        if (data.euroCost > 0)
            priceText.text = $"€{data.euroCost:0.00}";
        else if (data.wattsCost > 0)
            priceText.text = UIManager.FormatWatts(data.wattsCost);
        else if (data.diamondCost > 0)
            priceText.text = $"{data.diamondCost}";

        buyButton.onClick.AddListener(() => onBuyCallback?.Invoke(itemData));

        RefreshAffordability();
    }

    public void RefreshAffordability()
    {
        if (EnergyManager.Instance == null || itemData == null) return;

        bool canAfford;

        if (itemData.euroCost > 0)
            canAfford = true; // IAP — sempre disponível para tentar
        else if (itemData.wattsCost > 0)
            canAfford = EnergyManager.Instance.CanAfford(itemData.wattsCost);
        else
            canAfford = EnergyManager.Instance.CanAfford(0, itemData.diamondCost);

        buyButton.interactable = canAfford;

        if (buyButtonImage != null)
            buyButtonImage.color = canAfford ? colorCanAfford : colorCannotAfford;
    }

    private void OnDestroy()
    {
        buyButton.onClick.RemoveAllListeners();
    }
}