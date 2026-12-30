using UnityEngine;
using AtackBoneDownAndUp;

public class BoneUp : BoneDownAndUp
{
    public void FixedUpdate()
    {
        MethodPhisics(this.gameObject, Vector3.forward);

        if (this.gameObject.transform.position.z >= 500f)
        {
            this.gameObject.SetActive(false);
        }
    }
}