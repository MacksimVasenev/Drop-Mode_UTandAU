using UnityEngine;

public class StopScript : MonoBehaviour
{
    private IDamage _playerI;
    public bool _stoping = false;
    public SaveManager _save;
    private PlayerScript _playerScr;

    protected void Awake()
    {
      _playerScr = GameObject.FindWithTag("Player").GetComponent<PlayerScript>();
    }

    protected void _Save()
    {
        if (_save != null && _playerScr != null)
        {
            _save.SaveGame();
        }
    }

    protected void _StopTime(Collider _other)
    {
        _playerI = _other.gameObject.GetComponent<IDamage>();

        if (_playerI != null)
        {
            Time.timeScale = 0.0f;
            _stoping = true;
        }
    }
}