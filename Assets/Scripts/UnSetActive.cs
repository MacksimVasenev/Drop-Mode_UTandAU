using UnityEngine;

public class UnSetActive : MonoBehaviour, ISetActive
{
    public void OnTriggerEnter(Collider other)
    {
        MethodSetActive(other.gameObject);
    }

    public void MethodSetActive(GameObject _gameObjects)
    {
        Destroy(_gameObjects);
    }
}