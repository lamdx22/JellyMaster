using System;
using TT;
using UnityEngine;
using UnityEngine.UI;

public class ProcessCtrl : BaseProcess
{
    public Action onDone;
    public override float CurrentValue
    {
        get => base.CurrentValue;
        set
        {
            _currentValue = value;
            OnChangeValue(_currentValue);
        }
    }

    [SerializeField] Image _fill;

    protected override void OnChangeValue(float value)
    {
        if (value >= _maxValue)
        {
            onDone?.Invoke();
        }
        Display();
    }

    protected override void Display()
    {
        _fill.fillAmount = CurrentValue / MaxValue;
    }
}
