using UnityEngine;

public class DownSpearsTH : UpSpears
{
    public bool downRunSpears = false;
    public bool slowedRunSpears = false;

    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        if (downRunSpears == true)
        {
            speedSpear = 12f;
            downRunSpears = false;
        }

        if (slowedRunSpears == true)
        {
            speedSpear = 3f;
            slowedRunSpears = false;
        }
    }

    protected override void FixedUpdate()
    {
        transform.Translate(Vector3.forward * speedSpear * Time.fixedDeltaTime);
    }
}