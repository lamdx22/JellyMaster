using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DayNightBackground : MonoBehaviour
{
    [SerializeField] protected Image _background;
    [SerializeField] protected Sprite _dayIMG, _nightIMG;

    TimeSpan _startDay = new TimeSpan(6, 0, 0);
    TimeSpan _endDay = new TimeSpan(18, 30, 0);

    protected virtual void Awake()
    {
        if(_background == null) _background = GetComponent<Image>();
    }

    private void OnEnable()
    {
        _background.sprite = IsDayTime() ? _dayIMG : _nightIMG;
    }

    public bool IsDayTime()
    {
        DateTime now = DateTime.Now;

        return (now.TimeOfDay >= _startDay) && (now.TimeOfDay < _endDay);
    }
}
