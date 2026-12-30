using UnityEngine;
using TeleportLogic;

public class TeleportPlayer : TeleportScript
{
   public void OnTriggerEnter(Collider other)
   {
        TeleportMethod(other.gameObject, Player, Player.transform.position.x, 0f, -1000f);
   }
}