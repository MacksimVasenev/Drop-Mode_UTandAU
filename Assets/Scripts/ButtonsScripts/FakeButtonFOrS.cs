using UnityEngine;

public class FakeButtonFOrS : MonoBehaviour
{
    public ActiveImageSans _PhaseSans;
    public ActiveTeleportImage _TeleporImage;
    public BoneDownAttackGo _BoneAttackIP2;
    public BoneDownAttackGo _BoneAttackIIP2;
    public AudioSource _MegalovaniaPhase2;
    public GameObject _FakeFight;
    public GameObject _FakeSpare;
    public GameObject _SpareSans;
    public GameObject _MissTextObj;
    public GameObject _BoneZone;
    public GameObject _Object1;
    public GameObject _Object2;
    public GameObject _ImageItemObj;
    public GameObject Player;
    public bool _isActiveMiss;
    private PlayerScript _player;
    private float _scipPlayTime;
    private bool _isScip;
    private float _unActiveMiss;
    private float _timeBoneZone;
    private bool _isTime;
    private bool _isDeadTime;

    public void Start()
    {
        _scipPlayTime = 87.9f;
        _isScip = true;
        _unActiveMiss = 1.0f;
        _timeBoneZone = 1.5f;
        _isTime = false;
        _isDeadTime = false;

        _player = Player.GetComponent<PlayerScript>();
    }

    public void Update()
    {
        if (_isTime)
        {
            _unActiveMiss -= Time.deltaTime;

            if (_unActiveMiss <= 0.0f)
            {
                if (_MissTextObj != null)
                {
                    _MissTextObj.SetActive(false);
                }

                if (_TeleporImage != null)
                {
                    _TeleporImage._isActive = true;
                }

                if (_BoneAttackIP2 != null && _BoneAttackIIP2 != null)
                {
                    _BoneAttackIP2.goDownAttack = true;
                    _BoneAttackIIP2.goDownAttack = true;
                }

                _unActiveMiss = 0.0f;
                _isTime = false;
            }
        }

        else if (_isDeadTime)
        {
            _timeBoneZone -= 1 * Time.deltaTime;

            if (_timeBoneZone <= 0.0f)
            {
                if (_BoneZone != null)
                {
                    _BoneZone.SetActive(true);
                }
                _timeBoneZone = 0.0f;
                _isDeadTime = false;
            }
        }
    }

    public void FakeSpareButton()
    {
        if (Player != null)
        {
            if (_player != null)
            {
                Player.transform.position = new Vector3(0.0f, 0.0f, 0.0f);
                _player.blueDown = false;
                Player.GetComponent<Renderer>().material.color = Color.red;

                if (_Object1 != null && _Object2 != null)
                {
                    _Object1.transform.position = new Vector3(10.0f, _Object1.transform.position.y, 0.0f);
                    _Object2.transform.position = new Vector3(-10.0f, _Object1.transform.position.y, 0.0f);
                }

                if (_ImageItemObj != null && _ImageItemObj.activeSelf)
                {
                    _ImageItemObj.SetActive(false);
                }

                if (_BoneZone != null)
                {
                    _isDeadTime = true;
                }
            }
        }

        MethodUnActiveObject();
    }

    public void FakeFightButton()
    {
        if (_PhaseSans != null)
        {
            _PhaseSans.Phase2 = true;
        }

        if (_MegalovaniaPhase2 != null)
        {
            if (_isScip)
            {
                _MegalovaniaPhase2.time = _scipPlayTime;
                _isScip = false;
            }
            _MegalovaniaPhase2.Play();
        }

        if (_ImageItemObj != null)
        {
            _ImageItemObj.SetActive(true);
        }

        if (_MissTextObj != null)
        {
            _MissTextObj.SetActive(true);
            _isActiveMiss = true;
            _isTime = true;
        }

        MethodUnActiveObject();
    }

    private void MethodUnActiveObject()
    {
        if (_FakeFight != null && _FakeSpare != null)
        {
            _FakeFight.SetActive(false);
            _FakeSpare.SetActive(false);
        }

        if (_SpareSans != null)
        {
            _SpareSans.SetActive(false);
        }
        Time.timeScale = 1f;
    }
}