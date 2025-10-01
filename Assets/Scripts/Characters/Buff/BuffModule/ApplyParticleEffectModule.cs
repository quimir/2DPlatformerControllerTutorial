using Characters.Buff.BuffData;
using Characters.Buff.EffectData;
using Characters.Core.CoreComponent;
using Manager;
using UnityEngine;
using UnityTimer;

namespace Characters.Buff.BuffModule
{
    [CreateAssetMenu(fileName = "New Apply Particle Effect Module", menuName = "Characters/BuffModules/ApplyParticleEffect")]
    public class ApplyParticleEffectModule :BuffBaseModule
    {
        [Tooltip("要生成的例子特效Prefab")]
        public GameObject ParticlePrefab;

        [Tooltip("特效是否为持续性效果 (如光环)。如果是，它将被 CharacterEffectHandler 管理，并在Buff移除时被清理。")]
        public bool IsContinuousEffect = false;
    
        [Tooltip("2D游戏中用于挂载特效的子Transform的名称。如果留空，则生成在角色根位置。")]
        public string MountPointName = "";

        public override void Apply(BuffInfo buff_info, EffectContext damage_info = null)
        {
            if (!ParticlePrefab || !buff_info.Target)
            {
                return;
            }

            Transform parent_transform = buff_info.Target.transform;
            if (!string.IsNullOrEmpty(MountPointName))
            {
                Transform mount_point = parent_transform.Find(MountPointName);
                if (mount_point)
                {
                    parent_transform = mount_point;
                }
                else
                {
                    Debug.LogWarning($"在 {buff_info.Target.name} 上未找到挂载点: {MountPointName}。特效将生成在根位置。");
                }
            }

            if (IsContinuousEffect)
            {
                if (buff_info.Target.TryGetCharacterComponent<CharacterEffectHandler>(out var effect_handler))
                {
                    var gameObject =
                        effect_handler.RequestContinuousEffect(buff_info.BuffData.Id, ParticlePrefab, parent_transform);

                    if (!gameObject)
                    {
                        Debug.LogWarning("生成错误");
                    }
                }
                else
                {
                    Debug.LogError($"目标 {buff_info.Target.name} 缺少 CharacterEffectHandler 组件，无法管理持续性特效！");
                }
            }

            else
            {
                var game_object=GameObjectInstanceManager.Instance.CreateGameObjectInstance(ParticlePrefab, parent_transform.position,
                    parent_transform.rotation, parent_transform);

                Timer.Register(0.2f, () =>
                {
                    GameObjectInstanceManager.Instance.ReturnGameObjectInstance(ParticlePrefab, game_object);
                });
            }
        }
    }
}
