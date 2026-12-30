using UnityEngine;
using UnityEngine.SceneManagement;

public class PapyrusMap : Mapgoing
{
    private int _scene;
    public GameBehavior _active;

    public void Start()
    {
        _scene = SceneManager.GetActiveScene().buildIndex;

        if ((_scene == 6 || _scene == 7) && _active != null && _active.activeMap == false)
        {
            speedMap = 0f;
        }
    }

    public void Update()
    {
        if ((_scene == 6 || _scene == 7) && _active != null && _active.activeMap == true)
        {
            speedMap = 5f;
            _active.activeMap = false;
        }
    }
}