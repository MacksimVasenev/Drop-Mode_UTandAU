using UnityEngine;

public class ActSlowedSpear : MonoBehaviour
{
    public bool _UslowedSpears;
    public bool _RslowedSpears;
    public bool _LslowedSpears;

    public void Start()
    {
        _UslowedSpears = false;
        _RslowedSpears = false;
        _LslowedSpears = false;
    }
}