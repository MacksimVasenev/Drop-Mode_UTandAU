using UnityEngine;

public class FakeRed : MonoBehaviour
{
    public PlayerScript _PlayerScr;
    public GoFinalAttack _FinalAttacks;
    private IDamage triggerFake;

    public void OnTriggerEnter(Collider other)
    {
        triggerFake = other.gameObject.GetComponent<IDamage>();

        if (triggerFake != null)
        {
            if (_PlayerScr != null)
            {
                _PlayerScr.blueLeft = false;
            }

            if (_FinalAttacks != null)
            {
                _FinalAttacks.goFinal = true;
            }
        }
    }
}