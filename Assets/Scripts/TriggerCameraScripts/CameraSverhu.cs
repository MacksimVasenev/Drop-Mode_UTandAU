using UnityEngine;

public class CameraSverhu : CameraScriptPos
{
    public override void OnTriggerEnter(Collider other)
    {
        base.OnTriggerEnter(other);
        PositionCamera(0.0f, 24.0f, 0.0f);
        RotationCamera(90f, 0f, 0f);
    }
}