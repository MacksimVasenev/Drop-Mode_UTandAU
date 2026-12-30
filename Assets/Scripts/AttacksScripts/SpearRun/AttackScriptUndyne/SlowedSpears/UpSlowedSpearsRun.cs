using UnityEngine;

public class UpSlowedSpearsRun : RunGreenSpeat
{
    public ActSlowedSpear slowedSpear;

    protected override void Start()
    {
        _speedSpear = 0.0f;
    }

    protected override void Update()
    {
        if (slowedSpear._UslowedSpears == true && slowedSpear != null)
        {
            _speedSpear = 3.0f;
            slowedSpear._UslowedSpears = false;
        }
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
    }
}