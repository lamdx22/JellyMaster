using UnityEngine;

public class IdleState : BaseState
{
    [SerializeField] float _timeHungry = 15f;
    int _leanId;
    bool _firstShow = true;
    protected override void Awake()
    {
        base.Awake();
        _stateName = StateMachine.IdleState;
        _nextStates = new string[] { StateMachine.BeforeEatState, StateMachine.SelfieState };
    }

    private void OnDisable()
    {
        _firstShow = true;
    }

    public override void EnterState()
    {
        _character.PlayAnimByName(_firstShow ? StateMachine.Hungry : StateMachine.IdleState, true);

        _firstShow = false;
        _leanId = LeanTween.delayedCall(_timeHungry, () =>
        {
            _character.PlayAnimByName(StateMachine.Hungry1, true);
        }).id;
    }

    public override string Execute(float dt)
    {
        for (int i = 0; i < _nextStates.Length; ++i)
        {
            var state = _stateMachine.GetState(_nextStates[i]);
            if (state != null && _stateMachine.GetState(_nextStates[i]).IsSuitable())
                return _nextStates[i];
        }

        return StateName;
    }

    public override void ExitState()
    {
        LeanTween.cancel(_leanId);
    }

    public override bool IsSuitable()
    {
        if (!_stateMachine.IsSelectItem ||
            (_stateMachine.IsSelectItem && _stateMachine.Distance() > _stateMachine.DistanceBeforeEat))
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
