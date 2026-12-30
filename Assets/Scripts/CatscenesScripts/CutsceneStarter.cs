using UnityEngine;
using UnityEngine.Playables;

public class CutsceneStarter : MonoBehaviour
{
    private PlayableDirector director;

    public void Start()
    {
        director = this.gameObject.GetComponent<PlayableDirector>();
        
        if (director != null)
        {
            director.Play();
        }
    }
}