using System;

namespace TT
{
    public interface ICondition
    {
        bool IsSuitable { get; }
        Action<ICondition> CallbackOnSuitable { set; }

        void ResetCondition();
    }
}
