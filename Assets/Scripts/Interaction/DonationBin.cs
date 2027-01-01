using UnityEngine;
using System.Collections.Generic;

public enum DonationType { Plates, Books, TShirts, Balls }

public struct Donation
{
    public DonationType type;
    public int baselinePrice;
    public bool isClean;
    public bool isRubbish;

    public string Name
    {
        get
        {
            switch (type)
            {
                case DonationType.Plates: return isRubbish ? "Cracked plate" : "Plate";
                case DonationType.Books: return isRubbish ? "Water-damaged book" : "Book";
                case DonationType.TShirts: return isRubbish ? "Torn t-shirt" : "T-shirt";
                default: return isRubbish ? "Flat ball" : "Ball";
            }
        }
    }
}

public class DonationBin : MonoBehaviour, IInteractable
{
    public static DonationBin Instance { get; private set; }

    [SerializeField] Transform dropPoint;        // where customers walk to (on the NavMesh)
    [SerializeField] Transform outputPoint;      // where kept items appear
    [SerializeField] Item itemPrefab;
    [SerializeField] DonationSortingUI sortingUI;

    [Header("Donation mix")]
    [SerializeField] float cleanChance = 0.4f;
    [SerializeField] float rubbishChance = 0.2f;

    readonly Queue<Donation> donations = new();  // FIFO: the oldest donation is sorted first

    public Transform DropPoint => dropPoint;
    public int Count => donations.Count;
    public event System.Action OnCountChanged;

    void Awake() => Instance = this;

    public string Prompt
    {
        get
        {
            var carrier = Carrier.Instance;
            if (sortingUI.IsOpen) return "";
            if (carrier.HasItem && carrier.Held.isRubbish) return "throw away rubbish";
            return Count == 0 ? "no donations" : $"sort donations ({Count})";
        }
    }

    public void Interact()
    {
        var carrier = Carrier.Instance;
        if (sortingUI.IsOpen) return;

        if (carrier.HasItem && carrier.Held.isRubbish)
        {
            Destroy(carrier.TakeHeld().gameObject);
            return;
        }
        if (Count > 0) sortingUI.Open(this);
    }

    // ---- customers ----
    public void AddDonation()
    {
        var type = (DonationType)Random.Range(0, 4);
        donations.Enqueue(new Donation
        {
            type = type,
            baselinePrice = BaselineFor(type),
            isClean = Random.value < cleanChance,
            isRubbish = Random.value < rubbishChance
        });
        OnCountChanged?.Invoke();
    }

    static int BaselineFor(DonationType t)
    {
        switch (t)
        {
            case DonationType.Plates: return 5;
            case DonationType.Books: return 1;
            case DonationType.TShirts: return 7;
            default: return 3;
        }
    }

    // ---- sorting UI ----
    public bool TryPeek(out Donation d) => donations.TryPeek(out d);

    public void Keep()
    {
        var d = donations.Dequeue();
        var item = Instantiate(itemPrefab, outputPoint.position, Quaternion.identity);
        item.Setup(d);
        OnCountChanged?.Invoke();
    }

    public void Discard()
    {
        donations.Dequeue();
        OnCountChanged?.Invoke();
    }

    // Items bought from the night shop: never rubbish, always dirty so you still use the cleaning station
    public void SpawnPurchasedStock(int count)
    {
        for (int i = 0; i < count; i++)
        {
            var type = (DonationType)Random.Range(0, 4);
            var d = new Donation
            {
                type = type,
                baselinePrice = BaselineFor(type),
                isClean = false,
                isRubbish = false
            };

            Vector3 offset = new Vector3(Random.Range(-0.4f, 0.4f), 0.2f * i, Random.Range(-0.4f, 0.4f));   // stops them stacking on one spot
            var item = Instantiate(itemPrefab, outputPoint.position + offset, Quaternion.identity);
            item.Setup(d);
        }
    }
}
