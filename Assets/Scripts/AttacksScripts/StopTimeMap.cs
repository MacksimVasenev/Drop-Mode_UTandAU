using UnityEngine;

public class StopTimeMap : StopScript
{
    public GameObject _buttonFight;
    public GameObject _buttonSpare;
    public AudioSource _Music;

    public void Start()
    {
        _save = null;
    }

    public void OnTriggerEnter(Collider other)
    {
        if (_Music != null)
        {
            _Music.Stop();
        }

        if (_buttonFight != null)
        {
            _buttonFight.SetActive(true);
        }

        if (_buttonSpare != null)
        {
            _buttonSpare.SetActive(true);
        }
        _StopTime(other);
    }
}