using UnityEngine;

namespace ZonesNext
{
    public class NextZonesAttack : MonoBehaviour
    {
        public GameObject Player;
        public ActiveTeleportImage ActiveTeleportPng;
        public GoTriggers ActiveAttackZones;
        private IDamage triggerNext;

        public void OnTriggerEnter(Collider other)
        {
            triggerNext = other.gameObject.GetComponent<IDamage>();

            if (triggerNext != null)
            {
                if (ActiveTeleportPng != null)
                {
                    ActiveTeleportPng._isActive = true;
                }

                if (Player != null)
                {
                    Player.transform.position = new Vector3(0f, 0f, 0f);
                }

                if (ActiveAttackZones != null)
                {
                    ActiveAttackZones._isGoTriggers = true;
                }
            }
        }
    }
}