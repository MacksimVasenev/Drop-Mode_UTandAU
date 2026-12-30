using UnityEngine;
using System.Collections;

public class ScriptRacursCamera : MonoBehaviour
{
    public GameObject _MainCamera;
    private CameraPlayer cameraPlayer;


    public void Start()
    {
        if (_MainCamera != null)
        {
            cameraPlayer = _MainCamera.GetComponent<CameraPlayer>();

            if (cameraPlayer != null)
            {
                cameraPlayer.enabled = false;
            }
        }

        StartCoroutine(TimerRoutine());
    }

    IEnumerator TimerRoutine()
    {
        yield return new WaitForSeconds(8.9f);
        if (_MainCamera != null)
        {
            _MainCamera.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            _MainCamera.transform.position = new Vector3(0f, 24f, 0f);

            if (cameraPlayer != null)
            {
                cameraPlayer.enabled = true;
                StopCoroutine(TimerRoutine());
            }
        }
    }
}