using UnityEngine;

public class MobileInputFrameReset : MonoBehaviour
{
    private static bool interactRequested;
    public void PressInteract() => interactRequested = true;
    public static bool ConsumeInteract()
    {
        bool value = interactRequested;
        interactRequested = false;
        return value;
    }
}