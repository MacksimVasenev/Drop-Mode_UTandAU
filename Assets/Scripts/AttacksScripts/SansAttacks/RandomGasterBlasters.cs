using UnityEngine;

public class RandomGasterBlasters : MonoBehaviour
{
    public GoTriggers UptriggersGo;
    public ActiveTeleportImage teleportImage;
    public GameObject Player;
    public GameObject originalBlaster;
    public GameObject BoxI;
    public GameObject BoxII;
    public bool _isSpawn;
    public bool _isBigBlasters;
    private Transform _transformPlayer;
    private GameObject copieBlaster;
    private Vector3 minRange = new Vector3(-16f, 0f, -8f);
    private Vector3 maxRange = new Vector3(16f, 0f, 8f);
    private float timeSpawn;
    private int blaster;
    private float timeZone;
    private bool notSpawn;

    public void Start()
    {
        _transformPlayer = Player.transform;
        _isSpawn = false;
        timeSpawn = 0.5f;
        blaster = 0;
        timeZone = 3f;
        notSpawn = false;
    }

    private void SpawnBlasetrs()
    {
        Vector3 randomPos = new Vector3(Random.Range(minRange.x, maxRange.x), 0f, Random.Range(minRange.z, maxRange.z));

        copieBlaster = Instantiate(originalBlaster, randomPos, Quaternion.identity);

        copieBlaster.transform.LookAt(_transformPlayer);
    }

    public void Update()
    {
        if (_isSpawn)
        {
            timeSpawn -= 1.0f * Time.deltaTime;

            if (_isBigBlasters)
            {
                if (timeSpawn <= 0f)
                {
                    if (blaster < 15)
                    {
                        SpawnBlasetrs();
                        blaster++;
                    }

                    if (blaster >= 15)
                    {
                        _isSpawn = false;
                        timeSpawn = 0f;
                        blaster = 0;
                        notSpawn = true;
                    }

                    timeSpawn = 2f;
                }
            }

            else
            {
                if (timeSpawn <= 0f)
                {
                    if (blaster < 10)
                    {
                        SpawnBlasetrs();
                        blaster++;
                    }

                    if (blaster >= 10)
                    {
                        _isSpawn = false;
                        timeSpawn = 0f;
                        blaster = 0;
                        notSpawn = true;
                    }

                    timeSpawn = 2f;
                }
            }
        }

        if (notSpawn)
        {
            timeZone -= 1.0f * Time.deltaTime;

            if (timeZone <= 0f)
            {
                if (Player != null)
                {
                    Player.transform.position = new Vector3(0f, 0f, 0f);
                }

                if (BoxI != null && BoxII != null)
                {
                    BoxI.transform.position = new Vector3(10f, BoxI.transform.position.y, 0f);
                    BoxII.transform.position = new Vector3(-10f, BoxII.transform.position.y, 0f);
                }

                if (teleportImage != null)
                {
                    teleportImage._isActive = true;
                }

                if (UptriggersGo != null)
                {
                    UptriggersGo._isGoTriggers = true;
                }

                timeZone = 0f;
                notSpawn = false;
            }
        }
    }
}