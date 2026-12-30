using UnityEngine;

public class BlockAttackGoCS : MonoBehaviour
{
    private float speedBlock;
    public bool _goBlock;

    public void Start()
    {
        speedBlock = 0f;
        _goBlock = false;
    }

    public void Update()
    {
        if (_goBlock == true)
        {
            speedBlock = 5f;
            _goBlock = false;
        }
    }

    public void FixedUpdate()
    {
        transform.Translate(-Vector3.forward * speedBlock * Time.fixedDeltaTime);
    }
}