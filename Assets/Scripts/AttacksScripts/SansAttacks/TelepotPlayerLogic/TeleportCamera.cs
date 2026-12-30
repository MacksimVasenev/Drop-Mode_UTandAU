using UnityEngine;
using TeleportLogic;

public class TeleportCamera : TeleportScript
{
    public void OnTriggerEnter(Collider other)
    {
        TeleportMethod(other.gameObject, PlayerCamera, 0f, PlayerCamera.transform.position.y, -1000f);
    }
}