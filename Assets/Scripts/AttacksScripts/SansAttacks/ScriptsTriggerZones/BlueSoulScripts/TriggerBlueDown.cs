using UnityEngine;
using ScriptsTriggers;

public class TriggerBlueDown : TriggerScript
{
    protected override void OnTriggerEnter(Collider other)
    {
        base.OnTriggerEnter(other);
        MethodTriggers(ref PlayerCS.blueUp, ref PlayerCS.blueRight, ref PlayerCS.blueLeft, ref PlayerCS.blueDown, true, other.gameObject);
        MethodActiveTriggerZone();
    }
}