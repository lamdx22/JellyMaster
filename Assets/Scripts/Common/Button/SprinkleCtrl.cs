using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class SprinkleCtrl : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    public event Action onDown, onUp, onMoved;

    [SerializeField] bool _requireMoved;
    public float TimeSprinkle { get; private set; }

    bool _isMoved = false;

    private void OnEnable()
    {
        TimeSprinkle = 0;
        _isMoved = false;
    }

    private void Update()
    {
        if (_isMoved && !_requireMoved) TimeSprinkle += Time.deltaTime;
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        if (_requireMoved) TimeSprinkle += Time.deltaTime;
        onMoved?.Invoke();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        _isMoved = true;
        onDown?.Invoke();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _isMoved = false;
        onUp?.Invoke();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (_requireMoved) TimeSprinkle += Time.deltaTime;
        onMoved?.Invoke();
    }
}
