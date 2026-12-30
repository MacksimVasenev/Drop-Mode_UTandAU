using UnityEngine;
using ScriptsTriggers;

public class TriggerBlueUp : TriggerScript
{
    protected override void OnTriggerEnter(Collider other)
    {
        base.OnTriggerEnter(other);
        MethodTriggers(ref PlayerCS.blueDown, ref PlayerCS.blueRight, ref PlayerCS.blueLeft, ref PlayerCS.blueUp, true, other.gameObject);
        MethodActiveTriggerZone();
    }
}