using UnityEngine;
using UnityEngine.EventSystems;

public class LookZone : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    public Vector2 LookDelta { get; private set; }

    private bool dragging = false;

    public void OnPointerDown(PointerEventData eventData)
    {
        dragging = true;
        LookDelta = Vector2.zero;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        dragging = false;
        LookDelta = Vector2.zero;
    }

    public void OnDrag(PointerEventData eventData)
    {
        LookDelta = eventData.delta;
    }

    void LateUpdate()
    {
        // IMPORTANT:
        // If we are dragging but we DIDN'T receive a drag event this frame,
        // force LookDelta to zero so camera doesn't keep drifting.
        if (dragging)
            LookDelta = Vector2.zero;
    }
}