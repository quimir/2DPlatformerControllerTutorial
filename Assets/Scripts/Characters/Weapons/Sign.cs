using System;
using UnityEngine;

namespace Characters.Weapons
{
    public class Sign : MonoBehaviour
    {
        public GameObject player_;
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(player_.tag))
            {
                Debug.Log("进入UI范围");
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag(player_.tag))
            {
                Debug.Log("离开UI范围");
            }
        }
    }
}
