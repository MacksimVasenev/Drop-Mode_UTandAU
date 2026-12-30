using UnityEngine;

public class PapyrusBlueAttack : MonoBehaviour
{
    protected IDamage _papyrusBlueAttack;
    private PlayerScript _player;
    protected bool _isDamage = false;
    private Vector3 _horizontaleVel;

    protected void OnTriggerEnter(Collider other)
    {
      _papyrusBlueAttack = other.gameObject.GetComponent<IDamage>();
      _player = other.gameObject.GetComponent<PlayerScript>();   
    }

    protected virtual void OnTriggerStay(Collider _other)
    {
       if (_papyrusBlueAttack != null && _player != null)
       {
          _horizontaleVel = new Vector3(_player._rigidB.linearVelocity.x, 0, _player._rigidB.linearVelocity.z);

          if (_horizontaleVel.magnitude > 0.1f && _player._noDamage == false)
          {
             _papyrusBlueAttack.Damage(3, 2f);
             _isDamage = true;
          }
       }
    }
}