using UnityEngine;
using UnityEngine.UI;

public class MainLVScript : MonoBehaviour
{
    public SaveManager _savingMan;
    public Text _textLV;

    public void Start()
    {
        SaveScript data = _savingMan.LoadGame();

        if (data != null)
        {
            _textLV.text = data._LV.ToString();
        }

        else
        {
            _textLV.text = "1";
        }
    }
}