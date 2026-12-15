
using Unity.VisualScripting;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private AudioClip buttonSound;
    [SerializeField] private AudioClip victorySound;

    [SerializeField] private AudioClip runningSound;
    [SerializeField] private AudioClip jumpSound;
    
    [SerializeField] private AudioSource sound;

    public static AudioManager instance;
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject );
            return;
        }
        instance = this;
        DontDestroyOnLoad( gameObject);
    }
    public void PlaySound(AudioClip clip )
    {
        sound.PlayOneShot (clip);
    }


    public void PlayDeathSound()
    {
        PlaySound(deathSound);
    }

    public void PlayButtonSound()
    {
        PlaySound(buttonSound);
    }

    public void PlayVictorySound() 
    { 
        PlaySound(victorySound);
    }

    public void PlayJumpSound() 
    { 
        PlaySound(jumpSound);
    }

    public void PlayRunningsound ()
    {
        PlaySound(runningSound);
    }

}
