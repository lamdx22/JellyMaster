using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TT
{
    public abstract class MonoBaseAction : MonoBehaviour, IAction
    {
        public virtual void Action(System.Action callbackOnComplete) { }

        public virtual void ResetAction() { }

        public void UpdateAction(float time) { }
    }
}
