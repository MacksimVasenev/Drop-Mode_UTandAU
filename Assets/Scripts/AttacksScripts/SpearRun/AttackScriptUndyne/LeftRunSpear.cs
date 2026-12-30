using UnityEngine;

public class LeftRunSpear : UndyneRuningSpear
{
    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        base.Update();
    }

    protected override void FixedUpdate()
    {
        transform.Translate(Vector3.right * _speedSpear * Time.fixedDeltaTime);
    }
}