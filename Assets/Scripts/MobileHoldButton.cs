using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Attach to a UI button. Assign the player controller and choose Run or Crouch.</summary>
public class MobileHoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public enum HoldAction { Run, Crouch }
    [SerializeField] private FirstPersonController player;
    [SerializeField] private HoldAction action = HoldAction.Run;

    public void OnPointerDown(PointerEventData eventData) => SetHeld(true);
    public void OnPointerUp(PointerEventData eventData) => SetHeld(false);
    public void OnPointerExit(PointerEventData eventData) => SetHeld(false);

    private void OnDisable() => SetHeld(false);

    private void SetHeld(bool held)
    {
        if (!player) return;
        if (action == HoldAction.Run) player.SetRunning(held);
        else player.SetCrouching(held);
    }
}