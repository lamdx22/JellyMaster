using System;
using UnityEngine;

namespace TT
{
    public abstract class BaseAction : IAction
    {
        public virtual void Action(System.Action callbackOnComplete) { callbackOnComplete?.Invoke(); }

        public virtual void UpdateAction(float time) { }

        public virtual void ResetAction() { }
    }
}
