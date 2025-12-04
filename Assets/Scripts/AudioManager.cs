using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioClip tapSound;
    public AudioClip wrongTapSound;
    public AudioClip winSound;
    public AudioClip backgroundMusic;

    public bool soundEnabled = true;
    public bool musicEnabled = true;
    public bool vibrationEnabled = true;

    private AudioSource soundSource;
    private AudioSource musicSource;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SetupAudioSources();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        LoadSettings();
        PlayBackgroundMusic();
    }

    private void SetupAudioSources()
    {
        soundSource = gameObject.AddComponent<AudioSource>();
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.clip = backgroundMusic;
    }

    public void PlayBackgroundMusic()
    {
        if (musicEnabled && backgroundMusic != null)
        {
            musicSource.Play();
        }
    }

    public void PlayTapSound()
    {
        if (soundEnabled && tapSound != null)
            soundSource.PlayOneShot(tapSound);
    }

    public void PlayWrongTapSound()
    {
        if (soundEnabled && wrongTapSound != null)
            soundSource.PlayOneShot(wrongTapSound);
    }

    public void PlayWinSound()
    {
        if (soundEnabled && winSound != null)
        {
            musicSource.Pause();
            soundSource.PlayOneShot(winSound);
        }
    }

    public void ToggleSound()
    {
        soundEnabled = !soundEnabled;
        PlayerPrefs.SetInt("SoundEnabled", soundEnabled ? 1 : 0);
    }

    public void ToggleMusic()
    {
        musicEnabled = !musicEnabled;
        PlayerPrefs.SetInt("MusicEnabled", musicEnabled ? 1 : 0);

        if (musicEnabled)
            PlayBackgroundMusic();
        else
            musicSource.Pause();
    }

    public void ToggleVibration()
    {
        vibrationEnabled = !vibrationEnabled;
        PlayerPrefs.SetInt("VibrationEnabled", vibrationEnabled ? 1 : 0);
    }
    public void SoundToggling()
    {
        soundEnabled = !soundEnabled;
        PlayerPrefs.SetInt("SoundEnabled", soundEnabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void Vibrate()
    {
        if (vibrationEnabled)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            Handheld.Vibrate();
#endif
        }
    }

    public void LoadSettings()
    {
        soundEnabled = PlayerPrefs.GetInt("SoundEnabled", 1) == 1;
        musicEnabled = PlayerPrefs.GetInt("MusicEnabled", 1) == 1;
        vibrationEnabled = PlayerPrefs.GetInt("VibrationEnabled", 1) == 1;
    }
}