using UnityEngine;

public class GreenSpear : MonoBehaviour
{
    private PlayerScript _player;
    private IDamage _greenAct;
    public bool _redSoul;
    public GameObject _greenBlock;
    public GameObject AttackSpears;
    public GameObject StaticSpearsTH;
    public RunUndyneSpear _spear;

    //True Hero Scripts:
    public UpSpears UpSpearsTH;
    public RightSpearsTH RightSpearsTH;
    public DownSpearsTH DownSpearsTH;
    public LeftSpearsTH LeftSpearsTH;
    public TwoAttackUpSpearsTH TwoUpSpearsTH;
    public TrueHeroMap MapTH;
    //End Scripts.


    public void Start()
    {
        if (_greenBlock != null)
        {
            _greenBlock.SetActive(false);
        }

        if (StaticSpearsTH != null)
        {
            StaticSpearsTH.SetActive(false);
        }

        if (AttackSpears != null)
        {
            AttackSpears.SetActive(false);
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        _greenAct = other.gameObject.GetComponent<IDamage>();

        if (_greenAct != null)
        {
            _player = other.gameObject.GetComponent<PlayerScript>();

            if (_player != null && _redSoul == false && _greenBlock != null)
            {
                if (_greenBlock.activeSelf == false)
                {
                    _greenBlock.SetActive(true);
                }

                if (_spear != null)
                {
                    _spear.run = true;
                }

                if (UpSpearsTH != null)
                {
                    UpSpearsTH.upRunSpears = true;
                }

                if (RightSpearsTH != null)
                {
                    RightSpearsTH.rightRunSpears = true;
                }

                if (DownSpearsTH != null)
                {
                    DownSpearsTH.downRunSpears = true;
                }

                if (LeftSpearsTH != null)
                {
                    LeftSpearsTH.leftRunSpears = true;
                }

                if (TwoUpSpearsTH != null)
                {
                    TwoUpSpearsTH.upSpearsRun = true;
                }

                if (MapTH != null)
                {
                    MapTH.runMapTH = false;
                    MapTH._isRun = false;
                }

                _player._isGreen = true;
                other.gameObject.GetComponent<Renderer>().material.color = Color.green;
            }

            else if (_redSoul == true && _greenBlock != null && _player != null)
            {
                if (_greenBlock.activeSelf == true)
                {
                    _greenBlock.SetActive(false);
                }

                if (AttackSpears != null)
                {
                    AttackSpears.SetActive(true);
                }

                if (MapTH != null)
                {
                    MapTH.runMapTH = true;
                    MapTH._isRun = true;
                }

                if (StaticSpearsTH != null)
                {
                    StaticSpearsTH.SetActive(true);
                }

                _player._isGreen = false;
                other.gameObject.GetComponent<Renderer>().material.color = Color.red;
            }
        }
    }
}