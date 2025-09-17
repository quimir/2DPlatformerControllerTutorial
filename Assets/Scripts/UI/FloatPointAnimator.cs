using UnityEngine;

namespace UI
{
    public class FloatPointAnimator : MonoBehaviour
    {
        public void OnAnimatorEnd()
        {
            Destroy(gameObject.transform.parent.gameObject);
        }
    }
}
