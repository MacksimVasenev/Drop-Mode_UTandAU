using UnityEngine;

public class LaserGo : MonoBehaviour
{
    private float currentScaleZ = 1f;
    private float currentScaleY = 1f;
    private float currentScaleX = 1f;
    private float speedLaser;
    private float timeScale;
    private bool _scale;
    public bool _isBigLaser;

    public void Start()
    {
        speedLaser = 12f;
        timeScale = 1.5f;
        _scale = false;
    }

    public void Update()
    {
        timeScale -= Time.deltaTime;

        if (timeScale <= 0f)
        {
            _scale = true;
        }
    }

    public void FixedUpdate()
    {
        if (!_scale)
        {
            currentScaleZ += 25f * Time.fixedDeltaTime;

            if (_isBigLaser)
            {
                transform.localScale = new Vector3(4f, 4f, currentScaleZ);
            }

            else
            {
                transform.localScale = new Vector3(2f, 2f, currentScaleZ);
            }
            this.gameObject.transform.Translate(Vector3.forward * speedLaser * Time.fixedDeltaTime);
        }

        else if (_scale)
        {
            currentScaleX -= 5f * Time.fixedDeltaTime;
            currentScaleY -= 5f * Time.fixedDeltaTime;

            if (currentScaleX <= 0.0f && currentScaleY <= 0.0f)
            {
                currentScaleX = 0.1f;
                currentScaleY = 0.1f;
                return;
            }
            transform.localScale = new Vector3(currentScaleX, currentScaleY, currentScaleZ);
        }
    }
}