using UnityEngine;

public class BlasterGo : MonoBehaviour
{
    private float timeGo;
    private float speedBlaster;
    private bool isGo;

    public void Start()
    {
        speedBlaster = 0f;
        timeGo = 2.6f;
        isGo = false;
        Destroy(this.gameObject, 10f);
    }

    public void Update()
    {
        timeGo -= Time.deltaTime;

        if (timeGo <= 0f)
        {
            isGo = true;
            timeGo = 0f;
        }

        if (isGo)
        {
            speedBlaster = 20f;
            isGo = false;
        }
    }

    public void FixedUpdate()
    {
        this.gameObject.transform.Translate(-Vector3.forward * speedBlaster * Time.fixedDeltaTime);
    }
}