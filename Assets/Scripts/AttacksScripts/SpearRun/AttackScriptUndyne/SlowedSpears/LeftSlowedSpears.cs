using UnityEngine;

public class LeftSlowedSpears : UpSlowedSpearsRun
{
    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        if (slowedSpear._LslowedSpears == true && slowedSpear != null)
        {
            _speedSpear = 3.0f;
            slowedSpear._LslowedSpears = false;
        }
    }

    protected override void FixedUpdate()
    {
        transform.Translate(Vector3.right * _speedSpear * Time.fixedDeltaTime);
    }
}