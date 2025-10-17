public class WaitScanState : BaseState
{
    PayMachineCtrl _payMachine;
    PayMachineState _payMachineState;

    protected override void Awake()
    {
        base.Awake();
        _stateName = PayMachineState.WaitScan;
        _nextStates = new string[] { PayMachineState.Idle, PayMachineState.Scan };
        _payMachine = GetComponent<PayMachineCtrl>();
        _payMachineState = GetComponent<PayMachineState>();
    }

    public override void EnterState()
    {
        _payMachine.Scan.SetState(IMGState.ON);
        _payMachine.ScaneEffect.gameObject.SetActive(true);
        _payMachine.Direct.enabled = true;
    }

    public override string Execute(float dt)
    {
        for (int i = 0; i < _nextStates.Length; ++i)
        {
            if (_payMachineState.GetState(_nextStates[i]).IsSuitable())
                return _nextStates[i];
        }

        return StateName;
    }

    public override void ExitState()
    {
        _payMachine.Scan.SetState(IMGState.OFF);
        _payMachine.ScaneEffect.gameObject.SetActive(false);
        _payMachine.Direct.enabled = false;
    }

    public override bool IsSuitable()
    {
        return _payMachineState.SelectItem != null;
    }
}
