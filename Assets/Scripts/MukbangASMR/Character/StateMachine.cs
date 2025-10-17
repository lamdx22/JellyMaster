using System.Collections.Generic;
using TT;
using UnityEngine;

public class StateMachine : MonoBehaviour
{
    #region Define State Name
    public const string IdleState = "idle";
    public const string EatingState = "eating";
    public const string BeforeEatState = "before-eat";
    public const string Hungry1 = "hungry1";
    public const string Hungry = "hungry";
    public const string AfterEatState = "after-eat";
    public const string SelfieState = "selfie";
    public const string StunState = "stun";
    #endregion
    [SerializeField] float _distanceBeforeEat, _distanceEating;

    [SerializeField] protected string _currentState;
    protected Dictionary<string, BaseState> _states = new Dictionary<string, BaseState>();

    public bool IsSelectItem { get; private set; }
    public ItemMukbang MukbangItem { get; set; }
    public float DistanceBeforeEat => _distanceBeforeEat;
    public float DistanceEating => _distanceEating;

    CharacterCtrl _character;

    protected virtual void Awake()
    {
        _character = GetComponent<CharacterCtrl>();
    }

    protected virtual void Start()
    {
        var states = GetComponentsInChildren<BaseState>();

        foreach (var state in states)
        {
            _states.Add(state.StateName, state);
        }

        _currentState = IdleState;
        _states[_currentState].EnterState();
    }

    protected virtual void OnEnable()
    {
        Observer.Instance.AddObserver(ObserverTopic.OnSelectItem, OnSelectItem);
        Observer.Instance.AddObserver(ObserverTopic.OnDropItem, OnDropItem);

        if (_states.ContainsKey(IdleState))
        {
            _currentState = IdleState;
            _states[_currentState].EnterState();
        }
    }

    protected virtual void OnDisable()
    {
        Observer.Instance.RemoveObserver(ObserverTopic.OnSelectItem, OnSelectItem);
        Observer.Instance.RemoveObserver(ObserverTopic.OnDropItem, OnDropItem);
    }

    protected virtual void Update()
    {
        string nextState = _states[_currentState].Execute(Time.deltaTime);
        if (nextState.Equals(_currentState)) return;
        Debug.Log("next to: " + nextState);
        _states[_currentState].ExitState();
        _currentState = nextState;
        _states[_currentState].EnterState();
    }

    public BaseState GetState(string stateName)
    {
        if (_states.ContainsKey(stateName)) return _states[stateName];
        return null;
    }

    public float Distance()
    {
        return Vector2.Distance(MukbangItem.Tool.transform.position, _character.mPoint.transform.position);
    }

    void OnSelectItem(object data)
    {
        MukbangItem = (ItemMukbang)data;
        IsSelectItem = true;
    }

    void OnDropItem(object data)
    {
        IsSelectItem = false;
    }
}
