using UnityEngine;

public class OneBlueAttack : PapyrusBlueAttack
{
    public GameObject _blueBones;

    protected override void OnTriggerStay(Collider _other)
    {
        base.OnTriggerStay(_other);
        if (_isDamage == true && _blueBones == null)
        {
            _blueBones = null;
            Destroy(gameObject);
            _isDamage = false;
        }

        else if (_isDamage == true && _blueBones != null)
        {
            Destroy(_blueBones);
            _isDamage = false;
        }
    }
}