using UnityEngine;

namespace ActiveBoneAttacks
{
    public class TriggerActiveAttack : MonoBehaviour
    {
        public BoneDown DownAttack;
        public BoneUp UpAttack;
        private IDamage triggerActive;

        public void OnTriggerEnter(Collider other)
        {
            triggerActive = other.gameObject.GetComponent<IDamage>();

            if (triggerActive != null)
            {
                other.gameObject.transform.position = new Vector3(0f, 0f, 0f);

                if (DownAttack != null && UpAttack != null)
                {
                    DownAttack._isGo = true;
                    UpAttack._isGo = true;
                }
            }
        }
    }
}