using UnityEngine;

public class BlockGreenSpear : MonoBehaviour, IDestroy
{
    private IDestroy _destroyspear;

    public void OnTriggerEnter(Collider other)
    {
        if (_destroyspear != null)
        {
            _Destroy(other.gameObject);
        }
    }

    public void _Destroy(GameObject objectBlock)
    {
        Destroy(objectBlock);
    }
}