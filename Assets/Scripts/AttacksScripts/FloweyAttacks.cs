using UnityEngine;

public class FloweyAttacks : MonoBehaviour
{
    private IDamage _floweyDamage;

    public void OnTriggerEnter(Collider other)
    {
        _floweyDamage = other.gameObject.GetComponent<IDamage>();
        if (_floweyDamage != null)
        {
            _floweyDamage.Damage(2, 1.5f);
            Destroy(gameObject);
        }
    }
}