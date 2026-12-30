using UnityEngine;

public class PapyrusDialogeBeh : GameBehavior
{
    public GameObject[] _textobj;
    public AudioSource _Music;
    private bool _playMusic;

    public override void Update()
    {
        if (_textobj[0].activeSelf == true)
        {
            activeMap = false;
            _playMusic = false;
            if (Input.GetKeyDown(KeyCode.Z))
            {
                _IfDialogeMethod(ref _textobj[0], ref _textobj[1]);
            }
        }

        else if (_textobj[0].activeSelf == false && _textobj[1].activeSelf == true)
        {
            _IfDialogeMethod(ref _textobj[1], ref _textobj[2]);
        }

        else if (_textobj[1].activeSelf == false && _textobj[2].activeSelf == true)
        {
            _IfDialogeMethod(ref _textobj[2], ref _textobj[3]);
        }

        else if (_textobj[2].activeSelf == false && _textobj[3].activeSelf == true)
        {
            _IfDialogeMethod(ref _textobj[3], ref _textobj[4]);
        }

        else if (_textobj[4].activeSelf == true)
        {
            if (Input.GetKeyDown(KeyCode.Z))
            {
                _textobj[4].SetActive(false);
                activeMap = true;
                _playMusic = true;

                if (_playMusic == true && _Music != null)
                {
                    _Music.Play();
                    _playMusic = false;
                }
            }
        }
    }

    private void _IfDialogeMethod(ref GameObject _text1, ref GameObject _text2)
    {
        if (Input.GetKeyDown(KeyCode.Z))
        {
            _text1.SetActive(false);
            _text2.SetActive(true);
        }
    }
}