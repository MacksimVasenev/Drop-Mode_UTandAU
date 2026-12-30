using UnityEngine;

public class ManagerBehBat : MonoBehaviour
{
    private PlayerScript _playerScript;
    public SaveManager _loadLv;

    public void Awake()
    {
        _playerScript = GameObject.FindWithTag("Player").GetComponent<PlayerScript>();
    }

    public void Start()
    {
        SaveScript data = _loadLv.LoadGame();

        if (data == null)
        {
            _playerScript._LV = 1;
        }

        else
        {
            _playerScript._LV = data._LV;
        }
        UpdatePlayerLV();
    }

    public void UpdatePlayerLV()
    {
        switch (_playerScript._LV)
        {
            case 1:
                _playerScript._MaxHP = 20;
                break;
            case 4:
                _playerScript._MaxHP = 30;
                break;
            case 5:
                _playerScript._MaxHP = 35;
                break;
            case 6:
                _playerScript._MaxHP = 39;
                break;
            case 7:
                _playerScript._MaxHP = 43;
                break;
            case 8:
                _playerScript._MaxHP = 45;
                break;
            case 9:
                _playerScript._MaxHP = 49;
                break;
            case 10:
                _playerScript._MaxHP = 52;
                break;
            case 11:
                _playerScript._MaxHP = 56;
                break;
            case 12:
                _playerScript._MaxHP = 60;
                break;
            case 13:
                _playerScript._MaxHP = 64;
                break;
            case 14:
                _playerScript._MaxHP = 68;
                break;
            case 15:
                _playerScript._MaxHP = 72;
                break;
            case 16:
                _playerScript._MaxHP = 76;
                break;
            case 17:
                _playerScript._MaxHP = 80;
                break;
            case 18:
                _playerScript._MaxHP = 84;
                break;
            case 19:
                _playerScript._MaxHP = 92;
                break;
            case 20:
                _playerScript._MaxHP = 99;
                break;
        }
        _playerScript.PlayerHP = _playerScript._MaxHP;
    }
}