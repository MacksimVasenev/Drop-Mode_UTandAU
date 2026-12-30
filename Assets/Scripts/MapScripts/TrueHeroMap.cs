using UnityEngine;

public class TrueHeroMap : Mapgoing
{
    public bool runMapTH;
    public bool _isRun;

    public void Start()
    {
        speedMap = 0f;
        runMapTH = false;
        _isRun = false;
    }

    public void Update()
    {
        if (runMapTH == false)
        {
            speedMap = 0f;
            _isRun = false;
        }

        else if (runMapTH == true)
        {
            if (_isRun == true)
            {
                speedMap = 12.5f;
                _isRun = false;
            }
        }
    }
}