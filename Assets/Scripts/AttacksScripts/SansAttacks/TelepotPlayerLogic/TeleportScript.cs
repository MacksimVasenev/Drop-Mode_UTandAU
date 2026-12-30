using UnityEngine;

namespace TeleportLogic
{
    public class TeleportScript : MonoBehaviour
    {
        public GameObject Player;
        public GameObject PlayerCamera;
        protected IDamage triggerTeleport;

        protected void TeleportMethod(GameObject _other, GameObject _object, float _x, float _y, float _z)
        {
            triggerTeleport = _other.GetComponent<IDamage>();

            if (triggerTeleport != null)
            {
                if (_object != null)
                {
                    _object.transform.position = new Vector3(_x, _y, _z);
                }
            }
        }
    }
}