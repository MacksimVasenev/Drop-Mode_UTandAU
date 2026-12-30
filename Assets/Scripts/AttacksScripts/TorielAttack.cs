using UnityEngine;

public class TorielAttack : MonoBehaviour
{
    private IDamage _torielAttack;

    public void OnTriggerEnter(Collider other)
    {
        _torielAttack = other.gameObject.GetComponent<IDamage>();

        if (_torielAttack != null)
        {
            _torielAttack.Damage(4, 3.0f);
            Destroy(gameObject);
        }
    }
}