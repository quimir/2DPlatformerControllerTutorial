using System;
using System.Collections.Generic;
using Characters.Core;
using UnityEngine;

namespace Characters.BaseStateMachine
{
    public abstract class CharacterStateManagerBase : MonoBehaviour
    {
        protected CharacterBaseStateMachine StateMachine { get; set; }

        protected readonly Dictionary<Type, CharacterBaseState> states_ = new Dictionary<Type, CharacterBaseState>();

        protected CharacterCore character_core_;

        private void Awake()
        {
            character_core_ = GetComponentInChildren<CharacterCore>();
            if (character_core_==null)
            {
                Debug.LogError($"[{GetType().Name}] 未找到 CharacterCore 组件！");
                return;
            }
            OnAwake();
        }

        private void Start()
        {
            StateMachine = new CharacterBaseStateMachine();
            CreateStates();
            StateMachine.Initialize(GetInitialState());

            OnStart();
        }

        protected virtual void OnStart()
        {
        }

        protected virtual void OnAwake()
        {}

        private void Update()
        {
            StateMachine.LogicUpdate();
            OnUpdate();
        }
        
        protected virtual void OnUpdate()
        {}

        private void FixedUpdate()
        {
            StateMachine.PhysicsUpdate();
            OnFixedUpdate();
        }

        protected virtual void OnFixedUpdate()
        {
        }

        private void LateUpdate()
        {
            StateMachine.TransitionStateIfRequested();
            OnLateUpdate();
        }

        protected virtual void OnLateUpdate()
        {
        }

        protected abstract CharacterBaseState GetInitialState();

        protected abstract void CreateStates();

        public T GetState<T>() where T : CharacterBaseState
        {
            states_.TryGetValue(typeof(T), out var state);
            return state as T;
        }
        
        protected void AddState(CharacterBaseState state)
        {
            states_.Add(state.GetType(), state);
        }
    }
}
