using UnityEngine;
using UnityEngine.EventSystems;

public class DragDropItem : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] protected Vector2 _offset;
    public Vector2 Offset => _offset;
    public virtual void OnDrag(PointerEventData eventData)
    {
        transform.position = ScreenUtils.GetTouchPosition(Offset);
    }

    public virtual void OnPointerDown(PointerEventData eventData)
    {
        transform.position = ScreenUtils.GetTouchPosition(Offset);
    }

    public virtual void OnPointerUp(PointerEventData eventData)
    {
        transform.localPosition = Vector3.zero;
    }
}
