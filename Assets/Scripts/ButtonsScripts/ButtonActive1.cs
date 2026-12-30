using UnityEngine;

public class ButtonActive1 : MonoBehaviour, ButtonActive
{
    public void _ButtonUnActive1()
    {
        gameObject.SetActive(false);
    }

    public void _ButtonActive1()
    {
        gameObject.SetActive(true);
    }
}