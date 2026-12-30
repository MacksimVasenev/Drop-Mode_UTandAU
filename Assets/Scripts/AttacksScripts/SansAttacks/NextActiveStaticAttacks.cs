using UnityEngine;

public class NextActiveStaticAttacks : MonoBehaviour
{
    public GameObject _Cube1;
    public GameObject _Cube2;
    public GameObject StaticAttacks;
    public SansMap _MapSans;
    public bool _coordianate0;
    private IDamage _triggerNext;

    public void OnTriggerEnter(Collider other)
    {
        _triggerNext = other.gameObject.GetComponent<IDamage>();

        if (_triggerNext != null)
        {
            if (_coordianate0)
            {
                other.gameObject.transform.position = new Vector3(0f, 0f, other.gameObject.transform.position.z);
            }

            if (_Cube1 != null)
            {
                _Cube1.transform.position = new Vector3(10f, _Cube1.transform.position.y, 0.0f);
            }

            if (_Cube2 != null)
            {
                _Cube2.transform.position = new Vector3(-10f, _Cube2.transform.position.y, 0.0f);
            }

            if (StaticAttacks != null && StaticAttacks.activeSelf == false)
            {
                StaticAttacks.SetActive(true);
            }

            if (_MapSans != null)
            {
                _MapSans._GoMap = true;
            }

            if (this.gameObject.activeSelf)
            {
                this.gameObject.SetActive(false);
            }
        }
    }
}