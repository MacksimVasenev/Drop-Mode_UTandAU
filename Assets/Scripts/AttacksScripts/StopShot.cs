using UnityEngine;

public class StopShot : BlockAttackMTT
{
    protected override void OnTriggerEnter(Collider other)
    {
        _destroyBlock = other.gameObject.GetComponent<IDestroy>();

        if (_destroyBlock != null)
        {
            _destroyBlock._Destroy(other.gameObject);
        }
    }
}