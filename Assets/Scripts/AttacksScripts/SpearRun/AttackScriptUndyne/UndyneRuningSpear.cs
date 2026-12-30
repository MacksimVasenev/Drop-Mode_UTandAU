using UnityEngine;

public class UndyneRuningSpear : RunGreenSpeat
{
    public bool _runSpears;

    protected override void Start()
    {
        _speedSpear = 0f;
        _runSpears = false;
    }

    protected override void Update()
    {
        if (_runSpears == true)
        {
            _speedSpear = 7f;
            _runSpears = false;
        }
    }

    protected override void FixedUpdate()
    {
        transform.Translate(Vector3.left * _speedSpear * Time.fixedDeltaTime);
    }
}