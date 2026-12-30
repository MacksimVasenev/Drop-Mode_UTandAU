using UnityEngine;

public class RedActive : DownTriggerBlue
{
    private IDamage _triggerRed;
    public PlayerScript _PlayerScriptRed;
    public BoneGo _boneGo;

    public override void Start()
    {
        base.Start();
    }

    public override void Update()
    {
        base.Update();
    }

    public override void OnTriggerEnter(Collider other)
    {
        _triggerRed = other.gameObject.GetComponent<IDamage>();

        if (_triggerRed != null && _PlayerScriptRed != null)
        {
            _PlayerScriptRed.blueDown = false;
            other.gameObject.GetComponent<Renderer>().material.color = Color.red;
            _boneGo.goBone = true;
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }
}