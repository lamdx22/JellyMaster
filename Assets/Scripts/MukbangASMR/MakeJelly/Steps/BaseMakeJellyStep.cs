using System;
using UnityEngine;

public abstract class BaseMakeJellyStep : MonoBehaviour, IMakeItemStep
{
    protected event Action onDone;

    protected MakeJellyPanel _panel;

    protected virtual void Awake()
    {
        _panel = GetComponent<MakeJellyPanel>();
    }

    public virtual void EnterStep(Action onDone)
    {
        if (_panel == null) _panel = GetComponent<MakeJellyPanel>();
        this.onDone = onDone;
    }

    public abstract void ExitStep();

    protected virtual void OnDoneStep()
    {
        onDone?.Invoke();
    }
}
