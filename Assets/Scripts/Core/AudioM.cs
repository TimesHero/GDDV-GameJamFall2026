using UnityEngine;

public class AudioM : MonoBehaviour
{
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private AudioClip runningSound;
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip victorySound;
    [SerializeField] private AudioClip BackGroundMusic;
    [SerializeField] private AudioSource Music;
    [SerializeField] private AudioClip loseSound;

    [SerializeField] private AudioSource playSound;
    [SerializeField] private AudioSource playWinOrLose;

    [SerializeField] private AudioClip powerUp1Sound;
    [SerializeField] private AudioClip powerUp2Sound;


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



    public void PowerUpSound2()
    {
        PlaySound(powerUp2Sound);
    }

    public void PowerUpSound1()
    {
        PlaySound(powerUp1Sound);
    }

    public void DeathSound()
    {
        PlaySound(deathSound);

    }

    public void VictorySound()
    {

        PlayWinOrLose(victorySound);
     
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
        PlayWinOrLose(loseSound);
    }

    public void JumpSound()
    {
        PlaySound(jumpSound);
    }


    public void PlaySound(AudioClip clip)
    {
        if (playSound != null && clip != null )
        {
            playSound.PlayOneShot(clip);
           
        }
    }

    public void PlayWinOrLose(AudioClip clip)
    {
        if (playWinOrLose != null && clip != null)
        {
            playWinOrLose.PlayOneShot(clip);

        }
    }


}
