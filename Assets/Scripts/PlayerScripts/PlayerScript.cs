using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerScript : MonoBehaviour, IDamage
{
    private float playerSpeed;
    public Rigidbody _rigidB;
    private float hSpeed;
    private float vSpeed;
    private int _playerHP;
    public Image _hpP;
    public int _MaxHP;
    public Text HPText;
    public Text KarmaHPText;
    public Text MaxHPText;
    public Text TextLV;
    public GameObject _GameOver;
    public GameObject _SpearBlock;
    public GameObject ImageItemHealths;
    public GameObject ObjectHPText;
    public GameObject ObjectKarmaHPText;
    private bool _gameover;
    public bool _noDamage;
    public int _LV;
    public AudioSource _ThemeBattle;
    public AudioSource _ThemeBattlePhase2;
    public AudioSource _ThemeGameOver;
    public SaveManager _saveManager;
    public AudioSource _DamageMusic;
    private float _groundDistance;
    private float _JumpTimer;
    private float _maxJumpTime;
    private bool _isjump;
    public bool _isBlue;
    public bool _isGreen;
    public UndyneMap UndyneMapGo;
    private int _scene;
    public GameObject _activeVideo;
    public bool blueDown;
    public bool blueUp;
    public bool blueRight;
    public bool blueLeft;
    public Image imageKarmaHP;
    public int karmaHP;
    public bool karmaeffect;
    private float karmaTime;
    private int karmatic;
    private bool iskarmatic;

    public int PlayerHP
    {
        get { return _playerHP; }
        set
        {
            _playerHP = Mathf.Clamp(value, 0, _MaxHP);

            if (_hpP != null)
            {
                _hpP.fillAmount = (float)_playerHP / _MaxHP;
            }

            if (HPText != null)
            {
                HPText.text = _playerHP.ToString();
            }

            if (MaxHPText != null)
            {
                MaxHPText.text = _MaxHP.ToString();
            }

            if (_playerHP <= 0 && _gameover == false)
            {
                Time.timeScale = 0.0f;

                iskarmatic = false;
                karmatic = 0;

                if (_GameOver != null)
                {
                    _gameover = true;
                    _GameOver.SetActive(true);

                    if (ImageItemHealths != null)
                    {
                        ImageItemHealths.SetActive(false);
                    }

                    if (_GameOver.activeSelf == true)
                    {
                        if (_ThemeGameOver != null && _ThemeBattle != null)
                        {
                            _ThemeBattle.Stop();

                            if (_ThemeBattlePhase2 != null)
                            {
                                _ThemeBattlePhase2.Stop();
                            }

                            _ThemeGameOver.Play();
                        }
                    }
                }
            }
        }
    }

    public void Awake()
    {
        _scene = SceneManager.GetActiveScene().buildIndex;

        if (_scene == 15)
        {
            playerSpeed = 7f;
            _maxJumpTime = 1.0f;
            Application.targetFrameRate = 60;
        }

        else
        {
            playerSpeed = 7f;
            _maxJumpTime = 1.3f;
        }

        if (_scene == 10)
        {
            playerSpeed = 0f;
            vSpeed = 0f;
            hSpeed = 0f;
        }

        if (_scene == 13 || _scene == 14 || _scene == 15)
        {
            vSpeed = 0f;
            hSpeed = 0f;
        }
    }

    public void Start()
    {
        _rigidB = GetComponent<Rigidbody>();
        _groundDistance = 0.6f;
        karmaTime = 1.0f;
        karmaHP = _MaxHP;
        karmatic = 0;
        
        if (KarmaHPText != null)
        {
            KarmaHPText.text = karmaHP.ToString();
        }
       
        if (ObjectHPText != null && ObjectKarmaHPText != null)
        {
            ObjectHPText.SetActive(true);
            ObjectKarmaHPText.SetActive(false);
        }

        if (_GameOver != null && _GameOver.activeSelf == false && _ThemeGameOver != null)
        {
            _ThemeGameOver.Stop();
        }

        if (_activeVideo != null && _activeVideo.activeSelf)
        {
            vSpeed = 0f;
            hSpeed = 0f;
        }

        if (TextLV != null)
        {
            SaveScript _data = _saveManager.LoadGame();
            if (_data != null)
            {
                TextLV.text = _data._LV.ToString();
            }

            else
            {
                TextLV.text = "1";
            }
        }
    }

    public void Update()
    {
        if ((_activeVideo != null && _activeVideo.activeSelf == false) && _scene == 15)
        {
            vSpeed = Input.GetAxis("Vertical") * playerSpeed;
            hSpeed = Input.GetAxis("Horizontal") * playerSpeed;
        }

        if (_isBlue == true || blueDown == true)
        {
            vSpeed = 0f;
            hSpeed = Input.GetAxis("Horizontal") * playerSpeed;
            PlayerRotMethod(0f, 0f, 0f);
        }

        if (blueUp)
        {
            vSpeed = 0f;
            hSpeed = Input.GetAxis("Horizontal") * playerSpeed;
            PlayerRotMethod(0f, 180f, 0f);
        }

        if (blueLeft)
        {
            vSpeed = Input.GetAxis("Vertical") * playerSpeed;
            hSpeed = 0f;
            PlayerRotMethod(0f, 90f, 0f);
        }

        if (blueRight)
        {
            vSpeed = Input.GetAxis("Vertical") * playerSpeed;
            hSpeed = 0f;
            PlayerRotMethod(0f, -90f, 0f);
        }

        else if (!blueDown && !blueUp && !blueLeft && !blueRight)
        {
            PlayerRotMethod(0f, 0f, 0f);
        }

        if (_isGreen == true && _SpearBlock != null)
        {
            hSpeed = 0f;
            vSpeed = 0f;
            transform.position = new Vector3(0, 0, 0);

            if (UndyneMapGo != null)
            {
                UndyneMapGo._mapGo = false;
            }

            if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
            {
                _IfRotMethod(0f, 90f, 0f);
            }

            if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
            {
                _IfRotMethod(0f, -90f, 0f);
            }

            if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
            {
                _IfRotMethod(0f, 180f, 0f);
            }

            if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
            {
                _IfRotMethod(0f, 0f, 0f);
            }
        }

        else
        {
            vSpeed = Input.GetAxis("Vertical") * playerSpeed;
            hSpeed = Input.GetAxis("Horizontal") * playerSpeed;
        }

        if (_isGreen == false && UndyneMapGo != null) 
        {
            UndyneMapGo._mapGo = true;
        }

        if (_GameOver != null)
        {
            if (_gameover == true)
            {
                if (Input.GetKeyDown(KeyCode.Z))
                {
                    _GameOver.SetActive(false);
                    _gameover = false;

                    if (_GameOver.activeSelf == false)
                    {
                        SceneManager.LoadScene(1);
                    }
                }
            }
        }


        RaycastHit _hit;

        if ((_isBlue || blueDown) && (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)))
        {
           if (Physics.Raycast(transform.position, -transform.forward, out _hit, _groundDistance, ~0, QueryTriggerInteraction.Ignore))
           {
                _rigidB.AddForce(transform.forward * 5f, ForceMode.Impulse);
                _isjump = true;
                _JumpTimer = 0f;
           }
        }

        if (_isBlue || blueDown)
        {
            if ((Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W)) && _isjump == true)
            {
                if (_JumpTimer < _maxJumpTime)
                {
                    _rigidB.AddForce(transform.forward * 33f * Time.deltaTime, ForceMode.VelocityChange);
                    _JumpTimer += Time.deltaTime;
                }

                else
                {
                    _isjump = false;
                }
            }

            else if (Input.GetKeyUp(KeyCode.UpArrow) || Input.GetKeyUp(KeyCode.W))
            {
                _isjump = false;
            }
        }

        if (blueUp)
        {
            if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyUp(KeyCode.S))
            {
                if (Physics.Raycast(transform.position, -transform.forward, out _hit, _groundDistance, ~0, QueryTriggerInteraction.Ignore))
                {
                    _rigidB.AddForce(transform.forward * 5f, ForceMode.Impulse);
                    _isjump = true;
                    _JumpTimer = 0f;
                }
            }

            if ((Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S)) && _isjump == true)
            {
                if (_JumpTimer < _maxJumpTime)
                {
                    _rigidB.AddForce(transform.forward * 33f * Time.deltaTime, ForceMode.VelocityChange);
                    _JumpTimer += Time.deltaTime;
                }

                else
                {
                    _isjump = false;
                }
            }

            else if (Input.GetKeyUp(KeyCode.DownArrow) || Input.GetKeyUp(KeyCode.S))
            {
                _isjump = false;
            }
        }

        if (blueLeft)
        {
            if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyUp(KeyCode.D))
            {
                if (Physics.Raycast(transform.position, -transform.forward, out _hit, _groundDistance, ~0, QueryTriggerInteraction.Ignore))
                {
                    _rigidB.AddForce(transform.forward * 5f, ForceMode.Impulse);
                    _isjump = true;
                    _JumpTimer = 0f;
                }
            }

            if ((Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) && _isjump == true)
            {
                if (_JumpTimer < _maxJumpTime)
                {
                    _rigidB.AddForce(transform.forward * 33f * Time.deltaTime, ForceMode.VelocityChange);
                    _JumpTimer += Time.deltaTime;
                }

                else
                {
                    _isjump = false;
                }
            }

            else if (Input.GetKeyUp(KeyCode.RightArrow) || Input.GetKeyUp(KeyCode.D))
            {
                _isjump = false;
            }
        }

        if (blueRight)
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyUp(KeyCode.A))
            {
                if (Physics.Raycast(transform.position, -transform.forward, out _hit, _groundDistance, ~0, QueryTriggerInteraction.Ignore))
                {
                    _rigidB.AddForce(transform.forward * 5f, ForceMode.Impulse);
                    _isjump = true;
                    _JumpTimer = 0f;
                }
            }

            if ((Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) && _isjump == true)
            {
                if (_JumpTimer < _maxJumpTime)
                {
                    _rigidB.AddForce(transform.forward * 33f * Time.deltaTime, ForceMode.VelocityChange);
                    _JumpTimer += Time.deltaTime;
                }

                else
                {
                    _isjump = false;
                }
            }

            else if (Input.GetKeyUp(KeyCode.LeftArrow) || Input.GetKeyUp(KeyCode.A))
            {
                _isjump = false;
            }
        }

        if (karmaeffect)
        {      
            if (karmaHP > PlayerHP)
            {
                karmaTime -= Time.deltaTime;

                if ((ObjectHPText != null && ObjectHPText.activeSelf) && (ObjectKarmaHPText != null && ObjectKarmaHPText.activeSelf == false))
                {
                    ObjectHPText.SetActive(false);
                    ObjectKarmaHPText.SetActive(true);
                }

                if (karmaTime <= 0.0f)
                {
                    karmaHP--;
                    
                    if (KarmaHPText != null)
                    {
                        KarmaHPText.text = karmaHP.ToString();
                    }

                    karmaTime = 1.0f;

                    if (imageKarmaHP != null)
                    {
                        imageKarmaHP.fillAmount = (float)karmaHP / _MaxHP;
                    }

                    if (iskarmatic)
                    {
                        karmatic--;

                        if (karmatic <= 0)
                        {
                            iskarmatic = false;
                            karmatic = 0;
                        }
                    }
                }
            }

            if (karmaHP <= PlayerHP)
            {
                karmaeffect = false;
                
                if ((ObjectHPText != null && ObjectHPText.activeSelf == false) && (ObjectKarmaHPText != null && ObjectKarmaHPText.activeSelf))
                {
                    ObjectHPText.SetActive(true);
                    ObjectKarmaHPText.SetActive(false);
                }
            }
        }

        if (karmaHP <= 1)
        {
            if ((ObjectHPText != null && ObjectHPText.activeSelf == false) && (ObjectKarmaHPText != null && ObjectKarmaHPText.activeSelf))
            {
                ObjectHPText.SetActive(true);
                ObjectKarmaHPText.SetActive(false);
            }
        }

        if (karmaHP <= PlayerHP && karmatic > 0)
        {
            karmatic = 0;
            iskarmatic = false;
        }
    }

    public void FixedUpdate()
    {
        if (_rigidB != null)
        {
            Vector3 HandV = (transform.right * hSpeed) + (transform.forward * vSpeed);
            Vector3 _HandV = (transform.forward * hSpeed) + (transform.right * vSpeed);

            if (_isBlue == true || blueDown == true)
            {
                _rigidB.AddForce(new Vector3(0f, 0f, -25f), ForceMode.Acceleration);
                _rigidB.linearVelocity = new Vector3(HandV.x, _rigidB.linearVelocity.y, _rigidB.linearVelocity.z);
            }

            else if (blueUp)
            {
                _rigidB.AddForce(new Vector3(0f, 0f, 25f), ForceMode.Acceleration);
                _rigidB.linearVelocity = new Vector3(-HandV.x, _rigidB.linearVelocity.y, _rigidB.linearVelocity.z);
            }

            else if (blueLeft)
            {
                _rigidB.AddForce(new Vector3(-25f, 0f, 0f), ForceMode.Acceleration);
                _rigidB.linearVelocity = new Vector3(_rigidB.linearVelocity.x, _rigidB.linearVelocity.y, -_HandV.z);
            }

            else if (blueRight)
            {
                _rigidB.AddForce(new Vector3(25f, 0f, 0f), ForceMode.Acceleration);
                _rigidB.linearVelocity = new Vector3(_rigidB.linearVelocity.x, _rigidB.linearVelocity.y, _HandV.z);
            }

            else if (_isGreen == true)
            {
                _rigidB.linearVelocity = Vector3.zero;
            }

            else
            {
                _rigidB.linearVelocity = new Vector3(HandV.x, _rigidB.linearVelocity.y, HandV.z);
            }
            
        }
    }

    public void Damage(int damage, float _timeNdamage)
    {
        if (_noDamage == true)
        {
            return;
        }

        if (_gameover)
        {
            return;
        }

        if (_scene == 15)
        {
            if (PlayerHP == 1)
            {
                karmaHP -= damage;
                
                if (KarmaHPText != null)
                {
                    KarmaHPText.text = karmaHP.ToString();
                }

                if ((ObjectHPText != null && ObjectHPText.activeSelf) && (ObjectKarmaHPText != null && ObjectKarmaHPText.activeSelf == false))
                {
                    ObjectHPText.SetActive(false);
                    ObjectKarmaHPText.SetActive(true);
                }

                iskarmatic = false;
                karmatic = 0;

                if (imageKarmaHP != null)
                {
                    imageKarmaHP.fillAmount = (float)karmaHP / _MaxHP;
                }

                if (karmaHP <= 1)
                {
                    PlayerHP -= damage;
                }
            }

            else
            {
                if (karmatic < _MaxHP && karmatic < 40)
                {
                    karmatic += damage;
                }

                if (karmatic >= 40)
                {
                    iskarmatic = true;
                }

                if (iskarmatic)
                {
                    karmaHP -= damage;
                    
                    if (KarmaHPText != null)
                    {
                        KarmaHPText.text = karmaHP.ToString();
                    }
                    
                    if (ObjectHPText != null && ObjectKarmaHPText != null)
                    {
                        ObjectHPText.SetActive(false);
                        ObjectKarmaHPText.SetActive(true);
                    }

                    PlayerHP -= damage;

                    if (imageKarmaHP != null)
                    {
                        imageKarmaHP.fillAmount = (float)karmaHP / _MaxHP;
                    }
                }
                
                else if (!iskarmatic)
                {
                    PlayerHP -= damage;
                }
            }
        }

        else
        {
           PlayerHP -= damage;
        }

        _DamageMusic.Play();

        if (_timeNdamage > 0)
        {
            StartCoroutine(INoDamage(_timeNdamage));
        }
    }

    private IEnumerator INoDamage(float noTimeDamge)
    {
        if (noTimeDamge > 0.0f)
        {
            _noDamage = true;
            yield return new WaitForSeconds(noTimeDamge);
            _noDamage = false;
        }

        else
        {
            _noDamage = false;
        }
    }

    private void _IfRotMethod(float _x, float _y, float _z)
    {
        _SpearBlock.transform.rotation = Quaternion.Euler(_x, _y, _z);
    }

    private void PlayerRotMethod(float _x, float _y, float _z)
    {
        this.gameObject.transform.rotation = Quaternion.Euler(_x, _y, _z);
    }
}