using UnityEngine;
using UnityEngine.SceneManagement;

public class DownSpear : RunGreenSpeat
{
    protected IRemastedVector _Vector;
    protected bool YellowRun;
    protected int isScene;

    protected override void Start()
    {
        _speedSpear = 0f;
        _Vector = this.gameObject.GetComponent<IRemastedVector>();
        YellowRun = false;
        isScene = SceneManager.GetActiveScene().buildIndex;
    }

    protected virtual void OnTriggerEnter(Collider other)
    {
        YellowRun = true;
        _Vector = other.gameObject.GetComponent<IRemastedVector>();
        if (_Vector != null)
        {
            _Vector.RemastedVector(this.gameObject, 0.0f, 0.0f, 5.0f);
            _speedSpear = 14.5f;
            
            if (isScene == 9)
            {
                _speedSpear = 16.5f;
            }
        }
    }

    protected override void FixedUpdate()
    {
        if (YellowRun == false)
        {
            transform.Translate(-Vector3.forward * _speedSpear * Time.fixedDeltaTime);
        }

        else if (YellowRun == true)
        {
            transform.Translate(Vector3.forward * _speedSpear * Time.fixedDeltaTime);
        }
    }
}