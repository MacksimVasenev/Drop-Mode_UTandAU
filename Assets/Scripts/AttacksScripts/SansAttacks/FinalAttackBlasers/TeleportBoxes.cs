using UnityEngine;

public class TeleportBoxes : MonoBehaviour
{
    public GameObject[] Cubs;
    private IDamage triggerActiveTeleportCubs;

    public void OnTriggerEnter(Collider other)
    {
        triggerActiveTeleportCubs = other.gameObject.GetComponent<IDamage>();

        if (triggerActiveTeleportCubs != null)
        {
            MetodTeleportCubs(Cubs[0], 18f, Cubs[0].transform.position.y, 0f);
            MetodTeleportCubs(Cubs[1], -18f, Cubs[1].transform.position.y, 0f);
            MetodTeleportCubs(Cubs[2], 0f, Cubs[2].transform.position.y, 18f);
            MetodTeleportCubs(Cubs[3], 0f, Cubs[3].transform.position.y, -18f);
        }
    }

    private void MetodTeleportCubs(GameObject _cube, float _x, float _y, float _z)
    {
        if (_cube != null)
        {
            _cube.transform.position = new Vector3(_x, _y, _z);
        }
    }
}