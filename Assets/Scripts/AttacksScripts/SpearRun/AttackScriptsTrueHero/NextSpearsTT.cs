using UnityEngine;

public class NextSpearsTT : MonoBehaviour
{
    public RunGreenSpearTT _runSpearGreen;
    public GameObject[] _RedTriggerBox;
    public GameObject[] _GreenTriggerBox;
    public GameObject Trigger_SlowedAttackLeft;
    public GameObject Trigger_SlowedAttackRight;
    public GameObject Trigger_SlowedAttackDown;
    public GameObject Trigger_SlowedAttackUp;
    private IDamage _playerTrigger;

    //Attack Scripts:
    public LeftSpearsTH _leftSpearsTH;
    public RightSpearsTH _rightSpearsTH;
    public DownSpearsTH _downSpearsTH;
    public TwoAttackUpSpearsTH _upSpearsTH;
    //End Scripts.

    public void OnTriggerEnter(Collider other)
    {
       _playerTrigger = other.gameObject.GetComponent<IDamage>();

       if (_playerTrigger != null)
       {
            if (_runSpearGreen != null)
            {
                if (_RedTriggerBox[0] != null)
                {
                    _runSpearGreen.runingRedTT[0] = true;
                }

                else if (_RedTriggerBox[1] != null)
                {
                    _runSpearGreen.runingRedTT[1] = true;
                }

                else if (_RedTriggerBox[2] != null)
                {
                    _runSpearGreen.runingRedTT[2] = true;
                }

                else
                {
                    if (_GreenTriggerBox[0] != null)
                    {
                        _runSpearGreen.runingGreenTH[0] = true;
                    }

                    else if (_GreenTriggerBox[1] != null)
                    {
                        _runSpearGreen.runingGreenTH[1] = true;
                    }
                }
            }

            else
            {
                if (_leftSpearsTH != null)
                { 
                    if (Trigger_SlowedAttackLeft != null)
                    {
                        _leftSpearsTH.slowedleftRunSpears = true;
                    }

                    else
                    {
                        _leftSpearsTH.IIleftRunSpears = true;
                    }
                }

                if (_rightSpearsTH != null)
                { 
                    if (Trigger_SlowedAttackRight != null)
                    {
                        _rightSpearsTH.slowedRightRunSpears = true;
                    }

                    else
                    {
                        _rightSpearsTH.IIrightRunSpears = true;
                    }
                }

                if (_downSpearsTH != null)
                {
                    if (Trigger_SlowedAttackDown != null)
                    {
                        _downSpearsTH.slowedRunSpears = true;
                    }
                }

                if (_upSpearsTH != null)
                {
                    if (Trigger_SlowedAttackUp != null)
                    {
                        _upSpearsTH.slowedUpRunSpears = true;
                    }
                }
            }
        }
    }
}