using UnityEngine;

namespace SpawnFinal
{
    public class SpawnFinalGasterBlasters : MonoBehaviour
    {
        public AudioSource SkieMegalovania;
        public GameObject ButtonFight;
        public GameObject CenterObject;
        public GameObject OriginalBlasters;
        private GameObject CopieBlaster;
        public bool _isSpawning;
        private float _radius;
        private float intervalSpawn;
        private int blasters;
        private int indexBlaster;
        private float angleStep;
        private float timeSpawn;
        private float timeStop;
        private bool _stopTime;
        private Vector3 center;
        private Vector3 spawnPoints;

        public void Start()
        {
            blasters = 30;
            _radius = 15f;
            intervalSpawn = 0.16f;
            _isSpawning = false;
            center = CenterObject.transform.position;
            angleStep = 2 * Mathf.PI / blasters;
            timeSpawn = 2f;
            indexBlaster = 0;
            timeStop = 5f;
        }

        public void Update()
        {
            if (_isSpawning)
            {
                timeSpawn -= Time.deltaTime;

                if (timeSpawn <= 0f)
                {
                    SpawnBlasters();
                    timeSpawn = intervalSpawn;
                }
            }

            if (_stopTime)
            {
                timeStop -= Time.deltaTime;

                if (timeStop <= 0f)
                {
                    if (ButtonFight != null)
                    {
                        ButtonFight.SetActive(true);
                        timeStop = 0f;

                        if (ButtonFight.activeSelf)
                        {
                            if (SkieMegalovania != null)
                            {
                                SkieMegalovania.Stop();
                            }

                            Time.timeScale = 0f;
                        }

                        _stopTime = false;
                    }
                }
            }
        }

        private void SpawnBlasters()
        {
            float angle = -indexBlaster * angleStep;
            float _x = center.x + _radius * Mathf.Cos(angle);
            float _z = center.z + _radius * Mathf.Sin(angle);
            spawnPoints = new Vector3(_x, 0.67778f, _z);

            if (indexBlaster < 150)
            {
                CopieBlaster = Instantiate(OriginalBlasters, spawnPoints, Quaternion.identity);
                CopieBlaster.transform.LookAt(CenterObject.transform.position);
                indexBlaster++;
            }

            if (indexBlaster >= 150)
            {
                _isSpawning = false;
                _stopTime = true;
            }
        }
    }
}