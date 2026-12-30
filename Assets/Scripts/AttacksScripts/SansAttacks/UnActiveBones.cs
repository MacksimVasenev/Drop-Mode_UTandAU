using UnityEngine;

public class UnActiveBones : MonoBehaviour
{
    public GameObject BonesAttackI;
    public GameObject BonesAttackII;
    private IDamage triggerForPlayer;

    public void OnTriggerEnter(Collider other)
    {
        triggerForPlayer = other.gameObject.GetComponent<IDamage>();

        if (triggerForPlayer != null)
        {
            if (BonesAttackI != null && BonesAttackII != null)
            {
                BonesAttackI.SetActive(false);
                BonesAttackII.SetActive(false);
            }

            this.gameObject.SetActive(false);
        }
    }
}