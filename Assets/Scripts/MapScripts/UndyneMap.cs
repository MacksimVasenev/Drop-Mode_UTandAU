using UnityEngine;

public class UndyneMap : Mapgoing
{
    public bool _mapGo;

    protected void Start()
    {
        speedMap = 0.0f;
        _mapGo = false;
    }

    protected virtual void Update()
    {
        if (_mapGo == false)
        {
            speedMap = 0.0f;
        }

        else if (_mapGo == true)
        {
            speedMap = 10.0f;
        }
    }
}