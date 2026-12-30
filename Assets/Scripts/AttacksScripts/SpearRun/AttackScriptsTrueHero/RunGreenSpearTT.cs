using UnityEngine;

public class RunGreenSpearTT : RunGreenSpeat
{
    public bool[] runingRedTT;
    public bool[] runingGreenTH;

    protected override void Start()
    {
        runingRedTT = new bool[3];
        runingGreenTH = new bool[2];

        runingRedTT[0] = false;
        runingRedTT[1] = false;
        runingRedTT[2] = false;

        runingGreenTH[0] = false;
        runingGreenTH[1] = false;

        if (_runGreen[0] == true)
        {
            _speedSpear = 15f;
        }

        else if (_runGreen[1] == true)
        {
            _speedSpear = 0f;
            runingGreenTH[0] = false;
        }

        else if (_runGreen[2] == true)
        {
            _speedSpear = 0f;
            runingGreenTH[1] = false;
        }

        if (_runRed[0] == true)
        {
            _speedSpear = 0f;
            runingRedTT[0] = false;
        }

        else if (_runRed[1] == true)
        {
            _speedSpear = 0f;
            runingRedTT[1] = false;
        }

        else if (_runRed[2] == true)
        {
            _speedSpear = 0f;
            runingRedTT[2] = false;
        }
    }

    protected override void Update()
    {
        if (runingRedTT[0] == true)
        {
            _speedSpear = 15f;
            DestroySpear();
            runingRedTT[0] = false;
        }

        else if (runingRedTT[1] == true)
        {
            _speedSpear = 15f;
            DestroySpear();
            runingRedTT[1] = false;
        }

        else if (runingRedTT[2] == true)
        {
            _speedSpear = 15f;
            DestroySpear();
            runingRedTT[2] = false;
        }

        if (_runGreen[1] == true && runingGreenTH[0] == true)
        {
            _speedSpear = 15f;
            DestroySpear();
            runingGreenTH[0] = false;
        }

        else if (_runGreen[2] == true && runingGreenTH[1] == true)
        {
            _speedSpear = 15f;
            DestroySpear();
            runingGreenTH[1] = false;
        }

        if (_runGreen[0] == true && _runGreen[1] == false && _runGreen[2] == false)
        {
            DestroySpear();
        }
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
    }

    private void DestroySpear()
    {
        Destroy(this.gameObject, 5f);
    }
}