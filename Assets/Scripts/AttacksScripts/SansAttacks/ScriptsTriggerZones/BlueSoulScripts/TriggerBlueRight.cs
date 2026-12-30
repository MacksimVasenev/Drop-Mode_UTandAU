using UnityEngine;
using ScriptsTriggers;

public class TriggerBlueRight : TriggerScript
{
    protected override void OnTriggerEnter(Collider other)
    {
        base.OnTriggerEnter(other);
        MethodTriggers(ref PlayerCS.blueDown, ref PlayerCS.blueUp, ref PlayerCS.blueLeft, ref PlayerCS.blueRight, true, other.gameObject);
        MethodActiveTriggerZone();
    }
}