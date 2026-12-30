using UnityEngine;

public class Mapgoing : MonoBehaviour
{
    protected float speedMap;

    protected void FixedUpdate()
    {
        transform.Translate(Vector3.up * speedMap * Time.fixedDeltaTime);
    }
}