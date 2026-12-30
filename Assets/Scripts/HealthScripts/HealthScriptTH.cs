using UnityEngine;

public class HealthScriptTH : HealthScript
{
    protected override void Start()
    {
        base.Start();
        _timerHP = 5.0f;
    }

    protected override void Update()
    {
        base.Update();

        if (Input.GetKeyDown(KeyCode.C) && _timerHP <= 0.0f)
        {
            switch (healthItem)
            {
                case 1:
                    _player.PlayerHP += 21;
                    healthItem++;
                    _Item--;

                    if (HealthText != null)
                    {
                        HealthText.text = _Item.ToString();
                    }
                    break;
                case 2:
                    _player.PlayerHP += 21;
                    healthItem++;
                    _Item--;

                    if (HealthText != null)
                    {
                        HealthText.text = _Item.ToString();
                    }
                    break;
                case 3:
                    HealthMethod();
                    break;
                case 4:
                    HealthMethod();
                    break;
                case 5:
                    HealthMethod();
                    break;
                case 6:
                    HealthMethod();
                    break;
                case 7:
                    HealthMethod();
                    break;
                case 8:
                    _player.PlayerHP += 35;
                    healthItem++;
                    _Item--;

                    if (HealthText != null)
                    {
                        HealthText.text = _Item.ToString();
                    }

                    if (HealthImage != null)
                    {
                        HealthImage.SetActive(false);
                    }
                    break;
            }
            _timerHP = 5.0f;

            if (_player.PlayerHP > _player._MaxHP)
            {
                _player.PlayerHP = _player._MaxHP;
            }
        }

        if (_timerHP > 0.0f)
        {
            _timerHP -= 1.0f * Time.deltaTime;
            if (_timerHP <= 0.0f)
            {
                _timerHP = 0.0f;
            }
        }
    }

    private void HealthMethod()
    {
        _player.PlayerHP += 25;
        healthItem++;
        _Item--;

        if (HealthText != null)
        {
            HealthText.text = _Item.ToString();
        }
    }
}