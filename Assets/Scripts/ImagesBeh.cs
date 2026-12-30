using UnityEngine;

public class ImagesBeh : MonoBehaviour
{
    public GameObject[] _ScrollImage;

    public void Update()
    {
        if (_ScrollImage[0].activeSelf == false)
        {
            _ScrollImage[1].SetActive(false);
            _ScrollImage[2].SetActive(false);
        }

        else
        {
            _ScrollImage[1].SetActive(true);
            _ScrollImage[2].SetActive(true);
        }
    }
}