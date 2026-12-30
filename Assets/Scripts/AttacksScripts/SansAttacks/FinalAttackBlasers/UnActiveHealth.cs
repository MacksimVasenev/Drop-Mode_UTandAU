using UnityEngine;

public class UnActiveHealth : MonoBehaviour
{
    public GameObject HealthPng;
    private IDamage triggerUnActiveHealth;

    public void OnTriggerEnter(Collider other)
    {
        triggerUnActiveHealth = other.gameObject.GetComponent<IDamage>();

        if (triggerUnActiveHealth != null)
        {
            if (HealthPng != null)
            {
                HealthPng.SetActive(false);
            }
        }
    }
}