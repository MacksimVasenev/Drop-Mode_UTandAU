using UnityEngine;

public class MapManeken : MapFlowey
{
    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        if (_gameBehavior.activeMap == true)
        {
            speedMap = 10f;
            _gameBehavior.activeMap = false;
        }
    }
}