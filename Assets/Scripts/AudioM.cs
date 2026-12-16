using UnityEngine;

public class AudioM : MonoBehaviour
{
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private AudioClip runningSound;
    [SerializeField] private AudioClip firstJumpSound;
    [SerializeField] private AudioClip secondJumpSound;
    [SerializeField] private AudioClip victorySound;
    [SerializeField] private AudioClip BackGroundMusic;
    [SerializeField] private AudioSource Music;
    [SerializeField] private AudioClip loseSound;

    [SerializeField] private AudioSource playSound;


    public static AudioM instance;
    private void Awake()
    {
      if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
       instance = this;
        DontDestroyOnLoad(gameObject);
    }
    private void Start()
    {
        PlayMusic();
    }


    public void PlayMusic() 
    {
        Music.clip = BackGroundMusic;
        Music.loop = true;
        Music.Play();
    }
    public void PlaySound(AudioClip clip)
    {
        playSound.PlayOneShot(clip);
    }


    public void DeathSound() 
    {
     PlaySound (deathSound);
    
    }

    public void VictorySound()
    {
        PlaySound (victorySound);
    }

    public void RunningSound()
    {
        if (!playSound.isPlaying)
        {
            PlaySound(runningSound);
        }

        
    }

    public void LoseSound()
    {
        PlaySound(loseSound);
    }
    public void FirstJump() 
    {
        PlaySound(firstJumpSound);
    }

    public void SecondJump()
    {
        PlaySound(secondJumpSound);
    }
}
