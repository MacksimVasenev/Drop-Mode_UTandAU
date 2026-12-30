using UnityEngine;

public class StayTrigger : MonoBehaviour
{
    private IExit triggerExitScene;

    public void OnTriggerEnter(Collider other)
    {
        triggerExitScene = other.gameObject.GetComponent<IExit>();

        if (triggerExitScene != null)
        {
            triggerExitScene.IMethodScene();
        }
    }
}