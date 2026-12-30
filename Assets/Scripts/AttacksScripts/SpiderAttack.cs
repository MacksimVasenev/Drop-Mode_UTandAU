using UnityEngine;

public class SpiderAttack : MonoBehaviour
{
    private IDamage _damage;

    public void OnTriggerEnter(Collider other)
    {
        _damage = other.gameObject.GetComponent<IDamage>();

        if (_damage != null)
        {
            _damage.Damage(6, 2f);
            Destroy(this.gameObject);
        }
    }
}
