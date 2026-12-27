using UnityEngine;

public class SimpleDoor : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform hinge;
    [SerializeField] private float openAngle = 95f;
    [SerializeField] private float speed = 3f;
    [SerializeField] private bool locked;
    private bool open;
    private Quaternion closedRotation;
    private Quaternion targetRotation;

    public string Prompt => locked ? "Заперто" : (open ? "Закрыть" : "Открыть");

    private void Awake()
    {
        if (!hinge) hinge = transform;
        closedRotation = hinge.localRotation;
        targetRotation = closedRotation;
    }

    private void Update()
    {
        if (hinge) hinge.localRotation = Quaternion.Slerp(hinge.localRotation, targetRotation, Time.deltaTime * speed);
    }

    public void Interact()
    {
        if (locked) return;
        open = !open;
        targetRotation = closedRotation * Quaternion.Euler(0, open ? openAngle : 0, 0);
    }

    public void Unlock() => locked = false;
}