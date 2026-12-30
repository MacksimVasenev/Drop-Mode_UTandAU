using UnityEngine;

public class RunUndyneSpear : RunGreenSpeat
{
    public bool run;

    protected override void Start()
    {
        _speedSpear = 0f;
        run = false;
    }

    protected override void Update()
    {
        if (run == true)
        {
            _speedSpear = 7f;
            run = false;
        }
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
    }
}