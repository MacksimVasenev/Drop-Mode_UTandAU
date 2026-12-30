using UnityEngine;

public class TwoAttackUpSpearsTH : UpSpears
{
    public bool upSpearsRun = false;
    public bool slowedUpRunSpears = false;

    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        if (upSpearsRun == true)
        {
            speedSpear = 12f;
            upSpearsRun = false;
        }

        if (slowedUpRunSpears == true)
        {
            speedSpear = 3f;
            slowedUpRunSpears = false;
        }
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
    }
}