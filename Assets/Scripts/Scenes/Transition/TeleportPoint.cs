using Scenes.InteractiveObject;
using UI;
using UnityEngine;

namespace Scenes.Transition
{
    public class TeleportPoint : MonoBehaviour,IInteractable
    {
        public Vector3 PositionToGo;
        public bool IsInteractive => true;
        public void TriggerAction()
        {
            throw new System.NotImplementedException();
        }
    }
}
