using UnityEngine;

public class BlueActive : MonoBehaviour
{
    protected IDamage _damagePlayer;
    protected PlayerScript _player;
    public GameObject _bone3;
    public GameObject _redActive;

    public void OnTriggerEnter(Collider other)
    {
        _damagePlayer = other.gameObject.GetComponent<IDamage>();
        _player = other.gameObject.GetComponent<PlayerScript>();

        if (_damagePlayer != null && _player != null)
        {
            if (_redActive == null)
            {
                _redActive = null;
                _player._isBlue = true;
                other.gameObject.GetComponent<Renderer>().material.color = Color.blue;

                if (_bone3.activeSelf == false && _bone3 != null)
                {
                    _bone3.SetActive(true);
                }
            }

            if (_redActive != null)
            {
                _player._isBlue = false;
                other.gameObject.GetComponent<Renderer>().material.color = Color.red;
            }
        }
    }
}