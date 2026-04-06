using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioSource musicSource;
    public AudioClip menuMusic;      // nhạc cho MainMenu + LevelSelect

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Bắt đầu bằng nhạc menu
        PlayMenuMusic();
    }

    public void PlayMenuMusic()
    {
        if (menuMusic == null) return;
        if (musicSource.clip == menuMusic && musicSource.isPlaying) return;

        musicSource.clip = menuMusic;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlayLevelMusic(AudioClip clip)
    {
        if (clip == null)
        {
            // Màn không có nhạc riêng → dùng nhạc menu
            PlayMenuMusic();
            return;
        }

        if (musicSource.clip == clip && musicSource.isPlaying) return;

        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

    // Chỉnh âm lượng (0.0 - 1.0)
    public void SetVolume(float vol)
    {
        musicSource.volume = vol;
    }
}