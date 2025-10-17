using Assets.SimpleLocalization.Scripts;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TT
{
    [RequireComponent(typeof(UnityEngine.UI.Image))]
    public class LevelProcessCtrl : BaseProcess
    {
        public event Action<int> onChangeLevel;

        [SerializeField] protected Image _fill;
        [SerializeField] protected TextMeshProUGUI _processTxt;
        [SerializeField] protected TextMeshProUGUI _levelTxt;

        protected int _level;
        protected int _maxLevel;

        public virtual int Level
        {
            get
            {
                return _level;
            }
            set
            {
                _level = value;
                if (onChangeLevel != null)
                    onChangeLevel(_level);
            }
        }

        public virtual int MaxLevel
        {
            get
            {
                return _maxLevel;
            }
            set
            {
                _maxLevel = value;
            }
        }

        public override float MaxValue
        {
            get => base.MaxValue;
            set
            {
                _maxValue = value;
            }
        }

        public override float CurrentValue
        {
            get => base.CurrentValue;
            set
            {
                _currentValue = value;
                OnChangeValue(_currentValue);
            }
        }

        private void Start()
        {
            LocalizationManager.OnLocalizationChanged += () =>
            {
                _levelTxt?.SetText(LocalizationManager.Localize("Level") + " " + _level.ToString());
            };
        }

        public virtual bool Init(int[] levelExp)
        {
            return true;
        }

        protected override void OnChangeValue(float value)
        {
            if (value >= _maxValue)
            {
                float expLeftOver = value - _maxValue;
                Level++;
                CurrentValue = expLeftOver;
            }
            Display();
        }

        protected override void Display()
        {
            _fill.fillAmount = (_currentValue - MinValue) / (_maxValue - MinValue);
            _levelTxt?.SetText(LocalizationManager.Localize("Level") + " " + _level.ToString());
            _processTxt?.SetText(_currentValue.ToString() + " / " + _maxValue.ToString());
        }
    }
}
