using System;
using UnityEngine;

namespace TT
{
    public class StateCtrl : ActionNode
    {
        #region Events
        public event Action onEnter;
        public event Action onExecute;
        public event Action onExit;
        public event Action onCheck;
        #endregion

        [field: SerializeField] public virtual State Info { protected set; get; }

        protected StateMachine _stateMachine;

        protected virtual void Awake()
        {
            _stateMachine = GetComponent<StateMachine>();
        }

        public virtual void Enter()
        {
            onEnter?.Invoke();
            this.Action();
        }

        public virtual int Execute(float deltaTime)
        {
            onExecute?.Invoke();
            // Check Break States
            int breakState = CheckSuitableState(Info.StateHash.BreakStates);
            if (breakState != Info.StateHash.State) return breakState;

            this.UpdateActions(deltaTime);
            this.ExecuteState();

            // Return if in acting
            if (this.IsActing()) return Info.StateHash.State;

            // Next state or keep current state
            return CheckSuitableState(Info.StateHash.NextStates);
        }

        public virtual void Exit()
        {
            onExit?.Invoke();
        }

        protected virtual void ExecuteState()
        {

        }

        protected int CheckSuitableState(int[] state)
        {
            for (int i = 0; i < state.Length; i++)
            {
                int stateHash = state[i];
                StateCtrl nextState = _stateMachine.GetState(stateHash);
                if (nextState != null && nextState.IsSuitable())
                    return stateHash;
            }

            return Info.StateHash.State;
        }

        public override bool IsSuitable()
        {
            //Events.Notify(StateEventType.OnCheck, this);
            onCheck?.Invoke();
            return base.IsSuitable();
        }
    }
}
