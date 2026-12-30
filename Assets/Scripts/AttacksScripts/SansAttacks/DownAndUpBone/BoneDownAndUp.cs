using UnityEngine;

namespace AtackBoneDownAndUp
{
    public class BoneDownAndUp : MonoBehaviour
    {
        public bool _isGo;
        protected float speedBone;

        protected void Start()
        {
            _isGo = false;
            speedBone = 0f;
        }

        protected virtual void Update()
        {
            if (_isGo)
            {
                speedBone = 12.5f;
                _isGo = false;
            }
        }

        protected void MethodPhisics(GameObject _object, Vector3 _vector3)
        {
            _object.transform.Translate(_vector3 * speedBone * Time.fixedDeltaTime);
        }
    }
}