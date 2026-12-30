using UnityEngine;
using UnityEngine.SceneManagement;

public class TriggerExitLC : TriggerExitVictorina
{
    public override void Start()
    {
        _goTrigger = false;
        speedTrigger = 0.0f;

        _data = _SaveManager.LoadGame();

        if (_data != null)
        {
            StatePlayer._isSpareSans = _data._spareSans;
        }
    }

    public override void OnTriggerEnter(Collider other)
    {
        _triggerPlayer = other.gameObject.GetComponent<IDamage>();

        if (_triggerPlayer != null)
        {
            SceneManager.LoadScene(0);
            StatePlayer._isSpareSans = true;

            if (_SaveManager != null && StatePlayer != null)
            {
                _SaveManager.SaveGame();
            }
        }
    }

    public override void Update()
    {
        base.Update();
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }
}