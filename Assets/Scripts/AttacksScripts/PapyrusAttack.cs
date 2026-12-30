using UnityEngine;

public class PapyrusAttack : MonoBehaviour
{
    private IDamage _papyrusAttack;
    public GameObject Bones;

    public void OnTriggerEnter(Collider other)
    {
        _papyrusAttack = other.gameObject.GetComponent<IDamage>();

        if (_papyrusAttack != null)
        {
            _papyrusAttack.Damage(3, 2f);
            
        }

        if (Bones == null)
        {
            Bones = null;
            Destroy(gameObject);
        }

        if (Bones != null)
        {
            Destroy(Bones);
        }
    }
}