using UnityEngine;
using System.Collections;

public class DownTriggerBlue : MonoBehaviour
{
    public PlayerScript _playerScript;
    public AudioSource _MegalovaniaPhase1;
    public bool _downTriggerAttack;
    private IDamage triggerDown;
    private float speedTriggerDown;
    public BoneDownAttackGo _attack1;
    public BoneDownAttackGo _attack2;
    public ActiveImageSans PhaseActive;
    public GameObject _ObjectI;
    public GameObject _ObjectII;
    public GameObject _ImageHealth;
    public bool TheStartTrigger;

    public virtual void Start()
    {
        speedTriggerDown = 0f;
        if (TheStartTrigger)
        {
            StartCoroutine(TimerSpeed());
        }
    }

    IEnumerator TimerSpeed()
    {
        yield return new WaitForSeconds(9f);
        speedTriggerDown = 10f;
        StopCoroutine(TimerSpeed());
    }

    public virtual void Update()
    {

        if (this.gameObject.transform.position.y >= 1000f)
        {
            if (this.gameObject != null)
            {
                Destroy(this.gameObject);
            }
        }
    }

    public virtual void OnTriggerEnter(Collider other)
    {
        triggerDown = other.gameObject.GetComponent<IDamage>();

        if (triggerDown != null && _playerScript != null)
        {
            _playerScript.blueDown = true;
            other.gameObject.GetComponent<Renderer>().material.color = Color.blue;

            if (_MegalovaniaPhase1 != null)
            {
                _MegalovaniaPhase1.Play();
            }

            if (_downTriggerAttack)
            {
                if (PhaseActive != null)
                {
                    PhaseActive.Phase1 = true;
                }

                if (_attack1 != null && _attack2 != null)
                {
                    _attack1.goDownAttack = true;
                    _attack2.goDownAttack = true;
                }

                if (_ObjectI != null && _ObjectII != null)
                {
                    _ObjectI.transform.position = new Vector3(15.0f, _ObjectI.transform.position.y, 0.0f);
                    _ObjectII.transform.position = new Vector3(-15.0f, _ObjectII.transform.position.y, 0.0f);
                }

                if (_ImageHealth != null && _ImageHealth.activeSelf == false)
                {
                    _ImageHealth.SetActive(true);
                }

                other.gameObject.transform.position = new Vector3(0f, 0f, other.gameObject.transform.position.z);
            }
        }
    }

    public virtual void FixedUpdate()
    {
        if (speedTriggerDown > 0.0f)
        {
            this.gameObject.transform.Translate(Vector3.up * speedTriggerDown * Time.fixedDeltaTime);
        }
    }
}