using UnityEngine;

public class GoTriggers : MonoBehaviour
{
    private float speedTriggers;
    public bool _isGoTriggers;

    public void Start()
    {
        speedTriggers = 0f;
        _isGoTriggers = false;
    }

    public void Update()
    {
        if (_isGoTriggers)
        {
            speedTriggers = 10f;
            _isGoTriggers = false;
        }

        if (this.gameObject.transform.position.y >= 10000f)
        {
            this.gameObject.SetActive(false);
        }
    }

    public void FixedUpdate()
    {
        this.gameObject.transform.Translate(Vector3.up * speedTriggers * Time.fixedDeltaTime);
    }
}