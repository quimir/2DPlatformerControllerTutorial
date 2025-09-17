using UnityEngine;

namespace Characters.Weapons.Components.AIPriority
{
    public class AIWeaponDecisionComponent : WeaponComponent<AIWeaponDecisionData>
    {
        public float CurrentCoolDown { get; private set; }

        /// <summary>
        /// Represents a unique identifier for the AI weapon decision component,
        /// ensuring distinct identification for each instance within the system.
        /// </summary>
        public string UniqueID { get; private set; }
        
        public AIWeaponDecisionData WeaponData { get; private set; }
        
        private WeaponChargeComponent charge_component_;
        private bool is_charging_;

        protected override void Awake()
        {
            base.Awake();
            
            UniqueID=System.Guid.NewGuid().ToString();
        }

        protected override void Start()
        {
            base.Start();
            WeaponData = weapon_data_;

            charge_component_ = weapon_manager_.GetWeaponComponent<WeaponChargeComponent>();
            if (charge_component_)
            {
                charge_component_.OnHoldStart += HandleStartCharging;
                charge_component_.OnHoldFinish += HandleFinishCharging;
            }
        }

        private void HandleFinishCharging()
        {
            is_charging_ = false;
        }

        private void HandleStartCharging()
        {
            is_charging_ = true;
        }

        public void UpdateCooldown(float delta_time)
        {
            if (CurrentCoolDown>0)
            {
                CurrentCoolDown -= delta_time;
            }
        }

        public void StartCooldown()
        {
            CurrentCoolDown = weapon_data_.Cooldown;
        }

        public int CalculateDynamicPriority(Transform attacker, Transform target)
        {
            if (weapon_data_==null || weapon_data_.PriorityData==null)
            {
                return -1;
            }

            var priority_config = weapon_data_.PriorityData;
            float final_priority = priority_config.BasePriority;
            
            // 应用连击加成
            int attack_index = weapon_.CurrentAttackCounter;
            if (priority_config.ComboPriorityBonus!=null && attack_index<priority_config.ComboPriorityBonus.Count)
            {
                final_priority += priority_config.ComboPriorityBonus[attack_index];
            }
            
            //  应用距离加成
            float distance = Vector2.Distance(attacker.position, target.position);
            float normalizedDistance = Mathf.Clamp01(distance / weapon_data_.RangeData.MaxRange);
            final_priority *= priority_config.DistancePriorityCurve.Evaluate(normalizedDistance);

            if (is_charging_ && priority_config!=null)
            {
                final_priority += priority_config.DecisionInertiaBonus;
            }

            return Mathf.RoundToInt(final_priority);
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            if (charge_component_)
            {
                charge_component_.OnHoldStart -= HandleStartCharging;
                charge_component_.OnHoldFinish -= HandleFinishCharging;
            }
        }
    }
}
