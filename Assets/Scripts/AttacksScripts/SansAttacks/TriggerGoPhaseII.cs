using UnityEngine;

public class TriggerGoPhaseII : MonoBehaviour
{
    private IDamage triggerPhase;
    public ActiveImageSans _PhaseSans;
    public GameObject _SpareSans;
    public GameObject _FakeFight;
    public GameObject _FakeSpare;
    public GameObject _ImageItemObj;
    public AudioSource _MegalovaniaPhase1;

    public void OnTriggerEnter(Collider other)
    {
        triggerPhase = other.gameObject.GetComponent<IDamage>();

        if (triggerPhase != null)
        {
            if (_MegalovaniaPhase1 != null)
            {
                _MegalovaniaPhase1.Stop();
            }

            if (_ImageItemObj != null)
            {
                _ImageItemObj.SetActive(false);
            }

            if (_PhaseSans != null)
            {
                _PhaseSans.Phase1_5 = false;
            }

            if (_SpareSans != null && _SpareSans.activeSelf == false)
            {
                _SpareSans.SetActive(true);
            }

            if (_FakeFight != null && _FakeSpare != null)
            {
                _FakeFight.SetActive(true);
                _FakeSpare.SetActive(true);
            }

            if (this.gameObject.activeSelf)
            {
                this.gameObject.SetActive(false);
            }

            Time.timeScale = 0f;
        }
    }
}