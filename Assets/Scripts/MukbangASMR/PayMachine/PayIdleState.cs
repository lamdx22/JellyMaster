public class PayIdleState : BaseState
{
    PayMachineCtrl _payMachine;
    PayMachineState _payMachineState;
    protected override void Awake()
    {
        base.Awake();
        _stateName = PayMachineState.Idle;
        _nextStates = new string[] { PayMachineState.WaitScan };
        _payMachine = GetComponent<PayMachineCtrl>();
        _payMachineState = GetComponent<PayMachineState>();
    }

    public override void EnterState()
    {
        _payMachine.DoneBtn.gameObject.SetActive(false);
        _payMachine.Scan.SetState(IMGState.OFF);
        _payMachine.ScaneEffect.gameObject.SetActive(false);
        _payMachine.Direct.enabled = false;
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

    }

    public override bool IsSuitable()
    {
        return _payMachineState.SelectItem == null ||
            (_payMachineState.GetDistance() > _payMachineState.DistanceScan && _payMachineState.CurrentState == PayMachineState.Scan);
    }
}
