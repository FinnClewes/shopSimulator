using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class NightShop : MonoBehaviour
{
    [Header("References")]
    [SerializeField] EconomyManager economy;
    [SerializeField] CleaningStation cleaningStation;
    [SerializeField] ShopLayout layout;
    [SerializeField] GameObject panel;

    [Header("UI")]
    [SerializeField] TMP_Text moneyText;
    [SerializeField] Button suppliesButton;
    [SerializeField] Button plantButton;
    [SerializeField] Button shelfButton;
    [SerializeField] TMP_Text suppliesLabel;
    [SerializeField] TMP_Text plantLabel;
    [SerializeField] TMP_Text shelfLabel;
    [SerializeField] Button stockButton;
    [SerializeField] TMP_Text stockLabel;

    [Header("Prices (placeholders)")]
    [SerializeField] int suppliesPrice = 15;
    [SerializeField] int suppliesUses = 5;
    [SerializeField] int plantPrice = 25;
    [SerializeField] int maxPlants = 8;
    [SerializeField] int shelfPrice = 40;
    [SerializeField] int stockPrice = 12;
    [SerializeField] int stockCount = 4;

    public void Open()
    {
        panel.SetActive(true);
        Refresh();
    }

    public void Close() => panel.SetActive(false);

    public void BuySupplies()
    {
        if (economy.Spend(suppliesPrice))
            cleaningStation.AddUses(suppliesUses);
        Refresh();
    }

    public void BuyPlant()
    {
        if (ShopStats.Plants < maxPlants && economy.Spend(plantPrice))
            ShopStats.Plants++;
        layout.UnlockNextPlant();
        Refresh();
    }

    public void BuyShelf()
    {
        if (layout.HasLockedShelf && economy.Spend(shelfPrice))
            layout.UnlockNextShelf();
        Refresh();
    }

    public void BuyStock()
    {
        if (economy.Spend(stockPrice))
            DonationBin.Instance.SpawnPurchasedStock(stockCount);
        Refresh();
    }

    void Refresh()
    {
        int money = economy.Money;
        moneyText.text = $"Money: \u20AC{money}";

        suppliesLabel.text = $"Cleaning supplies +{suppliesUses}  (\u20AC{suppliesPrice})\nYou have {cleaningStation.UsesRemaining}";
        suppliesButton.interactable = money >= suppliesPrice;

        bool plantsMaxed = ShopStats.Plants >= maxPlants;
        plantLabel.text = plantsMaxed
            ? "Plant (maximum reached)"
            : $"Plant  (\u20AC{plantPrice})\nCustomers stay happier  ({ShopStats.Plants}/{maxPlants})";
        plantButton.interactable = !plantsMaxed && money >= plantPrice;

        bool noShelves = !layout.HasLockedShelf;
        shelfLabel.text = noShelves
            ? "Shelf (none left)"
            : $"Shelf  (\u20AC{shelfPrice})\nShelves: {layout.ShelvesOwned}/{layout.TotalShelves}";
        shelfButton.interactable = !noShelves && money >= shelfPrice;

        stockLabel.text = $"Stock box  (\u20AC{stockPrice})\n{stockCount} random items";
        stockButton.interactable = money >= stockPrice;
    }
}
