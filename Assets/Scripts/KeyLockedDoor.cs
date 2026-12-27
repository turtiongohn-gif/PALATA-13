using UnityEngine;

public class KeyLockedDoor : MonoBehaviour, IInteractable
{
    [SerializeField] private string requiredKeyId = "ward13_key";
    [SerializeField] private InventorySystem inventory;
    [SerializeField] private Transform hinge;
    [SerializeField] private float openAngle = 95f;
    [SerializeField] private float smooth = 3f;
    private Quaternion closed, target; private bool open;
    public string Prompt => open ? "Закрыть" : (inventory && inventory.Has(requiredKeyId) ? "Открыть" : "Нужен ключ");
    private void Awake() { if (!hinge) hinge = transform; closed = hinge.localRotation; target = closed; }
    private void Update() { if (hinge) hinge.localRotation = Quaternion.Slerp(hinge.localRotation, target, Time.deltaTime * smooth); }
    public void Interact()
    {
        if (!open && (!inventory || !inventory.Has(requiredKeyId))) return;
        open = !open; target = closed * Quaternion.Euler(0, open ? openAngle : 0, 0);
    }
}
