using UnityEngine;
using UnityEngine.SceneManagement;

public class GameBehavior : MonoBehaviour
{
    public MapFlowey _textMap;
    public bool activeMap = false;
    public StopingMap _stopMap;

    public void Start()
    {
        if (_textMap == null)
        {
            _textMap = null;
        }
    }

    public virtual void Update()
    {
            if (_textMap._textobj[0].activeSelf == true)
            {
                if (Input.GetKeyDown(KeyCode.Z))
                {
                    _textMap._textobj[0].SetActive(false);
                    _textMap._textobj[1].SetActive(true);
                }
            }

            else if (_textMap._textobj[0].activeSelf == false && _textMap._textobj[1].activeSelf == true)
            {
                if (Input.GetKeyDown(KeyCode.Z))
                {
                    _textMap._textobj[1].SetActive(false);
                    _textMap._textobj[2].SetActive(true);
                }
            }

            else if (_textMap._textobj[1].activeSelf == false && _textMap._textobj[2].activeSelf == true)
            {
                if (Input.GetKeyDown(KeyCode.Z))
                {
                    _textMap._textobj[2].SetActive(false);

                    if (_textMap._textobj[2].activeSelf == false && _textMap._textobj[1].activeSelf == false && _textMap._textobj[0].activeSelf == false)
                    {
                        activeMap = true;
                    }
                }
            }

         if (_stopMap != null)
         {
            if (_stopMap._stoping == true)
            {
                _textMap._textobj[3].SetActive(true);

                if (Input.GetKeyDown(KeyCode.Z))
                {
                    _textMap._textobj[3].SetActive(false);
                    SceneManager.LoadScene(0);
                }
            }
         }
    }
}