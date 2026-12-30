using UnityEngine;

public class MusicMainMenu : MonoBehaviour
{
    public AudioSource[] _musicsMenu;
    private bool[] _nextMusic;
    private float _time;

    public void Start()
    {
        _nextMusic = new bool[7];
        _musicsMenu[0].Play();
        _nextMusic[0] = false;
        _time = 32f;
    }

    public void Update()
    {
        _time -= Time.deltaTime;

        _IfMisicMethod(ref _time, _musicsMenu[0], _musicsMenu[1], ref _nextMusic[0], ref _nextMusic[1]);

        _IfMisicMethod(ref _time, _musicsMenu[1], _musicsMenu[2], ref _nextMusic[1], ref _nextMusic[2]);

        _IfMisicMethod(ref _time, _musicsMenu[2], _musicsMenu[3], ref _nextMusic[2], ref _nextMusic[3]);

        _IfMisicMethod(ref _time, _musicsMenu[3], _musicsMenu[4], ref _nextMusic[3], ref _nextMusic[4]);

        _IfMisicMethod(ref _time, _musicsMenu[4], _musicsMenu[5], ref _nextMusic[4], ref _nextMusic[5]);

        _IfMisicMethod(ref _time, _musicsMenu[5], _musicsMenu[6], ref _nextMusic[5], ref _nextMusic[6]);

        _IfMisicMethod(ref _time, _musicsMenu[6], _musicsMenu[0], ref _nextMusic[6], ref _nextMusic[0]);
    }

    private void _IfMisicMethod(ref float time, AudioSource mus, AudioSource _mus, ref bool nextMus, ref bool _nextMus)
    {
        if (time <= 0f && nextMus == false)
        {
            nextMus = true;

            if (nextMus == true)
            {
                mus.Stop();
                _mus.Play();
                _nextMus = false;
            }

            time = 32f;
        }
    }
}