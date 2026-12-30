using UnityEngine;

public class HitShut : MonoBehaviour, IDestroy
{
    public void _Destroy(GameObject _object)
    {
        Destroy(_object);
    }
}