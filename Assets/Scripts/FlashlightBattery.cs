using UnityEngine;
using UnityEngine.UI;

public class FlashlightBattery : MonoBehaviour
{
    [SerializeField] private Light flashlight;
    [SerializeField] private Slider batterySlider;
    [SerializeField, Range(0, 100)] private float charge = 100f;
    [SerializeField] private float drainPerSecond = 1.4f;
    [SerializeField] private float rechargePerSecond = 0.7f;
    private bool requestedOn = true;

    private void Awake()
    {
        if (!flashlight) flashlight = GetComponentInChildren<Light>();
        Refresh();
    }

    private void Update()
    {
        if (requestedOn && charge > 0f)
        {
            charge = Mathf.Max(0f, charge - drainPerSecond * Time.deltaTime);
            if (charge <= 0f) requestedOn = false;
        }
        else if (!requestedOn)
        {
            charge = Mathf.Min(100f, charge + rechargePerSecond * Time.deltaTime);
        }
        if (flashlight) flashlight.enabled = requestedOn && charge > 0f;
        Refresh();
    }

    public void Toggle()
    {
        if (charge > 0f) requestedOn = !requestedOn;
    }

    private void Refresh()
    {
        if (batterySlider) batterySlider.value = charge / 100f;
    }
}