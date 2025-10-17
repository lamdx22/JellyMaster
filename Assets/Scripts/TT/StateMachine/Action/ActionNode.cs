using System.Collections.Generic;
using System.Linq;
using TT;
using UnityEngine;

public class ActionNode : MonoBehaviour
{
    protected LinkedList<ICondition> _conditions = new LinkedList<ICondition>();
    protected LinkedList<IAction> _actions = new LinkedList<IAction>();

    protected int _countAction = 0;

    public virtual void AddCondition(ICondition condition) => _conditions.AddLast(condition);
    public virtual void RemoveCondition(ICondition condition) => _conditions.Remove(condition);
    public virtual void ResetConditions() { foreach(ICondition condition in _conditions) condition.ResetCondition(); }
    public virtual bool IsSuitable() => !_conditions.Any(condition => !condition.IsSuitable);

    public virtual void AddAction(IAction handle) => _actions.AddLast(handle);
    public virtual void RemoveHandle(IAction handle) => _actions.Remove(handle);
    protected virtual void ClearActions()
    {
        _countAction = 0;
        foreach (IAction action in _actions) action.ResetAction();
    }

    public virtual void UpdateActions(float time)
    {
        foreach(IAction action in _actions) action.UpdateAction(time);
    }

    public virtual void Action()
    {
        _countAction = _actions.Count;
        foreach (IAction handle in _actions) handle.Action(OnActionComplete);
        this.ResetConditions();
    }

    protected virtual void OnActionComplete()
    {
        _countAction -= 1;
        if (_countAction > 0) return;
        ClearActions();
    }

    public virtual bool IsActing() => _countAction > 0;
}