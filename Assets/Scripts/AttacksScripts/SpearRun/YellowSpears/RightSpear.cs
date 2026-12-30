using UnityEngine;

public class RightSpear : DownSpear
{
    protected override void Start()
    {
        base.Start();
    }

    protected override void OnTriggerEnter(Collider other)
    {
        YellowRun = true;
        _Vector = other.gameObject.GetComponent<IRemastedVector>();
        if (_Vector != null)
        {
            _Vector.RemastedVector(this.gameObject, -5.0f, 0.0f, 0.0f);
            _speedSpear = 14.5f;

            if (isScene == 9)
            {
                _speedSpear = 16.5f;
            }
        }
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
    }
}