using Spine;
using UnityEngine;

public class SelfieState : BaseState
{
    [SerializeField] PhoneLiveEvent _phoneEvent;
    [SerializeField] string[] _animList;
    bool _onDone = true;
    int _lastIndex = -1;

    bool _isClick = false;

    protected override void Awake()
    {
        base.Awake();
        _stateName = StateMachine.SelfieState;
        _nextStates = new string[] { StateMachine.IdleState };

        _phoneEvent.PointerDown += () => { _isClick = true; };
        _phoneEvent.PointerUp += () => { _isClick = false; };
    }

    public override void EnterState()
    {
        _onDone = false;
        _character.PlayAnimByName(GetRandAnim(), false, (TrackEntry track) =>
        {
            _onDone = true;
        });
    }

    public override string Execute(float dt)
    {
        if (!_onDone) return StateName;

        return StateMachine.IdleState;
    }

    public override void ExitState()
    {

    }

    public override bool IsSuitable()
    {
        return _isClick;
    }

    string GetRandAnim()
    {
        if (_animList.Length == 1) return _animList[0];
        int randIndex = UnityEngine.Random.Range(0, _animList.Length);
        while (randIndex == _lastIndex) randIndex = UnityEngine.Random.Range(0, _animList.Length);
        _lastIndex = randIndex;
        return _animList[randIndex];
    }
}
