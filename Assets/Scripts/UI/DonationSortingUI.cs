using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class DonationSortingUI : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] TMP_Text itemText;
    [SerializeField] TMP_Text countText;

    DonationBin bin;
    public bool IsOpen { get; private set; }

    public void Open(DonationBin b)
    {
        bin = b;
        IsOpen = true;
        panel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Refresh();
    }

    public void Close()
    {
        IsOpen = false;
        panel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void OnKeep() { bin.Keep(); AfterChoice(); }   // Keep button
    public void OnDiscard() { bin.Discard(); AfterChoice(); }   // Bin button

    void AfterChoice()
    {
        if (bin.Count == 0) Close();
        else Refresh();
    }

    void Refresh()
    {
        if (!bin.TryPeek(out var d)) return;
        itemText.text = $"{d.Name}\n{(d.isClean ? "Clean" : "Dirty")}\nWorth about \u20AC{d.baselinePrice}";
        countText.text = $"{bin.Count} to sort";
    }

    void Update()
    {
        if (IsOpen && Keyboard.current.escapeKey.wasPressedThisFrame) Close();
    }
}
