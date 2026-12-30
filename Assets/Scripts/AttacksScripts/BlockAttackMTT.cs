using UnityEngine;

public class BlockAttackMTT : MonoBehaviour
{
    protected IDestroy _destroyBlock;

    protected virtual void OnTriggerEnter(Collider other)
    {
        _destroyBlock = other.gameObject.GetComponent<IDestroy>();

        if (_destroyBlock != null)
        {
            _destroyBlock._Destroy(this.gameObject);
            _destroyBlock._Destroy(other.gameObject);
        }
    }
}