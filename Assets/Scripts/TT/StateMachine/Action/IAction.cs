using System;

namespace TT
{
    public interface IAction
    {
        void Action(System.Action callbackOnComplete);
        void UpdateAction(float time);
        void ResetAction();
    }
}
