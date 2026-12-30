using UnityEngine;

public class TriggerDownBoneZone : MonoBehaviour
{
    public GameObject DownZone;
    public GameObject BoneZone;
    private IDamage _triggerDown;
    private float timeZone;
    private bool _isTime;

    public void Start()
    {
        if (DownZone != null && BoneZone != null)
        {
            DownZone.SetActive(false);
            BoneZone.SetActive(false);
        }
        _isTime = false;
        timeZone = 1.0f;
    }

    public void Update()
    {
        if (DownZone != null && BoneZone != null)
        {
            if (_isTime)
            {
                timeZone -= Time.deltaTime;

                if (timeZone <= 0.0f)
                {
                    DownZone.SetActive(false);
                    BoneZone.SetActive(true);
                }

                if (timeZone < 0.0f)
                {
                    timeZone = 0.0f;
                    _isTime = false;
                }
            }

            if (BoneZone.activeSelf)
            {
                Destroy(BoneZone, 1.0f);
                Destroy(this.gameObject, 1.0f);
            }
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        _triggerDown = other.gameObject.GetComponent<IDamage>();

        if (_triggerDown != null)
        {
            if (DownZone.activeSelf == false && DownZone != null)
            {
                DownZone.SetActive(true);
                _isTime = true;
            }
        }
    }
}