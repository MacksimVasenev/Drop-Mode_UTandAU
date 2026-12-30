using UnityEngine;

public class BlockTrigger : MonoBehaviour
{
    public GameObject _attacks;
    private BlockAttackGoCS blockAttackCS;

    public void Start()
    {
        blockAttackCS = _attacks.GetComponent<BlockAttackGoCS>();
    }

    public void OnTriggerEnter(Collider other)
    {
        if (_attacks != null)
        {
            blockAttackCS._goBlock = true;
        }
    }
}