using UnityEngine;

public class ActiveBlasters : MonoBehaviour
{
    protected IDamage _triggerBlasters;
    public GameObject Blasters;
    public GameObject _StinaI;
    public GameObject _StinaII;
    public GoTriggers _triggerOne;
    public ActiveTeleportImage teleportImageActive;
    public bool _phase2;

    public void OnTriggerEnter(Collider other)
    {
        _triggerBlasters = other.gameObject.GetComponent<IDamage>();

        if (_triggerBlasters != null)
        {
            if (_phase2)
            {
                if (teleportImageActive != null)
                {
                    teleportImageActive._isActive = true;
                }

                other.gameObject.transform.position = new Vector3(0f, 0f, 0f);

                if (_StinaI != null && _StinaII != null)
                {
                    _StinaI.transform.position = new Vector3(10f, _StinaI.transform.position.y, 0f);
                    _StinaII.transform.position = new Vector3(-10f, _StinaII.transform.position.y, 0f);
                }

                if (Blasters != null)
                {
                    Blasters.SetActive(true);
                }

                if (_triggerOne != null)
                {
                    _triggerOne._isGoTriggers = true;
                }
            }

            else
            {
                if (Blasters != null)
                {
                    Blasters.SetActive(true);
                }

                if (_triggerOne != null)
                {
                    _triggerOne._isGoTriggers = true;
                }
            }
        }
    }
}