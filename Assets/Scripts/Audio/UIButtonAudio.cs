using UnityEngine;

public class UIButtonAudio : MonoBehaviour
{
    [SerializeField] private AudioClip buttonSource;



    public void PlayButton()
    {
        AudioManager.instance.PlaySound(buttonSource);
    }
}
