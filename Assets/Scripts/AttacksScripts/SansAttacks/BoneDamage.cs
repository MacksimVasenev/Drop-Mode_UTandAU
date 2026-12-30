using UnityEngine;

public class BoneDamage : MonoBehaviour
{
    private IDamage _playerDamage;
    public PlayerScript _player;
    private GameObject _playerObj;
    private Vector3 _horizontaleVel;
    public bool _isBlue;

    public void Start()
    {
        _playerObj = GameObject.FindWithTag("Player");
        _player = _playerObj.GetComponent<PlayerScript>();
    }

    public void OnTriggerEnter(Collider other)
    {
        _playerDamage = other.gameObject.GetComponent<IDamage>();

        if (_player != null)
        {
            _player.karmaeffect = true;
        }
    }

    public void OnTriggerStay(Collider other)
    {
        if (_playerDamage != null)
        {
            bool canDamage = false;

            if (_isBlue)
            {
                _horizontaleVel = new Vector3(_player._rigidB.linearVelocity.x, 0, _player._rigidB.linearVelocity.z);

                if (_horizontaleVel.magnitude > 0.1f)
                {
                    canDamage = true;
                }
            }

            else
            {
                canDamage = true;
            }

            if (canDamage)
            {
                _playerDamage.Damage(1, 0.0f);
            }
        }
    }
}