using UnityEngine;

public abstract class BaseState : MonoBehaviour
{
    [SerializeField] protected string _stateName;
    [SerializeField] protected string[] _nextStates;
    public string StateName => _stateName;
    public string[] NextStates => _nextStates;

    protected CharacterCtrl _character;
    protected StateMachine _stateMachine;
    protected virtual void Awake()
    {
        _stateMachine = GetComponent<StateMachine>();
        _character = GetComponent<CharacterCtrl>();
    }

    public abstract void EnterState();

    public abstract string Execute(float dt);

    public abstract void ExitState();

    public abstract bool IsSuitable();
}
