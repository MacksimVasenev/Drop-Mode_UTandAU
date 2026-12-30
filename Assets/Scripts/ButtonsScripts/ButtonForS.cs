using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonForS : StopScript
{
    public PlayerStateScript _statePlayer;
    public PlayerScript _player;
    private int _scene;
    private SaveScript _data;

    public void Start()
    {
        _scene = SceneManager.GetActiveScene().buildIndex;
        _data = _save.LoadGame();

        if (_data != null)
        {
            _statePlayer._isSpareManeken = _data._winManeken;
            _statePlayer._isKilledManeken = _data._killManeken;
            _statePlayer._isSpareToriel = _data._spareToriel;
            _statePlayer._isKillToriel = _data._killToriel;
            _statePlayer._isSparePapyrus = _data._sparePapyrus;
            _statePlayer._isKillPapyrus = _data._killPapyrus;
            _statePlayer._isSpareUndyne = _data._spareUndyne;
            _statePlayer._isKillUndyne = _data._killUndyne;
            _statePlayer._isSpareMaffet = _data._spareMaffet;
            _statePlayer._isKillMaffet = _data._killMaffet;
            _statePlayer._isSpareMettatonEXE = _data._spareMettatonEXE;
            _statePlayer._isKillMettatonEXE = _data._killMettatonEXE;
            _statePlayer._isKillSans = _data._killSans;
            _player._LV = _data._LV;
        }
    }

    public void ButtonSpare()
    {
        if (_statePlayer._isSpareManeken == false && _scene == 3)
        {
            _statePlayer._isSpareManeken = true;
            _statePlayer._isKilledManeken = false;
        }

        if (_statePlayer._isSpareToriel == false && (_scene == 4 || _scene == 5))
        {
            _statePlayer._isSpareToriel = true;
            _statePlayer._isKillToriel = false;
        }

        if (_statePlayer._isSparePapyrus == false && (_scene == 6 || _scene == 7))
        {
            _statePlayer._isSparePapyrus = true;
            _statePlayer._isKillPapyrus = false;
        }

        if (_statePlayer._isSpareUndyne == false && _scene == 8)
        {
            _statePlayer._isSpareUndyne = true;
            _statePlayer._isKillUndyne = false;
        }

        if (_statePlayer._isSpareMaffet == false && _scene == 11)
        {
            _statePlayer._isSpareMaffet = true;
            _statePlayer._isKillMaffet = false;
        }

        if (_statePlayer._isSpareMettatonEXE == false && _scene == 12)
        {
            _statePlayer._isSpareMettatonEXE = true;
            _statePlayer._isKillMettatonEXE = false;
        }

        _Save();
        SceneManager.LoadScene(0);
    }

    public void ButtonFight()
    {
        if (_statePlayer._isKilledManeken == false && _statePlayer._isSpareManeken == false && _scene == 3)
        {
            _player._LV = 4;
            _statePlayer._isKilledManeken = true;
            _statePlayer._isSpareManeken = false;
        }

        if (_statePlayer._isKilledManeken == true && _statePlayer._isSpareManeken == false && _scene == 5 && _player._LV == 4)
        {
            if (_statePlayer._isKillToriel == false && _statePlayer._isSpareToriel == false)
            {
                _player._LV = 6;
                _statePlayer._isKillToriel = true;
                _statePlayer._isSpareToriel = false;
            }
        }

        if (_statePlayer._isKilledManeken == false && _statePlayer._isSpareManeken == true && _scene == 4 && _player._LV < 4)
        {
            if (_statePlayer._isKillToriel == false && _statePlayer._isSpareToriel == false)
            {
                _player._LV = 4;
                _statePlayer._isKillToriel = true;
                _statePlayer._isSpareToriel= false;
            }
        }

        if (_statePlayer._isKilledManeken == true && _statePlayer._isKillToriel == true && _scene == 7 && _player._LV == 6)
        {
            _player._LV = 11;
            _statePlayer._isKillPapyrus = true;
            _statePlayer._isSparePapyrus = false;
        }

        if (_scene == 6 && _statePlayer._isKillPapyrus == false && _statePlayer._isSparePapyrus == false)
        {
            if (_player._LV == 1)
            {
                _player._LV = 5;
            }

            else if (_player._LV == 4)
            {
                _player._LV = 6;
            }

            _statePlayer._isKillPapyrus = true;
            _statePlayer._isSparePapyrus = false;
        }

        if (_scene == 8 && _statePlayer._isKillUndyne == false && _statePlayer._isSpareUndyne == false)
        {
            if (_player._LV == 1)
            {
                _player._LV = 6;
            }

            else if (_player._LV == 4)
            {
                _player._LV = 7;
            }

            else if (_player._LV == 5)
            {
                _player._LV = 8;
            }

            else if (_player._LV == 6)
            {
                _player._LV = 9;
            }

            _statePlayer._isKillUndyne = true;
            _statePlayer._isSpareUndyne = false;
        }

        else if (_scene == 9 && _statePlayer._isKillUndyne == false && _statePlayer._isSpareUndyne == false)
        {
            if (_player._LV == 11)
            {
                _player._LV = 14;
                _statePlayer._isKillUndyne = true;
                _statePlayer._isSpareUndyne = false;
            }
        }

        if (_scene == 11 && _statePlayer._isSpareMaffet == false && _statePlayer._isKillMaffet == false)
        {
            if (_player._LV <= 4)
            {
                _player._LV = 6;
            }

            else if (_player._LV <= 8 && _player._LV > 4)
            {
                _player._LV++;
            }

            else if (_player._LV == 14) 
            {
                _player._LV++;
            }

            _statePlayer._isKillMaffet = true;
            _statePlayer._isSpareMaffet = false;
        }

        if ((_scene == 12 || _scene == 13) && _statePlayer._isSpareMettatonEXE == false && _statePlayer._isKillMettatonEXE == false)
        {
            if (_player._LV <= 10 && _scene == 12)
            {
                _player._LV += 4;
            }

            if (_player._LV > 10 && _player._LV < 15 && _scene == 12)
            {
                _player._LV += 2;
            }

            if (_player._LV == 15 && _scene == 13)
            {
                _player._LV = 19;
            }

            _statePlayer._isKillMettatonEXE = true;
            _statePlayer._isSpareMettatonEXE = false;
        }

        if (_scene == 15 && _statePlayer._isKillSans == false && _statePlayer._isSpareSans == false)
        {
            if (_player._LV == 19)
            {
                _player._LV = 20;
            }

            else
            {
                _player._LV++;
            }

            _statePlayer._isKillSans = true;
            _statePlayer._isSpareSans = false;
        }

        _Save();
        SceneManager.LoadScene(0);
    }
}