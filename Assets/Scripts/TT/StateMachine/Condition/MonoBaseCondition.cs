using System;
using UnityEngine;


namespace TT
{
    public abstract class MonoBaseCondition : MonoBehaviour, ICondition
    {
        [SerializeField] protected bool _isSuitable = false;
        protected Action<ICondition> _onSuitable;
        public virtual bool IsSuitable => _isSuitable;

        public virtual System.Action<ICondition> CallbackOnSuitable
        {
            set
            {
                _onSuitable = value;
            }
        }

        public virtual void ResetCondition()
        {
            SetSuitableCondition(false);
        }

        protected virtual void SetSuitableCondition(bool suitable)
        {
            _isSuitable = suitable;
            if (_onSuitable != null)
            {
                _onSuitable(this);
            }
        }
    }
}
