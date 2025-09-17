using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UI
{
    public class InitButton : MonoBehaviour
    {
        private GameObject last_selected_;

        private void Start()
        {
            last_selected_ = new GameObject();
        }

        private void Update()
        {
            if (!EventSystem.current.currentSelectedGameObject)
            {
                EventSystem.current.SetSelectedGameObject(last_selected_);
            }
            else
            {
                last_selected_=EventSystem.current.currentSelectedGameObject;
            }
        }
    }
}
