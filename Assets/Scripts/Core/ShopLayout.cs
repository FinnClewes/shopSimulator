using UnityEngine;

public class ShopLayout : MonoBehaviour
{
    [SerializeField] GameObject[] shelfUnits;      // in the order they unlock
    [SerializeField] int startingShelves = 1;

    [SerializeField] GameObject[] plantUnits;
    [SerializeField] int startingPlants = 0;

    public int ShelvesOwned { get; private set; }
    public int TotalShelves => shelfUnits.Length;
    public bool HasLockedShelf => ShelvesOwned < shelfUnits.Length;

    public int PlantsOwned { get; private set; }
    public int TotalPlants => plantUnits.Length;
    public bool HasLockedPlant => PlantsOwned < plantUnits.Length;

    void Awake()
    {
        ShopStats.Plants = PlantsOwned;   // keeps the patience bonus in step with the visible plants

        ShelvesOwned = Mathf.Min(startingShelves, shelfUnits.Length);
        for (int i = 0; i < shelfUnits.Length; i++)
            shelfUnits[i].SetActive(i < ShelvesOwned);     // locked shelves start hidden

        PlantsOwned = Mathf.Min(startingPlants, plantUnits.Length);
        for (int i = 0; i < plantUnits.Length; i++)
            plantUnits[i].SetActive(i < PlantsOwned);     // locked plants start hidden
    }

    public void UnlockNextShelf()
    {
        if (!HasLockedShelf) return;
        shelfUnits[ShelvesOwned].SetActive(true);          // its ShelfSlots register themselves
        ShelvesOwned++;
    }

    public void UnlockNextPlant()
    {
        if (!HasLockedPlant) return;
        plantUnits[PlantsOwned].SetActive(true);          // its PlantSlots register themselves
        PlantsOwned++;
    }
}
