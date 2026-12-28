using UnityEngine;

public class ShopLayout : MonoBehaviour
{
    [SerializeField] GameObject[] shelfUnits;      // in the order they unlock
    [SerializeField] int startingShelves = 1;

    public int ShelvesOwned { get; private set; }
    public int TotalShelves => shelfUnits.Length;
    public bool HasLockedShelf => ShelvesOwned < shelfUnits.Length;

    void Awake()
    {
        ShelvesOwned = Mathf.Min(startingShelves, shelfUnits.Length);
        for (int i = 0; i < shelfUnits.Length; i++)
            shelfUnits[i].SetActive(i < ShelvesOwned);     // locked shelves start hidden
    }

    public void UnlockNextShelf()
    {
        if (!HasLockedShelf) return;
        shelfUnits[ShelvesOwned].SetActive(true);          // its ShelfSlots register themselves
        ShelvesOwned++;
    }
}
