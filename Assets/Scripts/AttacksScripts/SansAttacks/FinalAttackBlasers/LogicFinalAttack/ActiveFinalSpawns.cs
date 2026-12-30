using SpawnFinal;
using UnityEngine;

public class ActiveFinalSpawns : MonoBehaviour
{
    public SpawnFinalGasterBlasters SpawnBlasters;
    private IDamage triggerActiveSpawn;

    public void OnTriggerEnter(Collider other)
    {
        triggerActiveSpawn = other.gameObject.GetComponent<IDamage>();

        if (triggerActiveSpawn != null)
        {
            if (SpawnBlasters != null)
            {
                SpawnBlasters._isSpawning = true;
            }
        }
    }
}