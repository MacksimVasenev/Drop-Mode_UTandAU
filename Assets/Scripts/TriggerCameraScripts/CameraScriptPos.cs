using UnityEngine;

public class CameraScriptPos : MonoBehaviour
{
    public GameObject TheMainCamera;
    private IDamage _isPlayer;

    public virtual void OnTriggerEnter(Collider other)
    {
        _isPlayer = other.GetComponent<IDamage>();
    }

    protected void PositionCamera(float x, float y, float z)
    {
        if (_isPlayer != null)
        {
            if (TheMainCamera != null)
            {
                TheMainCamera.transform.position = new Vector3(x, y, z);
            }
        }
    }

    protected void RotationCamera(float x, float y, float z)
    {
        if (_isPlayer != null)
        {
            if (TheMainCamera != null)
            {
                TheMainCamera.transform.rotation = Quaternion.Euler(x, y, z);
            }
        }
    }
}