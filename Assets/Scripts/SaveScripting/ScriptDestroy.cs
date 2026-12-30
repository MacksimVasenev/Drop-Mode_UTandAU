using UnityEngine;

public class ScriptDestroy : MonoBehaviour
{
    public void Start()
    {
        Destroy(this.gameObject, 9f);
    }
}