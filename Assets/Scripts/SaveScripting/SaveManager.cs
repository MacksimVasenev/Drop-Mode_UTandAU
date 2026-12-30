using UnityEngine;
using System.IO;

public class SaveManager : MonoBehaviour
{
    private string _savePutchers;
    private PlayerScript _playerScript;
    public PlayerStateScript _StatePlayer;
    private SaveScript data;

    public void Awake()
    {
        //Формируем путь для сохранения.
        _savePutchers = Application.persistentDataPath + "/save.json";

        GameObject _playerobj = GameObject.FindWithTag("Player");

        if (_playerobj != null)
        {
            _playerScript = _playerobj.GetComponent<PlayerScript>();
        }
        
    }

    public void SaveGame()
    {
        if (_playerScript == null)
        {
            GameObject _player = GameObject.FindWithTag("Player");
            if (_player != null)
            {
                _playerScript = _player.GetComponent<PlayerScript>();
            }
        }

        data = LoadGame();

        if (data == null)
        {
            data = new SaveScript();
        }

        if (data._win == false)
        {
            data._win = _StatePlayer._winFloweyT;
        }

        if (data._winManeken == false && data._killManeken == false)
        {
            data._winManeken = _StatePlayer._isSpareManeken;
            data._killManeken = _StatePlayer._isKilledManeken;
        }

        if (data._spareToriel == false && data._killToriel == false)
        {
            data._spareToriel = _StatePlayer._isSpareToriel;
            data._killToriel = _StatePlayer._isKillToriel;
        }

        if (data._sparePapyrus == false && data._killPapyrus == false)
        {
            data._sparePapyrus = _StatePlayer._isSparePapyrus;
            data._killPapyrus = _StatePlayer._isKillPapyrus;
        }

        if (data._spareUndyne == false && data._killUndyne == false)
        {
            data._spareUndyne = _StatePlayer._isSpareUndyne;
            data._killUndyne = _StatePlayer._isKillUndyne;
        }

        if (data._winMettaton == false)
        {
            data._winMettaton = _StatePlayer._isWinMettaton;
        }

        if (data._spareMaffet == false && data._killMaffet == false)
        {
            data._spareMaffet = _StatePlayer._isSpareMaffet;
            data._killMaffet = _StatePlayer._isKillMaffet;
        }

        if (data._spareMettatonEXE == false && data._killMettatonEXE == false)
        {
            data._spareMettatonEXE = _StatePlayer._isSpareMettatonEXE;
            data._killMettatonEXE = _StatePlayer._isKillMettatonEXE;
        }

        if (data._spareSans == false && data._killSans == false)
        {
            data._spareSans = _StatePlayer._isSpareSans;
            data._killSans = _StatePlayer._isKillSans;
        }

        if (_playerScript != null)
        {
            data._LV = _playerScript._LV;
        }

        string _json = JsonUtility.ToJson(data);
        File.WriteAllText(_savePutchers, _json);
    }

    public SaveScript LoadGame()
    {
        if (File.Exists(_savePutchers))
        {
            string json = File.ReadAllText(_savePutchers);
            SaveScript _saveScr = JsonUtility.FromJson<SaveScript>(json);
            return _saveScr;
        }

        else
        {
            return null;
        }
    }
}