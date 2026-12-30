using UnityEngine;

public class BoneDownAttackGo : MonoBehaviour
{
    private float speedBones;
    private ISetActive _UnActiveBones;
    public bool goDownAttack;
    public bool _Right;
    public bool _Left;
    public bool speedPlus;
    public bool slowedSpeed;
    public bool SlowedSpeedPlus;

    public void Start()
    {
        speedBones = 0f;
        goDownAttack = false;
    }

    public void Update()
    {
        if (goDownAttack)
        {
            if (slowedSpeed)
            {
                speedBones = 7f;
                goDownAttack = false;
            }

            if (SlowedSpeedPlus)
            {
                speedBones = 5f;
                goDownAttack = false;
            }

            if (speedPlus)
            {
                speedBones = 15f;
                goDownAttack = false;
            }

            else if (!slowedSpeed && !SlowedSpeedPlus && !speedPlus)
            {
                speedBones = 10f;
                goDownAttack = false;
            }
        }
    }

    public void FixedUpdate()
    {
        if (_Right)
        {
            this.gameObject.transform.Translate(Vector3.right * speedBones * Time.fixedDeltaTime);
        }

        if (_Left)
        {
            this.gameObject.transform.Translate(Vector3.left * speedBones * Time.fixedDeltaTime);
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        _UnActiveBones = other.gameObject.GetComponent<ISetActive>();
        
        if (_UnActiveBones != null)
        {
            _UnActiveBones.MethodSetActive(this.gameObject);
        }
    }
}