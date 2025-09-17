using System;
using UnityEngine;

namespace Characters.Weapons.Core
{
    public class AnimationEventHandler : MonoBehaviour
    {
        public event Action OnAnimationFinished;
        public event Action OnStartMovement;
        public event Action OnStopMovement;
        public event Action OnAttackAction;
        public event Action OnMinHoldPassed;
        public event Action OnReleaseCharge;
        
        public void AnimationFinishedTrigger()
        {
            OnAnimationFinished?.Invoke();
        }

        private void AnimationStartMovementTrigger()
        {
            OnStartMovement?.Invoke();
        }
        
        private void AnimationStopMovementTrigger()
        {
            OnStopMovement?.Invoke();
        }

        private void AnimationAttackActionTrigger()
        {
            OnAttackAction?.Invoke();
        }

        private void AnimationReleaseChargeTrigger()
        {
            OnReleaseCharge?.Invoke();
        }

        private void AnimationMinHoldPassedTrigger()
        {
            OnMinHoldPassed?.Invoke();
        }
    }
}