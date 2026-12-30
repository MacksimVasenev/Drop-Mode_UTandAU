using UnityEngine;

public class SansDialogs : MonoBehaviour
{
    public GameObject[] DialogeObj;
    public TriggerExitLC _TriggerExitLC;

    public void Start()
    {
        DialogeObj[0].SetActive(true);
    }

    public void Update()
    {
       if (Input.GetKeyDown(KeyCode.Z) && DialogeObj[0].activeSelf)
       {
            _IfDialogsMethod(DialogeObj[0], DialogeObj[1]);
       }

       else if (Input.GetKeyDown(KeyCode.Z) && DialogeObj[1].activeSelf)
       {
            _IfDialogsMethod(DialogeObj[1], DialogeObj[2]);
       }

       else if (Input.GetKeyDown(KeyCode.Z) && DialogeObj[2].activeSelf)
       {
            _IfDialogsMethod(DialogeObj[2], DialogeObj[3]);
       }

       else if (Input.GetKeyDown(KeyCode.Z) && DialogeObj[3].activeSelf)
       {
            _IfDialogsMethod(DialogeObj[3], DialogeObj[4]);
       }

       else if (Input.GetKeyDown(KeyCode.Z) && DialogeObj[4].activeSelf)
       {
            _IfDialogsMethod(DialogeObj[4], DialogeObj[5]);
       }

       else if (Input.GetKeyDown(KeyCode.Z) && DialogeObj[5].activeSelf)
       {
            _IfDialogsMethod(DialogeObj[5], DialogeObj[6]);
       }

       else if (Input.GetKeyDown(KeyCode.Z) && DialogeObj[6].activeSelf)
       {
            _IfDialogsMethod(DialogeObj[6], DialogeObj[7]);
       }

       else if (Input.GetKeyDown(KeyCode.Z) && DialogeObj[7].activeSelf)
       {
            DialogeObj[7].SetActive(false);
            _TriggerExitLC._goTrigger = true;
       }
    }

    private void _IfDialogsMethod(GameObject _dialoge1, GameObject _dialoge2)
    {
        _dialoge1.SetActive(false);
        _dialoge2.SetActive(true);
    }
}