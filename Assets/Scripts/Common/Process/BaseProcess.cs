using System;
using UnityEngine;

namespace TT
{
    public abstract class BaseProcess : TTMonoBehaviour
    {
        protected float _minValue = 0;
        protected float _currentValue;
        protected float _maxValue;

        public virtual float MinValue { set; get; }

        public virtual float CurrentValue
        {
            set
            {
                _currentValue = value;
                if (_currentValue < _minValue) _currentValue = _minValue;
                if (_currentValue > _maxValue) _currentValue = _maxValue;
            }
            get => _currentValue;
        }

        public virtual float MaxValue
        {
            set
            {
                _maxValue = value;
                if (_currentValue > _maxValue) CurrentValue = _maxValue;
            }
            get => _maxValue;
        }

        public virtual void LinearlyValue(float newValue, Action callbackOnComplete)
        {
            float preValue = _currentValue;
            CurrentValue = newValue;
            this.UpdateValue(preValue, _currentValue, OnChangeValue, callbackOnComplete);
        }

        protected abstract void OnChangeValue(float value);
        protected virtual void Display()
        {
            Vector3 currentScale = transform.localScale;
            transform.localScale = new Vector3(_currentValue / _maxValue, currentScale.y, currentScale.z);
        }
    }
}
