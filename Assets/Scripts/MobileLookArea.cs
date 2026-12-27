using UnityEngine;
using UnityEngine.EventSystems;

public class MobileLookArea : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    public Vector2 ConsumeDelta()
    {
        Vector2 value = delta;
        delta = Vector2.zero;
        return value;
    }
    private Vector2 delta;
    private Vector2 previous;
    private bool tracking;

    public void OnPointerDown(PointerEventData eventData)
    {
        previous = eventData.position;
        tracking = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!tracking) return;
        delta += eventData.position - previous;
        previous = eventData.position;
    }
}