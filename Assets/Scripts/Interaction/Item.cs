using UnityEngine;

public class Item : MonoBehaviour, IInteractable
{
    public DonationType type;
    public int baselinePrice = 5;
    public bool isClean;
    public bool isRubbish;
    public float cleaningScore = 1f;

    Rigidbody rb;
    Collider col;
    Renderer rend;

    public string Prompt => "pick up";

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
        rend = GetComponentInChildren<Renderer>();
        RefreshColour();
    }

    public void Interact()
    {
        if (!Carrier.Instance.HasItem)
            Carrier.Instance.PickUp(this);
    }

    public void SetHeld(bool held)
    {
        rb.isKinematic = held;
        col.enabled = !held;   // so the held item doesn't block your raycast
    }

    public void Setup(Donation d)
    {
        type = d.type;
        baselinePrice = d.baselinePrice;
        isClean = d.isClean;
        isRubbish = d.isRubbish;
        cleaningScore = 1f;
        RefreshColour();
    }

    public void MarkClean(float score)
    {
        cleaningScore = score;
        isClean = true;
        RefreshColour();
    }

    void RefreshColour()
    {
        if (rend == null) return;

        Color c;
        switch (type)
        {
            case DonationType.Plates: c = Color.white; break;
            case DonationType.Books: c = new Color(0.25f, 0.45f, 0.9f); break;
            case DonationType.TShirts: c = new Color(0.3f, 0.75f, 0.35f); break;
            default: c = new Color(0.95f, 0.55f, 0.15f); break;
        }
        rend.material.color = isClean ? c : Color.Lerp(c, new Color(0.3f, 0.2f, 0.1f), 0.55f);
    }
}