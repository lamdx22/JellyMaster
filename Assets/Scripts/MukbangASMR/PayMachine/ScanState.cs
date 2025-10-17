using UnityEngine;

public class ScanState : BaseState
{
    [SerializeField] float _scaleVal = 1.2f;
    [SerializeField] float _timeScale = 0.3f;
    [SerializeField] float _timeMove = 0.3f;
    [SerializeField] Transform _toPos;
    [SerializeField] AudioClip _scanSound;
    [SerializeField] LeanTweenType _easeMove;
    PayMachineCtrl _payMachine;
    PayMachineState _payMachineState;

    bool _isExecute = false;

    ScanItem _item;

    protected override void Awake()
    {
        base.Awake();
        _stateName = PayMachineState.Scan;
        _nextStates = new string[] { PayMachineState.Done, PayMachineState.Idle };
        _payMachine = GetComponent<PayMachineCtrl>();
        _payMachineState = GetComponent<PayMachineState>();
    }

    public override void EnterState()
    {
        _item = _payMachineState.SelectItem;
        _item.BlockControl = true;
        _item.transform.position = _item.transform.position;
        _isExecute = true;
        _payMachine.CurScreen = PayScreen.Bill;
        _payMachine.PrintItem(_item.SO);
        var seq = LeanTween.sequence();
        AudioManager.Instance.PlaySoundEffect(_scanSound);
        Transform target = _item.transform;
        Vector3 scale = target.localScale;
        seq.append(target.LeanScale(scale * _scaleVal, _timeScale));
        seq.append(target.LeanScale(scale, _timeScale));
        seq.append(() => { _isExecute = false; });
        seq.append(target.LeanMove(_toPos.position, _timeMove).setEase(_easeMove));
        seq.append(() => { target.gameObject.SetActive(false); });
    }

    public override string Execute(float dt)
    {
        if (_isExecute) return StateName;
        _item.IsScan = true;
        if (_payMachineState.SelectItem != null && _payMachineState.SelectItem.Equals(_item))
        {
            _payMachineState.SelectItem = null;
        }

        for (int i = 0; i < _nextStates.Length; ++i)
        {
            if (_payMachineState.GetState(_nextStates[i]).IsSuitable())
                return _nextStates[i];
        }

        return StateName;
    }

    public override void ExitState()
    {
    }

    public override bool IsSuitable()
    {
        return _payMachineState.GetDistance() <= _payMachineState.DistanceScan;
    }
}
