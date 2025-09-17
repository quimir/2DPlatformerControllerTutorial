using System;
using UnityEngine;

namespace Scenes
{
    public class BackgroundMap : MonoBehaviour
    {
        [Header("无限地图")] public GameObject main_camera_;
        [Tooltip("地图宽度")]public float map_width_;
        [Tooltip("地图重复次数")]public int map_numbers_;

        [Tooltip("总地图宽度")] public float total_width_;

        private void Start()
        {
            if (!main_camera_)
            {
                main_camera_=GameObject.FindGameObjectWithTag("MainCamera");
            }
            map_width_=GetComponent<SpriteRenderer>().sprite.bounds.size.x;
            total_width_ = map_width_ * map_numbers_;
        }

        private void Update()
        {
            Vector3 temp_position = transform.position;

            if (main_camera_.transform.position.x>transform.position.x+total_width_/2)
            {
                temp_position.x+=total_width_;// 将地图向右平移一个完整的地图宽度
                transform.position=temp_position;// 更新位置
            }
            else if (main_camera_.transform.position.x<transform.position.x-total_width_/2)
            {
                temp_position.x -= total_width_;// 将地图向左平移一个完整的地图宽度
                transform.position = temp_position;
            }
        }
    }
}
