using UnityEngine;

public class GoToPosPlatform : MonoBehaviour
{
    private IDamage _triggerPlayer;

    public void OnTriggerEnter(Collider other)
    {
        _triggerPlayer = other.gameObject.GetComponent<IDamage>();

        if (_triggerPlayer != null)
        {
           other.gameObject.transform.SetParent(this.gameObject.transform, true);
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (_triggerPlayer != null) 
        {
            other.gameObject.transform.SetParent(null, true);
        }
    }
}