using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource sfxSource;

    [Header("Sound Clips")]
    public AudioClip spawnSound;
    public AudioClip goalSound;
    public AudioClip catchSound;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        DontDestroyOnLoad(gameObject);
    }

    public void PlaySpawnSound()
    {
        if (sfxSource != null && spawnSound != null)
            sfxSource.PlayOneShot(spawnSound);
    }

    public void PlayGoalSound()
    {
        if (sfxSource != null && goalSound != null)
            sfxSource.PlayOneShot(goalSound);
    }

    public void PlayCatchSound()
    {
        if (sfxSource != null && catchSound != null)
            sfxSource.PlayOneShot(catchSound);
    }
}