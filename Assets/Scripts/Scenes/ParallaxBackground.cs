using System;
using UnityEngine;

namespace Scenes
{
    public class ParallaxBackground : MonoBehaviour
    {
        private GameObject camera_;

        [SerializeField] private float parallax_effect_;

        private float x_position_;
        private float length;

        private void Start()
        {
            camera_=GameObject.FindGameObjectWithTag("MainCamera");
            
            length=GetComponent<SpriteRenderer>().bounds.size.x;
            x_position_=transform.position.x;
        }

        private void Update()
        {
            float distance_moved = camera_.transform.position.x * (1 - parallax_effect_);
            float distance_to_move=camera_.transform.position.x*parallax_effect_;
            transform.position=new Vector3(x_position_+distance_to_move,transform.position.y);

            if (distance_moved>x_position_+length)
            {
                x_position_ = x_position_ + length;
            }
            else if (distance_moved<x_position_-length)
            {
                x_position_ = x_position_ - length;
            }
        }
    }
}
