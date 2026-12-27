using UnityEngine;
using UnityEngine.UI;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private Camera viewCamera;
    [SerializeField] private float distance = 2.6f;
    [SerializeField] private Text promptText;
    private IInteractable current;

    private void Update()
    {
        current = null;
        if (viewCamera && Physics.Raycast(viewCamera.transform.position, viewCamera.transform.forward, out RaycastHit hit, distance))
            current = hit.collider.GetComponentInParent<IInteractable>();

        if (promptText) promptText.text = current != null ? current.Prompt : string.Empty;
        if (current != null && (Input.GetKeyDown(KeyCode.E) || MobileInputFrameReset.ConsumeInteract()))
            current.Interact();
        else if (current == null) MobileInputFrameReset.ConsumeInteract();
    }
}