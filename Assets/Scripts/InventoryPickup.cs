using UnityEngine;

public class InventoryPickup : MonoBehaviour, IInteractable
{
    [SerializeField] private InventoryItem item;
    [SerializeField] private int amount = 1;
    [SerializeField] private InventorySystem inventory;
    public string Prompt => item ? "Подобрать: " + item.displayName : "Подобрать";
    public void Interact() { if (inventory && item && inventory.Add(item, amount)) Destroy(gameObject); }
}
