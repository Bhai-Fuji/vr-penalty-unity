using UnityEngine;

public class BackgroundMusicController : MonoBehaviour
{
    private AudioSource audioSource;
    private bool isPlaying = true;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource != null)
        {
            audioSource.Play();
            isPlaying = true;
        }
    }

    void Update()
    {
        // Если игра на паузе (меню открыто) — музыка останавливается
        if (Time.timeScale == 0f && isPlaying)
        {
            audioSource.Pause();
            isPlaying = false;
        }
        // Если игра не на паузе и музыка не играет — запускаем
        else if (Time.timeScale == 1f && !isPlaying)
        {
            audioSource.UnPause();
            isPlaying = true;
        }
    }

    public void SetVolume(float volume)
    {
        if (audioSource != null)
            audioSource.volume = volume;
    }
}