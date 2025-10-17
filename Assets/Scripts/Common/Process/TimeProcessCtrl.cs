using System;
using UnityEngine;

public class TimeProcessCtrl : ProcessCtrl
{
    private void Update()
    {
        this.CurrentValue -= Time.deltaTime;
    }

    public virtual void StartTime(float time, Action callbackOnDone)
    {
        this.MaxValue = time;
        this.MinValue = 0;
        this.CurrentValue = time;
        onDone = callbackOnDone;
        enabled = true;
    }

    protected override void OnChangeValue(float value)
    {
        if (value <= _minValue)
        {
            onDone?.Invoke();
            onDone = null;
            enabled = false;
        }
        Display();
    }
}
