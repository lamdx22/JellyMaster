using System.Collections.Generic;
using TT;
using UnityEngine;

public class PayMachineState : MonoBehaviour
{
    public const string Idle = "idle";
    public const string WaitScan = "wait-scan";
    public const string Scan = "scan";
    public const string Done = "done";
    [SerializeField] float _distanceScan = 100f;

    [SerializeField] protected string _currentState;
    [SerializeField] PayMachineCtrl _payMachine;
    [SerializeField] GameObject _handObj;
    protected Dictionary<string, BaseState> _states = new Dictionary<string, BaseState>();

    public ScanItem SelectItem;

    public float DistanceScan => _distanceScan;
    public string CurrentState => _currentState;

    protected virtual void Start()
    {
        var states = GetComponentsInChildren<BaseState>();

        foreach (var state in states)
        {
            _states.Add(state.StateName, state);
        }
        _currentState = Idle;
        _states[_currentState].EnterState();
    }

    protected virtual void OnEnable()
    {
        if (_states.ContainsKey(Idle))
        {
            _currentState = Idle;
            _states[_currentState].EnterState();
        }
        Observer.Instance.AddObserver(ObserverTopic.OnSelectItem, OnSelectItem);
        Observer.Instance.AddObserver(ObserverTopic.OnDropItem, OnDropItem);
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

        _states[_currentState].ExitState();
        _currentState = nextState;
        _states[_currentState].EnterState();
    }

    public float GetDistance()
    {
        if (SelectItem == null) return 0f;
        return Vector3.Distance(_payMachine.Scan.transform.position, SelectItem.transform.position);
    }

    public BaseState GetState(string stateName)
    {
        if (_states.ContainsKey(stateName)) return _states[stateName];
        return null;
    }

    void OnSelectItem(object data)
    {
        if (_handObj.activeSelf) _handObj.SetActive(false);
        SelectItem = data as ScanItem;
    }

    void OnDropItem(object data)
    {
        SelectItem = null;
    }
}
