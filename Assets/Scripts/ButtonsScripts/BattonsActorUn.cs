using UnityEngine;

public class BattonsActorUn : MonoBehaviour
{
    public SaveManager _Saves;
    public GameObject _buttonplay;
    public GameObject _buttonNext;
    public GameObject _buttonReset;

    public void Start()
    {
        SaveScript _data = _Saves.LoadGame();

        if (_data == null)
        {
            _buttonplay.SetActive(true);
            _buttonNext.SetActive(false);
        }

        else
        {
            _buttonplay.SetActive(false);
            _buttonNext.SetActive(true);
            _buttonReset.SetActive(true);
        }
    }
}
