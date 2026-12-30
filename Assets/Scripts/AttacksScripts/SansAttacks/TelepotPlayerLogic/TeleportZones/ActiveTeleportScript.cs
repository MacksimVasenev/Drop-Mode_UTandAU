using UnityEngine;

public class ActiveTeleportScript : MonoBehaviour
{
    public ActiveTeleportImage TeleportActive;
    private IDamage triggerActive;

    public void OnTriggerEnter(Collider other)
    {
        triggerActive = other.gameObject.GetComponent<IDamage>();

        if (triggerActive != null)
        {
            if (TeleportActive != null)
            {
                TeleportActive._isActive = true;
            }
        }
    }
}