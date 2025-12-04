using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("UI Elements")]
    public Button resetButton;
    public GameObject winPanel;
    public GameObject losePanel;
    public GameObject settingspanel;
    public Button replayButton;
    public Button Settingsbutton;
    public Button backbutton;

    [Header("Sound Toggle")]
    public GameObject soundOnButton;
    public GameObject soundOffButton;

    [Header("Music Toggle")]
    public GameObject musicOnButton;
    public GameObject musicOffButton;

    [Header("Vibration Toggle")]
    public GameObject vibrationOnButton;
    public GameObject vibrationOffButton;

    [Header("Hearts System")]
    public List<Image> redHearts = new List<Image>();
    private int currentLives = 3;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        if (settingspanel != null) settingspanel.SetActive(false);
        resetButton.onClick.AddListener(OnResetClicked);

        // Sound buttons
        if (soundOnButton != null)
        {
            Button onButton = soundOnButton.GetComponent<Button>();
            if (onButton != null)
                onButton.onClick.AddListener(OnSoundButtonClicked);
        }

        if (soundOffButton != null)
        {
            Button offButton = soundOffButton.GetComponent<Button>();
            if (offButton != null)
                offButton.onClick.AddListener(OnSoundButtonClicked);
        }

        // Music buttons
        if (musicOnButton != null)
        {
            Button onButton = musicOnButton.GetComponent<Button>();
            if (onButton != null)
                onButton.onClick.AddListener(OnMusicButtonClicked);
        }

        if (musicOffButton != null)
        {
            Button offButton = musicOffButton.GetComponent<Button>();
            if (offButton != null)
                offButton.onClick.AddListener(OnMusicButtonClicked);
        }

        // Vibration buttons
        if (vibrationOnButton != null)
        {
            Button onButton = vibrationOnButton.GetComponent<Button>();
            if (onButton != null)
                onButton.onClick.AddListener(OnVibrationButtonClicked);
        }

        if (vibrationOffButton != null)
        {
            Button offButton = vibrationOffButton.GetComponent<Button>();
            if (offButton != null)
                offButton.onClick.AddListener(OnVibrationButtonClicked);
        }

        if (Settingsbutton != null) Settingsbutton.onClick.AddListener(Onsettingbutton);
        if (backbutton != null) backbutton.onClick.AddListener(OnbackbuttonClicked);
        if (replayButton != null)
            replayButton.onClick.AddListener(OnReplayClicked);

        ResetHearts();
        UpdateSoundButtons();
        UpdateMusicButtons();
        UpdateVibrationButtons();
        HideAllPanels();
    }

    public void OnResetClicked()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayTapSound();

        if (ConfettiManager.Instance != null)
            ConfettiManager.Instance.StopConfetti();

        if (GameManager.Instance != null)
            GameManager.Instance.ResetLevel();

        ResetHearts();
        HideAllPanels();
    }

    private void OnReplayClicked()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayTapSound();

        if (ConfettiManager.Instance != null)
            ConfettiManager.Instance.StopConfetti();

        if (GameManager.Instance != null)
            GameManager.Instance.ResetLevel();

        ResetHearts();
        HideAllPanels();
    }

    private void OnSoundButtonClicked()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ToggleSound();
            UpdateSoundButtons();
            AudioManager.Instance.PlayTapSound();
        }
    }

    private void OnMusicButtonClicked()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ToggleMusic();
            UpdateMusicButtons();
            AudioManager.Instance.PlayTapSound();
        }
    }

    private void OnVibrationButtonClicked()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ToggleVibration();
            UpdateVibrationButtons();
            AudioManager.Instance.PlayTapSound();
        }
    }

    private void OnbackbuttonClicked()
    {
        settingspanel.SetActive(false);
        Settingsbutton.interactable = true;
    }

    private void Onsettingbutton()
    {
        settingspanel.SetActive(true);
        backbutton.interactable = true;
    }

    private void UpdateSoundButtons()
    {
        if (AudioManager.Instance != null)
        {
            bool soundEnabled = AudioManager.Instance.soundEnabled;

            if (soundOnButton != null)
                soundOnButton.SetActive(soundEnabled);

            if (soundOffButton != null)
                soundOffButton.SetActive(!soundEnabled);
        }
    }

    private void UpdateMusicButtons()
    {
        if (AudioManager.Instance != null)
        {
            bool musicEnabled = AudioManager.Instance.musicEnabled;

            if (musicOnButton != null)
                musicOnButton.SetActive(musicEnabled);

            if (musicOffButton != null)
                musicOffButton.SetActive(!musicEnabled);
        }
    }

    private void UpdateVibrationButtons()
    {
        if (AudioManager.Instance != null)
        {
            bool vibrationEnabled = AudioManager.Instance.vibrationEnabled;

            if (vibrationOnButton != null)
                vibrationOnButton.SetActive(vibrationEnabled);

            if (vibrationOffButton != null)
                vibrationOffButton.SetActive(!vibrationEnabled);
        }
    }

    public void LoseLife()
    {
        if (currentLives > 0)
        {
            currentLives--;
            UpdateHeartsDisplay();

            if (currentLives <= 0)
            {
                ShowLosePanel();
            }
        }
    }

    private void ShowLosePanel()
    {
        if (losePanel != null)
            losePanel.SetActive(true);

        Time.timeScale = 0f;
    }

    private void HideAllPanels()
    {
        if (winPanel != null)
            winPanel.SetActive(false);

        if (losePanel != null)
            losePanel.SetActive(false);

        Time.timeScale = 1f;
    }

    private void UpdateHeartsDisplay()
    {
        for (int i = 0; i < redHearts.Count; i++)
        {
            if (redHearts[i] != null)
            {
                redHearts[i].gameObject.SetActive(i < currentLives);
            }
        }
    }

    private void ResetHearts()
    {
        currentLives = 3;
        UpdateHeartsDisplay();
    }

    public void ShowWinUI()
    {
        if (winPanel != null)
            winPanel.SetActive(true);

        // Play confetti before pausing the game
        if (ConfettiManager.Instance != null)
            ConfettiManager.Instance.PlayConfetti();

        Time.timeScale = 0f;
    }
}