using UnityEngine;

public class SansMap : MonoBehaviour
{
    private float speedMap;
    public bool _GoMap;

    public void Start()
    {
        speedMap = 0.0f;
        _GoMap = false;
    }

    public void Update()
    {
        if (!_GoMap)
        {
            speedMap = 0.0f;
        }

        if (_GoMap)
        {
            speedMap = 10f;
        }
    }

    public void FixedUpdate()
    {
        if (speedMap > 0.0f)
        {
            this.gameObject.transform.Translate(Vector3.up * speedMap * Time.fixedDeltaTime);
        }
    }
}