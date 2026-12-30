using UnityEngine;

public class ActiveTeleportImage : MonoBehaviour
{
    public GameObject TeleportImageObj;
    public AudioSource TeleportMusic;
    public bool _isActive;
    private float speedUnActive;

    public void Start()
    {
        if (TeleportImageObj != null)
        {
            TeleportImageObj.SetActive(false);
        }

        _isActive = false;
        speedUnActive = 0.5f;
    }

    public void Update()
    {
        if (_isActive)
        {
            if (TeleportImageObj != null)
            {
                TeleportImageObj.SetActive(true);

                if (TeleportImageObj.activeSelf)
                {
                    if (TeleportMusic != null)
                    {
                        TeleportMusic.Play();
                    }

                    speedUnActive -= Time.deltaTime;

                    if (speedUnActive <= 0.0f)
                    {
                        TeleportImageObj.SetActive(false);
                        _isActive = false;
                        speedUnActive = 0.5f;
                    }
                }
            }
        }
    }
}