using UnityEngine;

public class SpawnShut : MonoBehaviour
{
    public GameObject Shut;
    private GameObject newShut;
    public Transform spawner;
    private float timeGun;

    public void Start()
    {
        timeGun = 0.5f;
    }

    public void Update()
    {
        timeGun -= 0.5f * Time.deltaTime;

        if (Shut != null)
        {
            if (timeGun <= 0.0f)
            {
                if (Input.GetKeyDown(KeyCode.Z))
                {
                    newShut = Instantiate(Shut, spawner.position, spawner.rotation);
                    timeGun = 0.5f;
                }
            }

            if (timeGun < 0f)
            {
                timeGun = 0.0f;
            }
        }
    }
}