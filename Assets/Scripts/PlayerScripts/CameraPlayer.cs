using UnityEngine;
using UnityEngine.SceneManagement;

public class CameraPlayer : MonoBehaviour
{
    private Vector3 _pCamera;
    private Transform _playerPos;
    private int _scene;

    public void Start()
    {
       _playerPos = GameObject.FindWithTag("Player").transform;
       _scene = SceneManager.GetActiveScene().buildIndex;
        this.transform.rotation = Quaternion.Euler(90f, 0f, 0f);

        if (_scene == 8 || _scene == 9 || _scene == 12)
        {
            _pCamera = new Vector3(0.0f, 15.0f, 0.0f);
        }

        if (_scene == 15)
        {
            _pCamera = new Vector3(0.0f, 24.0f, 0.0f);
        }

        else
        {
            _pCamera = new Vector3(0.0f, 10.0f, 0.0f);
        }
    }

    public void LateUpdate()
    {
        if (_playerPos != null && _scene != 15)
        {
            this.transform.position = _playerPos.TransformPoint(_pCamera);
        }
    }
}