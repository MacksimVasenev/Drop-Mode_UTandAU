using UnityEngine;

public class NextAttack : MonoBehaviour
{
    public BoneDownAttackGo _Attack1;
    public BoneDownAttackGo _Attack2;
    public BlueRandomSpawnBlasters RandomRight;
    public BlueRandomSpawnBlasters RandomLeft;
    public TriggerStopSpawn _StopSpawn;
    public SansMap _SansMap;
    public ActiveImageSans SansPhase;
    public GameObject _Object1;
    public GameObject _Object2;
    public GameObject _StaticAttacks;
    public bool _coordinate0;
    public bool ActiveStaticAttacks;
    public bool StopMapAndGoStaticAttacks;
    private IDamage _triggerNextAttack;

    public void OnTriggerEnter(Collider other)
    {
        _triggerNextAttack = other.gameObject.GetComponent<IDamage>();

        if (_triggerNextAttack != null)
        {
            if (_coordinate0)
            {
                other.gameObject.transform.position = new Vector3(0.0f, 0.0f, other.gameObject.transform.position.z);
            }

            if (ActiveStaticAttacks)
            {
                _ActiveStaticMethod();

                if (this.gameObject.activeSelf)
                {
                    this.gameObject.SetActive(false);
                }
            }

            if (StopMapAndGoStaticAttacks)
            {
                if (SansPhase != null)
                {
                    SansPhase.Phase1 = false;
                    SansPhase.Phase1_5 = true;
                }

                if (_SansMap != null)
                {
                    _SansMap._GoMap = false;
                }

                if (_StaticAttacks != null && _StaticAttacks.activeSelf)
                {
                    _StaticAttacks.SetActive(false);
                }

                if (_Object1 != null && _Object2 != null)
                {
                    _Object1.transform.position = new Vector3(18.0f, _Object1.transform.position.y, 0.0f);
                    _Object2.transform.position = new Vector3(-18.0f, _Object2.transform.position.y, 0.0f);
                }

                if (_Attack1 != null)
                {
                    _Attack1.goDownAttack = true;
                }

                if (_Attack2 != null)
                {
                    _Attack2.goDownAttack = true;
                }


                //Бластеры в синем режиме души.
                if (RandomLeft != null)
                {
                    RandomLeft._isSpawn = true;
                }

                if (RandomRight != null)
                {
                    RandomRight._isSpawn = true;
                }

                if (_StopSpawn != null)
                {
                    _StopSpawn._isTime = true;
                }
                //Конец.

                if (this.gameObject.activeSelf)
                {
                    this.gameObject.SetActive(false);
                }
            }

            if (_Attack1 != null && _Attack2 != null)
            {
                _Attack1.goDownAttack = true;
                _Attack2.goDownAttack = true;
            }

            if (this.gameObject.activeSelf)
            {
                this.gameObject.SetActive(false);
            }
        }
    }

    private void _ActiveStaticMethod()
    {
        if (_Object1 != null && _Object2 != null)
        {
            _Object1.transform.position = new Vector3(10.0f, _Object1.transform.position.y, 0.0f);
            _Object2.transform.position = new Vector3(-10.0f, _Object2.transform.position.y, 0.0f);
        }

        if (_StaticAttacks != null && _StaticAttacks.activeSelf == false)
        {
            _StaticAttacks.SetActive(true);
        }

        if (_SansMap != null)
        {
            _SansMap._GoMap = true;
        }
    }
}