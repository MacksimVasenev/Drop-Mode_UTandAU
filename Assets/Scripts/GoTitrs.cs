using UnityEngine;

public class GoTitrs : MonoBehaviour
{
    private float speedTitrs;

    public void Start()
    {
        speedTitrs = 25f;
    }

    public void FixedUpdate()
    {
        this.transform.Translate(this.transform.up * speedTitrs * Time.fixedDeltaTime);
    }
}