using UnityEngine;
using TeleportLogic;

public class DownAndLeft : TeleportScript
{
    public void OnTriggerEnter(Collider other)
    {
        TeleportMethod(other.gameObject, Player, -9f, 0f, Player.transform.position.z);
    }
}