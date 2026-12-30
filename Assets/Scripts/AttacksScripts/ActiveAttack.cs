using UnityEngine;

public class ActiveAttack : MonoBehaviour
{
    private IDamage _playerDamage;
    public GameObject _attacks;

    public void OnTriggerEnter(Collider other)
    {
        _playerDamage = other.gameObject.GetComponent<IDamage>();

        if (_playerDamage != null)
        {
            if (_attacks != null && _attacks.activeSelf == false)
            {
                _attacks.SetActive(true);
            }
        }
    }
}