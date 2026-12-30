using UnityEngine;

public class CoordinatePlayer : MonoBehaviour
{
    private IDamage triggerCoorsinate;

    public void OnTriggerEnter(Collider other)
    {
        triggerCoorsinate = other.gameObject.GetComponent<IDamage>();

        if (triggerCoorsinate != null)
        {
            other.gameObject.transform.position = new Vector3(0f, 0f, 0f);
        }
    }
}