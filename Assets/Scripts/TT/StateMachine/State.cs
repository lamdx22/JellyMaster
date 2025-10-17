using UnityEngine;

[System.Serializable]
public class State
{
    public string StateName;
    public string[] BreakStates;
    public string[] NextStates;
    private StateHash _stateHash;
    public StateHash StateHash
    {
        get
        {
            if (_stateHash == null)
            {
                _stateHash = new StateHash(this);
            }
            return _stateHash;
        }
    }
}

public class StateHash
{
    public int State;
    public int[] BreakStates;
    public int[] NextStates;

    public StateHash(State stateInfo)
    {
        State = Animator.StringToHash(stateInfo.StateName);
        BreakStates = new int[stateInfo.BreakStates.Length];
        for (int i = 0; i < BreakStates.Length; ++i)
        {
            BreakStates[i] = Animator.StringToHash(stateInfo.BreakStates[i]);
        }

        NextStates = new int[stateInfo.NextStates.Length];
        for (int i = 0; i < NextStates.Length; ++i)
        {
            NextStates[i] = Animator.StringToHash(stateInfo.NextStates[i]);
        }
    }
}
