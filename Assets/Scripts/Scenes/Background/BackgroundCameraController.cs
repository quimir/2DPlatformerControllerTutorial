using UnityEngine;

namespace Scenes.Background
{
    public class BackgroundCameraController : MonoBehaviour
    {
        public Transform target_;
        public Transform far_background_,middle_background_,near_background_;
        private Vector2 last_position_;

        private void Start()
        {
            last_position_ = transform.position;
            
            far_background_=GameObject.FindGameObjectWithTag("FarBackground").transform;
            middle_background_=GameObject.FindGameObjectWithTag("MiddleBackGround").transform;
            near_background_=GameObject.FindGameObjectWithTag("NearBackground").transform;
        }

        private void Update()
        {
            transform.position=new Vector3(target_.position.x,transform.position.y,transform.position.z);
            
            Vector2 amount_to_move=new Vector2(transform.position.x-last_position_.x,transform.position.y-last_position_.y);

            far_background_.position += new Vector3(amount_to_move.x, amount_to_move.y, 0);
            middle_background_.position+=new Vector3(amount_to_move.x*0.5f,amount_to_move.y*0.5f,0);

            if (near_background_)
            {
                near_background_.position+=new Vector3(amount_to_move.x*0.25f,amount_to_move.y*0.25f,0);
            }

            last_position_ = transform.position;
        }
    }
}
