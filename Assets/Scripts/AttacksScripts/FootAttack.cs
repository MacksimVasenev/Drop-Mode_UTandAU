using UnityEngine;

public class FootAttack : MonoBehaviour
{
    private IDamage _damageThisPlayer;

    public void OnTriggerEnter(Collider other)
    {
        _damageThisPlayer = other.gameObject.GetComponent<IDamage>();

        if (_damageThisPlayer != null)
        {
            _damageThisPlayer.Damage(8, 2f);
            Destroy(this.gameObject);
        }
    }
}