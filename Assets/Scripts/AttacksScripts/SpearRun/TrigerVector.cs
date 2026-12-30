using UnityEngine;

public class TrigerVector : MonoBehaviour, IRemastedVector
{
    protected IRemastedVector remastedVector;

    protected float pos1, pos2, pos3;

    protected virtual void OnTriggerEnter(Collider other)
    {
        if (remastedVector != null)
        {
            RemastedVector(other.gameObject, pos1, pos2, pos3);
        }
    }

    public void RemastedVector(GameObject YellowSpear, float _x, float _y, float _z)
    {
        YellowSpear.transform.position = new Vector3(_x, _y, _z);
    }
}