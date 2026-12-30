using UnityEngine;

public class RightSpearsTH : UpSpears
{
    public bool rightRunSpears = false;
    public bool IIrightRunSpears = false;
    public bool slowedRightRunSpears = false;

    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        if (rightRunSpears == true)
        {
            speedSpear = 12f;
            rightRunSpears = false;
        }

        if (IIrightRunSpears == true)
        {
            speedSpear = 12f;
            IIrightRunSpears = false;
        }

        if (slowedRightRunSpears == true)
        {
            speedSpear = 3f;
            slowedRightRunSpears = false;
        }
    }

    protected override void FixedUpdate()
    {
        transform.Translate(Vector3.left * speedSpear * Time.fixedDeltaTime);
    }
}