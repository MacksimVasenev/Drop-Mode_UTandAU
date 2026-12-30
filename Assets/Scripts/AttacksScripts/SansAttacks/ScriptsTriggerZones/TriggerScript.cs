using UnityEngine;

namespace ScriptsTriggers
{
    public class TriggerScript : MonoBehaviour
    {
        public GameObject Player;
        public GameObject TriggerZone;
        public RedSoul _soulTheRed;
        protected PlayerScript PlayerCS;
        protected IDamage triggerBlue;

        protected void Start()
        {
            PlayerCS = Player.GetComponent<PlayerScript>();
        }

        protected virtual void OnTriggerEnter(Collider other)
        {
            triggerBlue = other.gameObject.GetComponent<IDamage>();

            if (triggerBlue != null)
            {
                this.gameObject.SetActive(false);
            }
        }

        protected void MethodActiveTriggerZone()
        {
            if (triggerBlue != null)
            {
                if (TriggerZone != null)
                {
                    TriggerZone.SetActive(true);
                }
            }
        }

        protected void MethodTriggers(ref bool blueI, ref bool blueII, ref bool blueIII, ref bool _blue, bool _isBlue, GameObject playerCollor)
        {
            if (triggerBlue != null)
            {
                if (Player != null)
                {
                    if (PlayerCS != null)
                    {
                        if (_soulTheRed != null)
                        {
                            _soulTheRed.RedMethod(ref blueI, ref blueII, ref blueIII);
                        }

                        _blue = _isBlue;
                        
                        if (playerCollor.GetComponent<Renderer>().material.color != Color.blue)
                        {
                            playerCollor.GetComponent<Renderer>().material.color = Color.blue;
                        }
                    }
                }
            }
        }
    }
}