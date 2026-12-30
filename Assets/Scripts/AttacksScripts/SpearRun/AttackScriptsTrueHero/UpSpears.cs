using UnityEngine;

public class UpSpears : MonoBehaviour
{
    protected float speedSpear;
    public bool upRunSpears = false;

    protected virtual void Start()
    {
        speedSpear = 0f;
    }

    protected virtual void Update()
    {
        if (upRunSpears == true)
        {
            speedSpear = 8f;
            upRunSpears = false;
        }
    }

    protected virtual void FixedUpdate()
    {
        transform.Translate(-Vector3.forward * speedSpear * Time.fixedDeltaTime);
    }
}