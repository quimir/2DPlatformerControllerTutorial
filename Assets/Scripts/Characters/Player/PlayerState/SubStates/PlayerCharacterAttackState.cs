using Characters.BaseStateMachine;
using Characters.Core.CoreComponent;
using Characters.Player.PlayerFiniteStateMachine;
using Characters.Player.PlayerState.SupperStates;
using Characters.Weapons;
using Characters.Weapons.Core;
using ExTools;
using ScriptableObjects.PlayerData;
using UnityEngine;

namespace Characters.Player.PlayerState.SubStates
{
    public class PlayerCharacterAttackState : PlayerCharacterAbilityState
    {
        private CharacterMovement character_movement_;

        private WeaponBase weapon_;

        private CombatInputs weapon_index_;

        public PlayerCharacterAttackState(PlayerFiniteStateMachine.Player player, PlayerData_SO player_data,
            WeaponBase weapon,CombatInputs input) : base(
            player,
            player_data)
        {
            weapon_ = weapon;
            weapon_index_ = input;
            weapon_.OnExit.AddListener(ExitHandler);
            weapon_.OnEnterFailed.AddListener(ExitHandler);
        }

        protected override void OnAwake()
        {
            base.OnAwake();
            character_movement_ = core_.GetCharacterComponent<CharacterMovement>();
        }

        protected override void OnEnter()
        {
            base.OnEnter();
            root_animator_.SetBool("Attack".ToAnimatorHash(), true);
            weapon_.Enter();
        }

        protected override void OnExit()
        {
            base.OnExit();
            root_animator_.SetBool("Attack".ToAnimatorHash(), false);
        }

        protected override CharacterBaseState OnUpdate()
        {

            var base_data=base.OnUpdate();

            if (base_data!=null)
            {
                return base_data;
            }

            if (weapon_ is PlayerWeapon playerWeapon)
            {
                playerWeapon.CurrentInput = player_.PlayerInputHandler.AttackInputs[weapon_index_];
            }

            return null;
        }

        private void ExitHandler()
        {
            OnAnimationFinishTrigger();
            is_ability_done_ = true;
        }
    }
}