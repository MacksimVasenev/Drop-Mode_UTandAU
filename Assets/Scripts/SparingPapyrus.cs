using UnityEngine;

public class SparingPapyrus : MonoBehaviour
{
    public GameObject _imageSpare;

    public void Start()
    {
        _imageSpare.SetActive(false);
    }

    public void OnTriggerEnter(Collider _other)
    {
        if (_imageSpare != null && _imageSpare.activeSelf == false)
        {
            _imageSpare.SetActive(true);
        }
    }
}