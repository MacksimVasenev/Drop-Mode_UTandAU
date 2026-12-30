using UnityEngine;

public class VictorinaButtonRoundII : VictorinaButton
{
    public VictorinaButton _origButton;
    public GameObject ObjectTextTimer;
    private bool _voprosI;
    private bool _voprosII;
    public bool _startVopros;
    private bool endVictorina;
    public TriggerExitVictorina exitTrigger;

    protected override void Start()
    {
        _timer = 30f;
        _voprosI = true;
        stopTimer = false;
        endVictorina = false;
        _startVopros = false;

        if (_player != null)
        {
            _victorinaDamage = _player.GetComponent<IDamage>();
        }
    }

    protected override void Update()
    {
        if (_origButton.voprosII == false && _startVopros == true)
        {
            if (Input.GetKeyDown(KeyCode.Z) && _voprosI == true)
            {
                dialoges[0].SetActive(true);

                if (dialoges[0].activeSelf == true)
                {
                    numberObject[0].SetActive(true);

                    if (_origButton.dialoges[3].activeSelf == true || _origButton.dialoges[4].activeSelf == true)
                    {
                        _origButton.dialoges[3].SetActive(false);
                        _origButton.dialoges[4].SetActive(false);
                    }
                }

                if (_voprosI == true)
                {
                   _voprosI = false;
                   _voprosII = true;
                }
            }

            if (numberObject[0].activeSelf == true)
            {
                TimerMethod();

                if (_timer <= 0.0f)
                {
                    DialogeActive(dialoges[0], false, dialoges[1], true);
                }

                if (podskazkaText != null)
                {
                    podskazkaText.text = "(Подсказка: B)";
                }
            }

            if (dialoges[4].activeSelf == true)
            {
                DialogeActive(numberObject[0], false, numberObject[1], true);
            }

            if (numberObject[1].activeSelf == true)
            {
                _timer = 30.0f;
                timerText.text = "  ";

                if (podskazkaText != null)
                {
                    podskazkaText.text = "(Пожалуйста не отвечай!)";
                }
            }

            if ((dialoges[2] != null && dialoges[2].activeSelf == true) || (dialoges[3] != null && dialoges[3].activeSelf == true))
            {
                if (Input.GetKeyDown(KeyCode.Z) && _voprosII == true)
                {
                    if (_voprosII == true && dialoges[0].activeSelf != true)
                    {
                        DialogeActive(dialoges[2], false, dialoges[4], true);
                        DialogeActive(dialoges[3], false, dialoges[4], true);
                        _voprosII = false;
                    }

                    else if (dialoges[4].activeSelf == true & _voprosII != false)
                    {
                        numberObject[1].SetActive(true);
                    }
                }
            }

            if ((dialoges[5] != null && dialoges[5].activeSelf == true) || (dialoges[6] != null && dialoges[6].activeSelf == true))
            {
                if (_voprosII == false)
                {
                    DialogeMettaton(dialoges[5], false, dialoges[7], true);
                    DialogeMettaton(dialoges[6], false, dialoges[7], true);
                    endVictorina = true;
                }
            }

            else if (endVictorina == true)
            {
                DialogeMettaton(dialoges[7], false, dialoges[8], true);
                
                if (dialoges[8].activeSelf == true)
                {
                    exitTrigger._goTrigger = true;
                }
            }

            if (dialoges[1] != null && dialoges[1].activeSelf == true)
            {
                if (stopTimer == false)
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
                            DialogeActive(dialoges[1], false, dialoges[4], true);
                            voprosII = false;
                        }
                    }
                }
            }

            if (ObjectTextTimer != null)
            {
                if (ObjectTextTimer.activeSelf == true)
                {
                    if (stopTimer == true)
                    {
                        ObjectTextTimer.SetActive(false);

                        if (podskazkaText != null)
                        {
                            podskazkaText.text = "  ";
                        }
                    }
                }
            }
        }
    }

    public override void VariantA()
    {
        FalseVariant(dialoges[0], dialoges[3], numberObject[0]);

        if (dialoges[4].activeSelf == true)
        {
            DialogeActive(dialoges[4], false, dialoges[5], true);
            numberObject[1].SetActive(false);
            stopTimer = true;
        }
        
        if (stopTimer == false)
        {
            _timer = 30.0f;
        }
    }

    public override void VariantB()
    {
        FalseVariantRoundII(dialoges[4], dialoges[6], numberObject[1]);

        if (dialoges[0].activeSelf == true && numberObject[0].activeSelf == true)
        {
            DialogeActive(dialoges[0], false, dialoges[2], true);
            numberObject[0].SetActive(false);
        }

        if (stopTimer == false)
        {
            _timer = 30.0f;
        }
    }

    public override void VariantC()
    {
        FalseVariant(dialoges[0], dialoges[3], numberObject[0]);
        FalseVariantRoundII(dialoges[4], dialoges[6], numberObject[1]);

        if (stopTimer == false)
        {
            _timer = 30.0f;
        }
    }

    public override void VariantD()
    {
        FalseVariant(dialoges[0], dialoges[3], numberObject[0]);
        FalseVariantRoundII(dialoges[4], dialoges[6], numberObject[1]);

        if (stopTimer == false)
        {
            _timer = 30.0f;
        }
    }

    private void FalseVariantRoundII(GameObject _dialogeI, GameObject _dialogeII, GameObject _number)
    {
        if (_dialogeI.activeSelf == true)
        {
            DialogeActive(_dialogeI, false, _dialogeII, true);
            _number.SetActive(false);
            stopTimer = true;

            if (_victorinaDamage != null)
            {
                _victorinaDamage.Damage(5, 0.0f);
            }
        }
    }

    private void DialogeMettaton(GameObject _dialogI, bool _activeI, GameObject _dialogII, bool _activeII)
    {
        if (Input.GetKeyDown(KeyCode.Z))
        {
            if (_dialogI.activeSelf == true)
            {
                DialogeActive(_dialogI, _activeI, _dialogII, _activeII);
            }
        }
    }
}