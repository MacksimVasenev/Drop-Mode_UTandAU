using UnityEngine;

public class CameraSboku : CameraScriptPos
{
    public override void OnTriggerEnter(Collider other)
    {
        base.OnTriggerEnter(other);
        PositionCamera(10.65f, other.gameObject.transform.position.y, 2f);
        RotationCamera(0f, -110f, -90f);
    }
}