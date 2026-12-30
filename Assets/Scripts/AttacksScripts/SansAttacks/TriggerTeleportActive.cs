using UnityEngine;

public class TriggerTeleportActive : MonoBehaviour
{
    public ActiveTeleportImage _ActiveImage;
    private IDamage _triggerActive;

    public void OnTriggerEnter(Collider other)
    {
        _triggerActive = other.gameObject.GetComponent<IDamage>();

        if (_triggerActive != null)
        {
            if (_ActiveImage != null)
            {
                _ActiveImage._isActive = true;
            }
        }
    }
}