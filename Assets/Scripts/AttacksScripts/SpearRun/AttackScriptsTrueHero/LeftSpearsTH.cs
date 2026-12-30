using UnityEngine;

public class LeftSpearsTH : UpSpears
{
    public bool leftRunSpears = false;
    public bool IIleftRunSpears = false;
    public bool slowedleftRunSpears = false;

    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        if (leftRunSpears == true)
        {
            speedSpear = 12f;
            leftRunSpears = false;
        }

        if (IIleftRunSpears == true)
        {
            speedSpear = 12f;
            IIleftRunSpears = false;
        }

        if (slowedleftRunSpears == true)
        {
            speedSpear = 3f;
            slowedleftRunSpears = false;
        }
    }

    protected override void FixedUpdate()
    {
        transform.Translate(Vector3.right * speedSpear * Time.fixedDeltaTime);
    }
}