using UnityEngine;
using TeleportLogic;

public class TeleportCamera0 : TeleportScript
{
    public void OnTriggerEnter(Collider other)
    {
        TeleportMethod(other.gameObject, PlayerCamera, 0f, PlayerCamera.transform.position.y, 0f);
    }
}