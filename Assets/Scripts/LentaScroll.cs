using UnityEngine;

public class LentaScroll : MonoBehaviour
{
    private float speedL;
    private float speedR;

    public void Awake()
    {
        Time.timeScale = 1f;
    }

    public void Start()
    {
        speedL = 1000f;
        speedR = 1000f;
    }

    public void Update()
    {
        if (Input.GetKey(KeyCode.RightArrow))
        {
            gameObject.transform.Translate(Vector3.left * speedL *  Time.deltaTime);
        }

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            gameObject.transform.Translate(Vector3.right * speedR * Time.deltaTime);
        }
    }
}