using UnityEngine;

public class StopFinalAttack : MonoBehaviour
{
    public GameObject FinalBonesAttack;
    public GoFinalAttack _FinalAttack;
    private IDamage _theTriggerStop;

    public void OnTriggerEnter(Collider other)
    {
        _theTriggerStop = other.gameObject.GetComponent<IDamage>();

        if (_theTriggerStop != null)
        {
            _FinalAttack.stopFinal = true;
        }

        if (FinalBonesAttack != null)
        {
            FinalBonesAttack.SetActive(false);
        }
    }
}