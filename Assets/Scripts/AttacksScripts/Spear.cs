using UnityEngine;
using UnityEngine.SceneManagement;

public class Spear : MonoBehaviour
{
    private IDamage _playerHit;
    private IDestroy _destroySpear;
    private int _scene;

    public void Start()
    { 
        _destroySpear = this.gameObject.GetComponent<IDestroy>();
        _scene = SceneManager.GetActiveScene().buildIndex;
    }

    public void OnTriggerEnter(Collider other)
    {
        _playerHit = other.gameObject.GetComponent<IDamage>();
        _destroySpear = other.gameObject.GetComponent<IDestroy>();

        if (_playerHit != null)
        {
            if (_scene == 8)
            {
                _playerHit.Damage(4, 1.5f);
            }

            else if (_scene == 9)
            {
                _playerHit.Damage(7, 1.3f);
            }

            Destroy(this.gameObject);
        }

        else if (_destroySpear != null)
        {
          _destroySpear._Destroy(this.gameObject);
        }
    }
}