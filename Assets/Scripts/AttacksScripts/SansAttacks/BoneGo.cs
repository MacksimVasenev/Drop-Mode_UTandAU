using UnityEngine;

public class BoneGo : MonoBehaviour
{
    private float speedBone;
    public bool goBone;
    public bool boneAttacLeft;

    public void Start()
    {
        if (!goBone)
        {
            speedBone = 0f;
            goBone = false;
        }

        Destroy(this.gameObject, 20f);
    }

    public void Update()
    {
        if (goBone)
        {
            speedBone = 15f;
            goBone = false;
        }
    }

    public void FixedUpdate()
    {
        if (boneAttacLeft)
        {
            this.gameObject.transform.Translate(Vector3.left * speedBone * Time.fixedDeltaTime);
        }

        else
        {
            this.gameObject.transform.Translate(Vector3.right * speedBone * Time.fixedDeltaTime);
        }
    }
}