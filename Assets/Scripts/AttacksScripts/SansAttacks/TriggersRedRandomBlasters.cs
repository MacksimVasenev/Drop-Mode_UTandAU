using UnityEngine;

public class TriggersRedRandomBlasters : MonoBehaviour
{
    public GameObject Player;
    public RandomGasterBlasters BlastersRandom;
    private PlayerScript playerCS;
    private IDamage _triggerRandom;

    public void Start()
    {
        playerCS = Player.GetComponent<PlayerScript>();
    }

    public void OnTriggerEnter(Collider other)
    {
        _triggerRandom = other.gameObject.GetComponent<IDamage>();

        if (_triggerRandom != null)
        {
            if (playerCS != null)
            {
                if (Player != null)
                {
                    playerCS.blueDown = false;
                    Player.transform.position = new Vector3(0.0f, 0.0f, 0.0f);
                    Player.GetComponent<Renderer>().material.color = Color.red;
                }
            }

            if (BlastersRandom != null)
            {
                BlastersRandom._isSpawn = true;
            }
        }
    }
}