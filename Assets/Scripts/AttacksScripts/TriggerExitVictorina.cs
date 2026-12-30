using UnityEngine;
using UnityEngine.SceneManagement;

public class TriggerExitVictorina : MonoBehaviour
{
    public PlayerStateScript StatePlayer;
    public SaveManager _SaveManager;
    public bool _goTrigger;
    protected float speedTrigger;
    protected IDamage _triggerPlayer;
    protected SaveScript _data;

    public virtual void Start()
    {
        _goTrigger = false;
        speedTrigger = 0.0f;

        _data = _SaveManager.LoadGame();

        if (_data != null)
        {
            StatePlayer._isWinMettaton = _data._winMettaton;
        }
    }

    public virtual void OnTriggerEnter(Collider other)
    {
        _triggerPlayer = other.gameObject.GetComponent<IDamage>();

        if (_triggerPlayer != null)
        {
            SceneManager.LoadScene(0);
            StatePlayer._isWinMettaton = true;

            if (_SaveManager != null && StatePlayer != null)
            {
                _SaveManager.SaveGame();
            }
        }
    }

    public virtual void Update()
    {
        if (_goTrigger)
        {
            speedTrigger = 50f;
        }
    }

    public virtual void FixedUpdate()
    {
        if (speedTrigger > 0.0f && _goTrigger)
        {
            this.gameObject.transform.Translate(Vector3.right * speedTrigger * Time.fixedDeltaTime);
        }
    }
}