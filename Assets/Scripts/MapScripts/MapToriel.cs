using UnityEngine;
using UnityEngine.SceneManagement;

public class MapToriel : Mapgoing
{
    private int _scene;

    public void Awake()
    {
        _scene = SceneManager.GetActiveScene().buildIndex;
        
        if (_scene == 4 || _scene == 5)
        {
            speedMap = 7f;
        }
    }
}