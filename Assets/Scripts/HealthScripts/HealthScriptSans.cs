using UnityEngine;

public class HealthScriptSans : HealthScript
{
    protected override void Start()
    {
        base.Start();
        _timerHP = 0.0f;
    }

    protected override void Update()
    {
        base.Update();

        if (HealthImage != null && HealthImage.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.C) && _timerHP <= 0.0f)
            {
                switch (healthItem)
                {
                    case 1:
                        HeroLegendaryHealthMethod();
                        break;
                    case 2:
                        HeroLegendaryHealthMethod();
                        break;
                    case 3:
                        PieceSnowMan();
                        break;
                    case 4:
                        PieceSnowMan();
                        break;
                    case 5:
                        PieceSnowMan();
                        break;
                    case 6:
                        _player.PlayerHP += 60;
                        _player.karmaHP += 60;
                        healthItem++;
                        _Item--;
                        _ImageUpdate();
                        break;
                    case 7:
                        _player.PlayerHP += 90;
                        _player.karmaHP += 90;
                        healthItem++;
                        _Item--;
                        _ImageUpdate();
                        break;
                    case 8:
                        _player.PlayerHP += 92;
                        _player.karmaHP += 92;
                        healthItem++;
                        _Item--;
                        _ImageUpdate();

                        if (HealthImage != null && HealthImage.activeSelf)
                        {
                            HealthImage.SetActive(false);
                        }
                        break;
                }

                if (_player != null)
                {
                    if (_player.PlayerHP > _player._MaxHP)
                    {
                        _player.PlayerHP = _player._MaxHP;
                    }

                    if (_player.karmaHP > _player._MaxHP)
                    {
                        _player.karmaHP = _player._MaxHP;
                    }

                    if (_player.imageKarmaHP != null)
                    {
                        _player.imageKarmaHP.fillAmount = (float)_player.karmaHP / _player._MaxHP;
                    }

                    if (_player.KarmaHPText != null)
                    {
                        _player.KarmaHPText.text = _player.karmaHP.ToString();
                    }
                }

                _timerHP = 5.0f;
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
    }

    private void HeroLegendaryHealthMethod()
    {
        _player.PlayerHP += 40;
        _player.karmaHP += 40;
        healthItem++;
        _Item--;
        _ImageUpdate();
    }

    private void PieceSnowMan()
    {
        _player.PlayerHP += 45;
        _player.karmaHP += 45;
        healthItem++;
        _Item--;
        _ImageUpdate();
    }

    private void _ImageUpdate()
    {
        if (HealthText != null)
        {
            HealthText.text = _Item.ToString();
        }
    }
}