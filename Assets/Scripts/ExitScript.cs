using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitScript : MonoBehaviour, IExit
{
    private IExit triggerExit;

    public void OnTriggerEnter(Collider other)
    {
        triggerExit = this.gameObject.GetComponent<IExit>();

        if (triggerExit != null)
        {
            IMethodScene();
        }
    }
    
    public void IMethodScene()
    {
        SceneManager.LoadScene(0);
    }
}