using UnityEngine;

public class StopingMap : StopScript
{
    public PlayerStateScript _StateWin;
    public AudioSource _mus;

    public void OnTriggerEnter(Collider other)
    {
        _StopTime(other);
        _mus.Stop();
        _StateWin._winFloweyT = true;
        _Save();
    }
}