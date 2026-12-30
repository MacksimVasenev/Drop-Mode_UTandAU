using UnityEngine;

public class DownRunSpear : RunGreenSpeat
{
    public bool _spersrun;
    public GameObject _upSpear;

    protected override void Start()
    {
        _speedSpear = 0f;
        _spersrun = false;
    }

    protected override void Update()
    {
        if (_spersrun == true)
        {
            _speedSpear = 10f;
            _spersrun = false;
        }
    }

    protected override void FixedUpdate()
    {
        transform.Translate(Vector3.forward * _speedSpear * Time.fixedDeltaTime);

        if (_upSpear != null)
        {
            _upSpear.transform.Translate(-Vector3.forward * _speedSpear * Time.fixedDeltaTime);
        }
    }
}