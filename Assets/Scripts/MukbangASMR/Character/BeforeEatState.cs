public class BeforeEatState : BaseState
{
    [UnityEngine.SerializeField] float _waitTime = 0.4f;
    bool _wait = false;
    protected override void Awake()
    {
        base.Awake();
        _stateName = StateMachine.BeforeEatState;
        _nextStates = new string[] { StateMachine.EatingState, StateMachine.IdleState };
    }

    public override void EnterState()
    {
        _wait = true;
        _character.PlayAnimByName(StateMachine.BeforeEatState, false);
        LeanTween.delayedCall(_waitTime, () => _wait = false);
    }

    public override string Execute(float dt)
    {
        if (_wait) return StateName;
        for (int i = 0; i < _nextStates.Length; ++i)
        {
            if (_stateMachine.GetState(_nextStates[i]).IsSuitable()) return _nextStates[i];
        }

        return StateName;
    }

    public override void ExitState()
    {

    }

    public override bool IsSuitable()
    {
        if (_stateMachine.IsSelectItem
            && _stateMachine.Distance() <= _stateMachine.DistanceBeforeEat)
        {
            return true;
        }

        return false;
    }
}
