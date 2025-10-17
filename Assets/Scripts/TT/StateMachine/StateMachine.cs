using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TT
{
    public class StateMachine : MonoBehaviour
    {
        #region Events
        public event Action<StateCtrl> onChangeState;
        #endregion
        Dictionary<int, StateCtrl> _states = new Dictionary<int, StateCtrl>();

        public string CurrentStateName;
        [field: SerializeField] public int CurrentState { protected set; get; }
        public StateCtrl[] States => _states.Values.ToArray();

        protected virtual void Awake()
        {
        }

        protected virtual void Start()
        {
            var states = GetComponents<StateCtrl>().ToList();
            CurrentState = states[0].Info.StateHash.State;
            states.ForEach(state =>
            {
                _states.Add(state.Info.StateHash.State, state);
            });
            _states[CurrentState].Enter();
            CurrentStateName = _states[CurrentState].Info.StateName;
        }

        protected virtual void Update()
        {
            int state = _states[CurrentState].Execute(Time.deltaTime);
            if (state.Equals(CurrentState)) return;
            onChangeState?.Invoke(_states[state]);
            _states[CurrentState].Exit();
            CurrentState = state;
            CurrentStateName = _states[CurrentState].Info.StateName;
            _states[CurrentState].Enter();
        }

        public StateCtrl GetState(int stateHash)
        {
            if (!_states.ContainsKey(stateHash))
            {
                return null;
            }
            return _states[stateHash];
        }

        public StateCtrl GetStateByName(string stateName)
        {
            foreach (var state in _states)
            {
                if (state.Value.Info.StateName.Equals(stateName))
                {
                    return state.Value;
                }
            }
            return null;
        }
    }
}
