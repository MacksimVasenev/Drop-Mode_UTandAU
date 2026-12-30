using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonScript : MonoBehaviour
{
    public GameObject[] _buttonObject;
    public SaveManager _SaveMan;
    private SaveScript _data;
    private int _scene;

    public void Start()
    {
        _scene = SceneManager.GetActiveScene().buildIndex;
        if (_data == null && _scene == 1)
        {
            _data = new SaveScript();
            _data = _SaveMan.LoadGame();
        }

        if (_data != null && _scene == 1)
        {
            _data = _SaveMan.LoadGame();

            if (_data._killManeken && _data._killToriel && _data._killPapyrus)
            {
                _buttonObject[5].SetActive(false);
                _buttonObject[6].SetActive(true);
            }

            if (_data._killManeken && _data._killToriel && _data._killPapyrus && _data._killUndyne && _data._killMaffet)
            {
                _buttonObject[8].SetActive(false);
                _buttonObject[9].SetActive(true);
            }

            if (_data._killManeken && _data._killToriel && _data._killPapyrus && _data._killUndyne && _data._killMaffet && _data._killMettatonEXE)
            {
                _buttonObject[10].SetActive(false);
                _buttonObject[11].SetActive(true);
            }
        }
    }

    public void _ButonPlay()
    {
        _SceneLoad(1);
    }

    public void _ButtonNext()
    {
        _SceneLoad(1);
    }

    public void _ButtonReset()
    {
        string _patch = Application.persistentDataPath + "/save.json";

        if (File.Exists(_patch))
        {
            File.Delete(_patch);
            _SceneLoad(0);
        }
    }

    public void _ButtonBack()
    {
        if (_buttonObject[0].activeSelf == false)
        {
            _buttonObject[0].GetComponent<ButtonActive>()._ButtonActive1();
            _buttonObject[2].GetComponent<ButtonActive>()._ButtonUnActive1();
        }

        if (_buttonObject[1].activeSelf == false)
        {
            _buttonObject[1].GetComponent<ButtonActive>()._ButtonActive1();

            if (_buttonObject[7].activeSelf == true)
            {
                _buttonObject[7].GetComponent<ButtonActive>()._ButtonUnActive1();
            }
        }

        else
        {
            _SceneLoad(0);
        }
    }

    public void _ButtonUNDERTALE()
    {
        _buttonObject[0].GetComponent<ButtonActive>()._ButtonUnActive1();
        _buttonObject[1].GetComponent<ButtonActive>()._ButtonUnActive1();
        _buttonObject[2].GetComponent<ButtonActive>()._ButtonActive1();
    }

    public void _ButtonAU()
    {
        _buttonObject[1].GetComponent<ButtonActive>()._ButtonUnActive1();
        _buttonObject[0].GetComponent<ButtonActive>()._ButtonUnActive1();
        _buttonObject[7].GetComponent<ButtonActive>()._ButtonActive1();
    }

    public void _ButtonFloweyLevel()
    {
        _SceneLoad(2);
    }

    public void _ButtonManekenLevel()
    {
        _data = _SaveMan.LoadGame();

        if (_data != null && _data._win == true)
        {
            _SceneLoad(3);
        }

        else
        {
            _buttonObject[3].GetComponent<ButtonActive>()._ButtonActive1();
        }
    }

    public void _ButtonTorielLevel()
    {
        _data = _SaveMan.LoadGame();

        if (_data != null && _data._winManeken == true)
        {
            _SceneLoad(4);
        }

        else if (_data != null && _data._killManeken == true)
        {
            _SceneLoad(5);
        }

        else
        {
            _buttonObject[3].GetComponent<ButtonActive>()._ButtonActive1();
        }
    }

    public void _ButtonPapyrusLevel()
    {
        _data = _SaveMan.LoadGame();

        if (_data != null)
        {
            if ((_data._winManeken && _data._spareToriel) || (_data._killManeken && _data._spareToriel) || (_data._winManeken && _data._killToriel))
            {
                _SceneLoad(6);
            }

            else if (_data._killManeken && _data._killToriel)
            {
                _SceneLoad(7);
            }

            else
            {
                _buttonObject[4].GetComponent<ButtonActive>()._ButtonActive1();
            }
        }

        else
        {
            _buttonObject[3].GetComponent<ButtonActive>()._ButtonActive1();
        }
    }

    public void _ButtonUndyneLevel()
    {
        _data = _SaveMan.LoadGame();

        if (_data != null)
        {
            if ((_data._winManeken && _data._spareToriel && _data._sparePapyrus) || (_data._killManeken && _data._spareToriel && _data._sparePapyrus) || (_data._winManeken && _data._killToriel && _data._sparePapyrus) || (_data._winManeken && _data._spareToriel && _data._killPapyrus))
            {
                _SceneLoad(8);
            }

            else if ((_data._winManeken && _data._killToriel && _data._killPapyrus) || (_data._killManeken && _data._spareToriel && _data._killPapyrus) || (_data._killManeken && _data._killToriel && _data._sparePapyrus))
            {
                _SceneLoad(8);
            }

            else if (_data._killManeken && _data._killToriel && _data._killPapyrus)
            {
                _SceneLoad(9);
            }

            else
            {
                _buttonObject[4].GetComponent<ButtonActive>()._ButtonActive1();
            }
        }

        else
        {
            _buttonObject[3].GetComponent<ButtonActive>()._ButtonActive1();
        }
    }

    public void _ButtonMettatonLevel()
    {
        _data = _SaveMan.LoadGame();

        if (_data != null)
        {
            if (_data._spareUndyne || _data._killUndyne)
            {
                _SceneLoad(10);
            }

            else
            {
                _buttonObject[4].GetComponent<ButtonActive>()._ButtonActive1();
            }
        }

        else
        {
            _buttonObject[3].GetComponent<ButtonActive>()._ButtonActive1();
        }
    }

    public void _ButtonMaffetLevel()
    {
        _data = _SaveMan.LoadGame();

        if (_data != null)
        {
            if (_data._winMettaton)
            {
                _SceneLoad(11);
            }

            else
            {
                _buttonObject[4].GetComponent<ButtonActive>()._ButtonActive1();
            }
        }

        else
        {
            _buttonObject[3].GetComponent<ButtonActive>()._ButtonActive1();
        }
    }

    public void _ButtonMettatonEXELevel()
    {
        _data = _SaveMan.LoadGame();

        if (_data != null)
        {
            if (_data._spareMaffet || _data._killMaffet)
            {
                _SceneLoad(12);
            }

            else
            {
                _buttonObject[4].GetComponent<ButtonActive>()._ButtonActive1();
            }
        }

        else
        {
            _buttonObject[3].GetComponent<ButtonActive>()._ButtonActive1();
        }
    }

    public void _ButtonMettatonNEOLevel()
    {
        _data = _SaveMan.LoadGame();

        if (_data != null)
        {
            _SceneLoad(13);
        }
    }

    public void _ButtonSansLevel()
    {
        _data = _SaveMan.LoadGame();

        if (_data != null)
        {
            if (_data._spareMettatonEXE || _data._killMettatonEXE)
            {
                _SceneLoad(14);
            }

            else
            {
                _buttonObject[4].GetComponent<ButtonActive>()._ButtonActive1();
            }
        }

        else
        {
            _buttonObject[3].GetComponent<ButtonActive>()._ButtonActive1();
        }
    }

    public void _BattonBadTimeSansLevel()
    {
        _data = _SaveMan.LoadGame();

        if (_data != null)
        {
            _SceneLoad(15);
        }
    }

    public void _ButtonEndingLevel()
    {
        _data = _SaveMan.LoadGame();

        if (_data != null)
        {
            if (_data._spareSans || _data._killSans)
            {
                _SceneLoad(16);
            }

            else
            {
                _buttonObject[4].GetComponent<ButtonActive>()._ButtonActive1();
            }
        }

        else
        {
            _buttonObject[3].GetComponent<ButtonActive>()._ButtonActive1();
        }
    }

    public void _ButtonPon()
    {
        _buttonObject[4].GetComponent<ButtonActive>()._ButtonUnActive1();
    }

    public void _ButtonPonytno()
    {
        _buttonObject[3].GetComponent<ButtonActive>()._ButtonUnActive1();
    }

    public void _ButtonExit()
    {
        Application.Quit();
    }

    private void _SceneLoad(int _intScene)
    {
        SceneManager.LoadScene(_intScene);
    }
}

public interface ButtonActive
{
    void _ButtonUnActive1();
    void _ButtonActive1();
}