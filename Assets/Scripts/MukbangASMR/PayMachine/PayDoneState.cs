public class PayDoneState : BaseState
{
    PayMachineCtrl _payMachine;

    protected override void Awake()
    {
        base.Awake();
        _stateName = PayMachineState.Done;
        _nextStates = new string[] { };
        _payMachine = GetComponent<PayMachineCtrl>();
    }

    public override void EnterState()
    {
        _payMachine.DoneBtn.gameObject.SetActive(true);
    }

    public override string Execute(float dt)
    {
        return StateName;
    }

    public override void ExitState()
    {
        _payMachine.DoneBtn.gameObject.SetActive(false);
    }

    public override bool IsSuitable()
    {
        return _payMachine.IsScanAll();
    }
}
