using UnityEngine;

public class LaserSpawn : MonoBehaviour
{
    public GameObject OrigLaser;
    public GameObject Blaster;
    private GameObject CopieLaser;
    public Transform SpawnLaser;
    private float timeSpawn;
    private bool spawn;
    private Animator anim;

    public void Start()
    {
        timeSpawn = 1.0f;
        spawn = true;

        anim = this.gameObject.GetComponent<Animator>();
    }

    public void Update()
    {
       if (spawn && Blaster.activeSelf)
       {
           timeSpawn -= Time.deltaTime;
       }

       if (timeSpawn <= 0.3f)
       {
            if (Blaster != null && Blaster.activeSelf && spawn)
            {
                anim.Play("BlasterAnimation");
            }
       }

       if (timeSpawn <= 0.0f)
       { 
           if (Blaster != null && Blaster.activeSelf && spawn)
           {
                CopieLaser = Instantiate(OrigLaser, SpawnLaser.position, SpawnLaser.rotation);
           }
       }

       if (timeSpawn < 0.0f)
       {
           timeSpawn = 0.1f;
           spawn = false;
       }

       if (CopieLaser != null)
       {
           if (CopieLaser.activeSelf)
           {
               Destroy(CopieLaser, 3f);
           }
       }
    }
}