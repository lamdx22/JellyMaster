using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum StepState { Wait, Process, Done }

public class StepIconCtrl : MonoBehaviour
{
    [SerializeField] Image _icon;
    [SerializeField] StepState _state;
    [SerializeField] List<Sprite> _stateSprites;

    public StepState State
    {
        get
        {
            return _state;
        }
        set
        {
            _state = value;
            _icon.sprite = _stateSprites[(int)_state];
        }
    }
}
