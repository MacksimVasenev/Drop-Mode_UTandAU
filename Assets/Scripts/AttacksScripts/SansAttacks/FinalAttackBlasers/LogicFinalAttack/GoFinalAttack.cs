using UnityEngine;

public class GoFinalAttack : MonoBehaviour
{
    public bool goFinal;
    public bool stopFinal;
    private float speedFinal;
    private ISetActive UnActiveFinalAttack;

    public void Start()
    {
        goFinal = false;
        speedFinal = 0f;
    }

    public void Update()
    {
        if (goFinal)
        {
            speedFinal = 25f;
            goFinal = false;
        }

        if (stopFinal)
        {
            speedFinal = 0f;
            stopFinal = false;
        }
    }

    public void FixedUpdate()
    {
        this.gameObject.transform.Translate(-this.transform.right * speedFinal * Time.fixedDeltaTime);
    }

    public void OnTriggerEnter(Collider other)
    {
        UnActiveFinalAttack = other.gameObject.GetComponent<ISetActive>();

        if (UnActiveFinalAttack != null)
        {
            UnActiveFinalAttack.MethodSetActive(this.gameObject);
        }
    }
}