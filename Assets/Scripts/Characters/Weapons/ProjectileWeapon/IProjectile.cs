using Characters.Weapons.Components.ComponentData.AttackData;
using Characters.Weapons.Core;
using Characters.Weapons.Data;
using Characters.Weapons.ProjectileWeapon.Data;
using UnityEngine;

namespace Characters.Weapons.ProjectileWeapon
{
    /// <summary>
    /// Represents a projectile weapon's behavior, defining its launch, pickup, and state properties.
    /// </summary>
    public interface IProjectile
    {
        /// <summary>
        /// Launches the projectile with the specified configuration and parameters.
        /// </summary>
        /// <param name="data">The projectile-specific data required for configuration and behavior.</param>
        /// <param name="owner_weapon_base">The weapon that serves as the owner of this projectile.</param>
        /// <param name="ammoType">The type of ammunition associated with the projectile.</param>
        /// <param name="effectPayload">The associated effect payload data, if applicable.</param>
        /// <param name="initialBonusSpeed">An additional speed modifier to be applied to the projectile's initial velocity.</param>
        /// <param name="facing_direction">The direction the projectile will face and travel in, represented as an integer.</param>
        /// <param name="originalPrefab">The original prefab instance that represents the projectile.</param>
        void Launch(ProjectileComponentData data, WeaponBase owner_weapon_base, AmmoType_SO ammoType,
            EffectPayload_SO effectPayload,
            float initialBonusSpeed, int facing_direction,
            GameObject originalPrefab);

        /// <summary>
        /// Handles the behavior of the projectile when it is picked up, typically involving removing it from the scene
        /// or updating its state to indicate it has been collected.
        /// </summary>
        void OnPickup();

        /// <summary>
        /// Gets a value indicating whether the projectile is eligible to be picked up by the owning player.
        /// </summary>
        /// <remarks>
        /// A projectile can be picked up if the following conditions are met:
        /// - The projectile is configured to be retrievable as specified in its component data.
        /// - The projectile state is set to "stuck" (not in flight).
        /// - A minimum amount of time has elapsed since its launch, exceeding the pickup delay threshold.
        /// </remarks>
        bool CanBePickedUp { get; }

        /// <summary>
        /// Gets the GameObject that owns or initiated the projectile.
        /// </summary>
        /// <remarks>
        /// The owner typically represents the originating source of the projectile, such as a specific weapon or player character.
        /// This property is primarily used to identify `IProjectile` instances owned by a specific entity, often for interaction logic
        /// like determining eligibility for retrieval or applying effects to avoid friendly fire.
        /// </remarks>
        GameObject Owner { get; }

        /// <summary>
        /// Gets the type of ammunition associated with the projectile.
        /// </summary>
        /// <remarks>
        /// The ammunition type determines the nature and behavior of the projectile, including its specific attributes
        /// such as display name, icon, and associated reload audio. This property is primarily used by systems
        /// like pickup controllers and ammo management to identify and manage projectiles of different types.
        /// </remarks>
        public AmmoType_SO AmmoType { get; }

        /// <summary>
        /// Gets the amount of ammunition that is returned to the player when the projectile is picked up.
        /// </summary>
        /// <remarks>
        /// This property retrieves the defined value from the projectile's configuration data, which is used to determine
        /// how much ammo the player regains upon retrieving the projectile. The value is configured in the projectile's
        /// component data and typically represents a positive integer.
        /// </remarks>
        public int AmmoToReload { get; }
    }
}
