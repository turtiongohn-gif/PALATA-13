using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventorySystem : MonoBehaviour
{
    [System.Serializable] public class Slot { public InventoryItem item; public int amount; }
    [SerializeField, Min(1)] private int capacity = 8;
    [SerializeField] private List<Slot> slots = new List<Slot>();
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private Transform slotRoot;
    [SerializeField] private GameObject slotPrefab;
    [SerializeField] private Text selectedItemLabel;
    public InventoryItem SelectedItem { get; private set; }
    public bool Add(InventoryItem item, int amount = 1)
    {
        if (!item || amount < 1) return false;
        Slot found = slots.Find(s => s.item == item);
        if (found != null) found.amount += amount;
        else { if (slots.Count >= capacity) return false; slots.Add(new Slot { item = item, amount = amount }); }
        Refresh(); return true;
    }
    public bool Has(string id) { return slots.Exists(s => s.item && s.item.itemId == id && s.amount > 0); }
    public bool Remove(string id, int amount = 1)
    {
        Slot found = slots.Find(s => s.item && s.item.itemId == id);
        if (found == null || amount < 1 || found.amount < amount) return false;
        found.amount -= amount; if (found.amount == 0) slots.Remove(found);
        if (SelectedItem && SelectedItem.itemId == id) SelectedItem = null;
        Refresh(); return true;
    }
    public void Select(int index)
    {
        if (index < 0 || index >= slots.Count) return;
        SelectedItem = slots[index].item;
        if (selectedItemLabel) selectedItemLabel.text = SelectedItem ? SelectedItem.displayName : "";
    }
    public void ToggleInventory() { if (inventoryPanel) inventoryPanel.SetActive(!inventoryPanel.activeSelf); }
    private void Refresh()
    {
        if (!slotRoot || !slotPrefab) return;
        for (int i = slotRoot.childCount - 1; i >= 0; i--) Destroy(slotRoot.GetChild(i).gameObject);
        for (int i = 0; i < slots.Count; i++)
        {
            int index = i; GameObject view = Instantiate(slotPrefab, slotRoot);
            Text label = view.GetComponentInChildren<Text>();
            if (label) label.text = slots[i].item.displayName + " x" + slots[i].amount;
            Button button = view.GetComponent<Button>(); if (button) button.onClick.AddListener(() => Select(index));
        }
    }
}
