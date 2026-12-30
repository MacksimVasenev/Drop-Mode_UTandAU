using UnityEngine;

public class ActiveImageSans : MonoBehaviour
{
    public GameObject _GameOverImage;
    public GameObject SansImapePhase1;
    public GameObject SansImapePhase1_5;
    public GameObject SansImapePhase2;
    public bool Phase1;
    public bool Phase1_5;
    public bool Phase2;

    public void Start()
    {
        Phase1 = false;
        Phase1_5 = false;
        Phase2 = false;
    }

    public void Update()
    {
        MethodActive(ref Phase1, SansImapePhase1);

        MethodActive(ref Phase1_5, SansImapePhase1_5);

        MethodActive(ref Phase2, SansImapePhase2);

        if (_GameOverImage != null && _GameOverImage.activeSelf)
        {
            MethodUnActive(SansImapePhase1);

            MethodUnActive(SansImapePhase1_5);

            MethodUnActive(SansImapePhase2);
        }
    }

    private void MethodActive(ref bool Phase, GameObject ImagePhase)
    {
        if (ImagePhase != null)
        {
            if (Phase && ImagePhase.activeSelf == false)
            {
                ImagePhase.SetActive(true);
            }

            else if (!Phase && ImagePhase.activeSelf)
            {
                ImagePhase.SetActive(false);
            }
        }
    }

    private void MethodUnActive(GameObject _ImagePhase)
    {
        if (_ImagePhase != null && _ImagePhase.activeSelf)
        {
            _ImagePhase.SetActive(false);
        }
    }
}