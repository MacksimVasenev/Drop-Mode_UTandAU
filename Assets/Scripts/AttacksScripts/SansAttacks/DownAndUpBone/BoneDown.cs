using UnityEngine;
using AtackBoneDownAndUp;

public class BoneDown : BoneDownAndUp
{
    protected override void Update()
    {
        base.Update();

        if (this.gameObject.transform.position.z <= -500f)
        {
            this.gameObject.SetActive(false);
        }
    }

    public void FixedUpdate()
    {
        MethodPhisics(this.gameObject, -Vector3.forward);
    }
}