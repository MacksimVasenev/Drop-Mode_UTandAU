using UnityEngine;
using UnityEngine.UI;

public class VictorinaButton : MonoBehaviour
{
    public GameObject[] numberObject;
    public GameObject[] dialoges;
    public Text timerText;
    protected float _timer;
    public GameObject _player;
    protected IDamage _victorinaDamage;
    public Text podskazkaText;
    public bool voprosI;
    public bool voprosII;
    protected bool stopTimer;
    public VictorinaButtonRoundII _victorinaII;

    protected virtual void Start()
    {
        dialoges[0].SetActive(true);
        _timer = 30.0f;
        voprosII = true;
        stopTimer = false;

        if (_player != null)
        {
            _victorinaDamage = _player.GetComponent<IDamage>();
        }
    }

    protected virtual void Update()
    {
        if (voprosII == true)
        {
            if (Input.GetKeyDown(KeyCode.Z) && dialoges[0] != null)
            {
                if (dialoges[0].activeSelf == true)
                {
                    DialogeActive(dialoges[0], false, dialoges[1], true);
                }

                if (dialoges[1].activeSelf == true)
                {
                    voprosI = true;
                    numberObject[0].SetActive(true);
                }
            }

            //Варианты ответов
            if (numberObject[0].activeSelf == true)
            {
                TimerMethod();

                //Сообщаем об оконачании времени
                if (_timer <= 0.0f)
                {
                    DialogeActive(dialoges[1], false, dialoges[5], true);
                }

                if (podskazkaText != null)
                {
                    podskazkaText.text = "(Подсказка: D)";
                }
            }

            if (dialoges[2].activeSelf == true)
            {
                DialogeActive(numberObject[0], false, numberObject[1], true);
                voprosI = false;
            }

            if (numberObject[1].activeSelf == true)
            {
                TimerMethod();

                if (_timer <= 0.0f)
                {
                    DialogeActive(dialoges[2], false, dialoges[5], true);
                }

                if (podskazkaText != null)
                {
                    podskazkaText.text = "(Подсказка: C)";
                }
            }

            //Выводим правильно ответил игрок или нет
            if ((dialoges[3] != null && dialoges[3].activeSelf == true) || (dialoges[4] != null && dialoges[4].activeSelf == true))
            {
                if (Input.GetKeyDown(KeyCode.Z))
                {
                    DialogeActive(dialoges[3], false, dialoges[2], true);
                    DialogeActive(dialoges[4], false, dialoges[2], true);
                    
                    if (dialoges[2].activeSelf == true & voprosII != false)
                    {
                        numberObject[1].SetActive(true);
                    }
                }

            }

            //Меняем вопрос после исхода времени
            if (dialoges[5] != null && dialoges[5].activeSelf == true)
            {
                _timer = 30.0f;

                if (numberObject[0].activeSelf == true)
                {
                    numberObject[0].SetActive(false);
                }

                else if (numberObject[1].activeSelf == true)
                {
                    numberObject[1].SetActive(false);
                }

                if (Input.GetKeyDown(KeyCode.Z))
                {
                    if (voprosII != false)
                    {
                        DialogeActive(dialoges[5], false, dialoges[2], true);
                    }

                    if (voprosI == false)
                    {
                        voprosII = false;
                        _victorinaII._startVopros = true;
                    }
                }
            }
        }
    }

    public virtual void VariantA()
    {
        FalseVariant(dialoges[1], dialoges[4], numberObject[0]);

        if (dialoges[2].activeSelf == true)
        {
            FalseVariant(dialoges[2], dialoges[4], numberObject[1]);
            voprosII = false;
            _victorinaII._startVopros = true;
        }
        _timer = 30.0f;
    }

    public virtual void VariantB()
    {
        FalseVariant(dialoges[1], dialoges[4], numberObject[0]);

        if (dialoges[2].activeSelf == true)
        {
            FalseVariant(dialoges[2], dialoges[4], numberObject[1]);
            voprosII = false;
            _victorinaII._startVopros = true;
        }
        _timer = 30f;
    }

    public virtual void VariantC()
    {
        FalseVariant(dialoges[1], dialoges[4], numberObject[0]);

        if (dialoges[2].activeSelf == true)
        {
            DialogeActive(dialoges[2], false, dialoges[3], true);
            numberObject[1].SetActive(false);
            voprosII = false;
            _victorinaII._startVopros = true;
        }
        _timer = 30f;
    }

    public virtual void VariantD()
    {
        if (dialoges[1].activeSelf == true)
        {
            DialogeActive(dialoges[1], false, dialoges[3], true);
            numberObject[0].SetActive(false);
        }

        if (dialoges[2].activeSelf == true)
        {
            FalseVariant(dialoges[2], dialoges[4], numberObject[1]);
            voprosII = false;
            _victorinaII._startVopros = true;
        }
        _timer = 30.0f;
    }

    protected void DialogeActive(GameObject oneDialoge, bool one, GameObject twoDialoge, bool two)
    {
        oneDialoge.SetActive(one);
        twoDialoge.SetActive(two);
    }

    protected void TimerMethod()
    {
        timerText.text = ((int)_timer).ToString();

        if (stopTimer == true)
        {
            return;
        }

        if (_timer > 0.0f)
        {
            _timer -= 1.0f * Time.deltaTime;

            if (_timer <= 0.0f)
            {
                if (_victorinaDamage != null)
                {
                    _victorinaDamage.Damage(5, 0.0f);
                }
            }
        }

        else
        {
            _timer = 30.0f;
        }
    }

    protected void FalseVariant(GameObject dialogeI, GameObject dialogeII, GameObject number)
    {
        if (dialogeI.activeSelf == true)
        {
            DialogeActive(dialogeI, false, dialogeII, true);
            number.SetActive(false);

            if (_victorinaDamage != null)
            {
                _victorinaDamage.Damage(5, 0.0f);
            }
        }
    }
}