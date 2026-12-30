using UnityEngine;

public class HelpImage : MonoBehaviour
{
    public GameObject Help_image;
    public AudioSource BattleTheme;

    public void Start()
    {
        Time.timeScale = 0.0f;
    }

    public void _ButtonPonyatno()
    {
       if (Help_image != null && BattleTheme != null)
       {
            Help_image.SetActive(false);
            Time.timeScale = 1.0f;
            BattleTheme.Play();
       }
    }
}
