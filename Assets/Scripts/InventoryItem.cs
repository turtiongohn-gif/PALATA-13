using UnityEngine;

[CreateAssetMenu(menuName = "PALATA 13/Inventory Item", fileName = "InventoryItem")]
public class InventoryItem : ScriptableObject
{
    public string itemId;
    public string displayName;
    [TextArea(2, 5)] public string description;
    public Sprite icon;
}
