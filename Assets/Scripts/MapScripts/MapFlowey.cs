using UnityEngine;

public class MapFlowey : Mapgoing
{
    public GameObject[] _textobj;
    public GameBehavior _gameBehavior;

    protected virtual void Start()
    {
        if (_textobj[0].activeSelf == true)
        {
            speedMap = 0.0f;
        }
    }

    protected virtual void Update()
    {
        if (_gameBehavior.activeMap == true)
        {
            speedMap = 7.0f;
            _gameBehavior.activeMap = false;
        }
    }
}