using ScriptableObjects.PlayerData;
using UnityEngine;

namespace Characters.Enemies.StateMachine
{
    public class Entity : MonoBehaviour
    {
        [SerializeField] private EntityData_SO entity_data_;
    }
}
