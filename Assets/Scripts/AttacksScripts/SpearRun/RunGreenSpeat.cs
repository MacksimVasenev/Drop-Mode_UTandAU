using UnityEngine;

public class RunGreenSpeat : MonoBehaviour
{
    protected float _speedSpear;
    public bool[] _runGreen;
    public bool[] _runRed;
    public bool runingRed;

    protected virtual void Start()
    {
        if (_runGreen[0] == true)
        {
            _speedSpear = 15f;
        }

        else if (_runRed[0] == true)
        {
            _speedSpear = 0f;
            runingRed = false;
        }
    }

    protected virtual void Update()
    {
        if (runingRed == true)
        {
            _speedSpear = 15f;
            runingRed = false;
        }
    }

    protected virtual void FixedUpdate()
    {
        transform.Translate(-Vector3.forward * _speedSpear * Time.fixedDeltaTime);
    }
}