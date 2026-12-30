using UnityEngine;

public class BlueRandomSpawnBlasters : MonoBehaviour
{
    public GameObject OriginalBlasters;
    private GameObject CopieBlasters;
    public Vector3[] PositionSpawn;

    private int indexSpawn;
    private float timeSpawn;
    public bool _isSpawn;
    public bool _isRight; //90 градусов по Y
    public bool _isLeft; //-90 градусов по Y
  
    public void Start()
    {
        indexSpawn = 0;
        timeSpawn = 1.5f;
        _isSpawn = false;
        Shuffle(PositionSpawn);
    }

    public void Update()
    {
        if (_isSpawn)
        {
            timeSpawn -= Time.deltaTime;

            if (timeSpawn <= 0f)
            {
                if (_isRight)
                {
                    CopieBlasters = Instantiate(OriginalBlasters, PositionSpawn[indexSpawn], Quaternion.Euler(0.0f, 90.0f, 0.0f));
                }

                if (_isLeft)
                {
                    CopieBlasters =  Instantiate(OriginalBlasters, PositionSpawn[indexSpawn], Quaternion.Euler(0.0f, -90.0f, 0.0f));
                }

                indexSpawn++;

                if (indexSpawn >= PositionSpawn.Length)
                {
                    indexSpawn = 0;
                    Shuffle(PositionSpawn);
                }

                timeSpawn = 3f;
            }
        }
    }

    //ѕеремешивание массива
    private void Shuffle(Vector3[] array)
    {
        for (int i = 0; i < array.Length; i++)
        {
            Vector3 temp = array[i];
            int randomIndex = Random.Range(i, array.Length);
            array[i] = array[randomIndex];
            array[randomIndex] = temp;
        }
    }
}