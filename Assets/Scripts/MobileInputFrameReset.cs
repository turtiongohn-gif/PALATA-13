using UnityEngine;

public class MobileInputFrameReset : MonoBehaviour
{
    public static bool InteractPressed { get; private set; }
    public static bool FlashlightPressed { get; private set; }

    public void PressInteract() => InteractPressed = true;
    public void PressFlashlight() => FlashlightPressed = true;

    private void LateUpdate()
    {
        InteractPressed = false;
        FlashlightPressed = false;
    }
}