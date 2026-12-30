using UnityEngine;

public class TriggerStopSpawn : MonoBehaviour
{
    private float speedTrigger;
    private float timeTrigger;
    private bool goTrigger;
    private IDamage _triggerStop;
    public bool _isTime;
    public BlueRandomSpawnBlasters _RightSpawn;
    public BlueRandomSpawnBlasters _LeftSpawn;

    public void Start()
    {
        speedTrigger = 0.0f;
        timeTrigger = 20f;
        goTrigger = false;
        _isTime = false;
    }

    public void OnTriggerEnter(Collider other)
    {
        _triggerStop = other.gameObject.GetComponent<IDamage>();

        if (_triggerStop != null)
        {
            if (_RightSpawn != null && _LeftSpawn != null)
            {
                _RightSpawn._isSpawn = false;
                _LeftSpawn._isSpawn = false;
            }

            if (this.gameObject.activeSelf)
            {
                this.gameObject.SetActive(false);
            }
        }
    }

    public void Update()
    {
        if (_isTime)
        {
            timeTrigger -= 1 * Time.deltaTime;

            if (timeTrigger <= 0f)
            {
                goTrigger = true;

                if (goTrigger)
                {
                    speedTrigger = 100f;
                    goTrigger = false;
                }

                timeTrigger = 0.0f;
                _isTime = false;
            }
        }
    }

    public void FixedUpdate()
    {
        if (speedTrigger > 0.0f)
        {
            this.gameObject.transform.Translate(Vector3.left * speedTrigger * Time.fixedDeltaTime);
        }
    }
}