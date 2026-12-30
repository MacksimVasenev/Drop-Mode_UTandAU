using UnityEngine;

public class GoShut : MonoBehaviour
{
    private float speedShut;

    public void Start()
    {
        speedShut = 15f;
        Destroy(gameObject, 5f);
    }

    public void FixedUpdate()
    {
        transform.Translate(Vector3.forward * speedShut * Time.fixedDeltaTime);
    }
}