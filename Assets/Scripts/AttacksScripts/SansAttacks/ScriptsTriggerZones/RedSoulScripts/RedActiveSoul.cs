using UnityEngine;

public class RedActiveSoul : MonoBehaviour
{
    public GameObject _Player;
    public GameObject BoneAttack;
    public GameObject StinaI;
    public GameObject StinaII;
    public ActiveTeleportImage _teleportImage;
    public RandomGasterBlasters BigRandomBlasters;
    private BoneGo boneGo;
    private PlayerScript _PlayerCS;
    private IDamage triggerRedSoul;

    public void Start()
    {
        if (_Player != null)
        {
            _PlayerCS = _Player.GetComponent<PlayerScript>();
        }

        if (BoneAttack != null)
        {
            boneGo = BoneAttack.GetComponent<BoneGo>();
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        triggerRedSoul = other.gameObject.GetComponent<IDamage>();

        if (triggerRedSoul != null)
        {
            if (_Player != null)
            {
                if (_PlayerCS != null)
                {
                    if (_PlayerCS.blueDown || _PlayerCS.blueUp || _PlayerCS.blueRight || _PlayerCS.blueLeft)
                    {
                        _PlayerCS.blueDown = false;
                        _PlayerCS.blueUp = false;
                        _PlayerCS.blueRight = false;
                        _PlayerCS.blueLeft = false;
                    }
                }

                if (_Player.GetComponent<Renderer>().material.color != Color.red)
                {
                    _Player.GetComponent<Renderer>().material.color = Color.red;
                }

                _Player.transform.position = new Vector3(0f, 0f, 0f);
            }

            if (_teleportImage != null)
            {
                _teleportImage._isActive = true;
            }

            if (BigRandomBlasters != null)
            {
                if (StinaI != null && StinaII != null)
                {
                    StinaI.transform.position = new Vector3(18f, StinaI.transform.position.y, 0f);
                    StinaII.transform.position = new Vector3(-18f, StinaII.transform.position.y, 0f);
                }

                BigRandomBlasters._isSpawn = true;
            }

            if (BoneAttack != null)
            {
                if (StinaI != null && StinaII != null)
                {
                    StinaI.transform.position = new Vector3(15f, StinaI.transform.position.y, 0f);
                    StinaII.transform.position = new Vector3(-15f, StinaII.transform.position.y, 0f);
                }

                BoneAttack.SetActive(true);
            }

            if (boneGo != null)
            {
                boneGo.goBone = true;
            }
        }
    }
}