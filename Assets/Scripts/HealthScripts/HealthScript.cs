using UnityEngine;
using UnityEngine.UI;

public class HealthScript : MonoBehaviour
{
    protected int healthItem;
    protected float _timerHP;
    protected int _Item;
    public PlayerScript _player;
    public GameObject HealthImage;
    public Text HealthText;

    protected virtual void Start()
    {
        healthItem = 0;
        _Item = 8;

        if (HealthText != null)
        {
            HealthText.text = _Item.ToString();
        }
    }

    protected virtual void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            if (healthItem == 0)
            {
                healthItem++;
            }
        }
    }
}
