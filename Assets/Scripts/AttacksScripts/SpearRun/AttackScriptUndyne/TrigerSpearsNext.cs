using UnityEngine;

public class TrigerSpearsNext : MonoBehaviour
{
    public UndyneRuningSpear[] _spearsNext;
    public DownRunSpear[] _downSpearNext;
    public ActSlowedSpear _upSlowedSpearNext;
    public RunGreenSpeat _greenSpearRun;
    private IDamage _triggerPlayer;

    public void OnTriggerEnter(Collider other)
    {
        _triggerPlayer = other.gameObject.GetComponent<IDamage>();

        if (_spearsNext == null)
        {
            _spearsNext = null;
        }

        else if (_triggerPlayer != null && _spearsNext != null && (_spearsNext.Length > 0 || _spearsNext.Length >= 1))
        { 
           if (_spearsNext.Length != 0)
           {
                _spearsNext[0]._runSpears = true;
                _spearsNext[1]._runSpears = true;
           }
        }

        else if (_triggerPlayer != null && _downSpearNext != null && (_downSpearNext.Length > 0 || _downSpearNext.Length >=1))
        {
            _downSpearNext[0]._spersrun = true;
        }

        else if (_upSlowedSpearNext != null && _triggerPlayer != null)
        {
            _upSlowedSpearNext._UslowedSpears = true;
            _upSlowedSpearNext._RslowedSpears = true;
            _upSlowedSpearNext._LslowedSpears = true;
        }

        else if (_greenSpearRun != null && _triggerPlayer != null)
        {
            _greenSpearRun.runingRed = true;
        }
    }
}