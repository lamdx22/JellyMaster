using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class PhoneLiveEvent : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public Action PointerUp, PointerDown;
    public void OnPointerDown(PointerEventData eventData)
    {
        PointerDown?.Invoke();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        PointerUp?.Invoke();
    }
}
