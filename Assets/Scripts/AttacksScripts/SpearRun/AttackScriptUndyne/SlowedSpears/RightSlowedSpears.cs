using UnityEngine;

public class RightSlowedSpears : UpSlowedSpearsRun
{
    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        if (slowedSpear._RslowedSpears == true && slowedSpear != null)
        {
            _speedSpear = 3.0f;
            slowedSpear._RslowedSpears = false;
        }
    }

    protected override void FixedUpdate()
    {
        transform.Translate(Vector3.left * _speedSpear * Time.fixedDeltaTime);
    }
}