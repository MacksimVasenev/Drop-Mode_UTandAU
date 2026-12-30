using UnityEngine;
using ScriptsTriggers;

public class TriggerBlueLeft : TriggerScript
{
    protected override void OnTriggerEnter(Collider other)
    {
        base.OnTriggerEnter(other);
        MethodTriggers(ref PlayerCS.blueDown, ref PlayerCS.blueRight, ref PlayerCS.blueUp, ref PlayerCS.blueLeft, true, other.gameObject);
        MethodActiveTriggerZone();
    }
}