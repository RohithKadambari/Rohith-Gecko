using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Menu : MonoBehaviour
{
    public Button Playbutton;
    public Button exit;

    void Start()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayBackgroundMusic();
        if (Playbutton != null)
        {
            Playbutton.onClick.AddListener(onplaybutton);
        }
        if (exit != null)
        {
            exit.onClick.AddListener(onexit);
        }
    }

    void onplaybutton()
    {

        SceneManager.LoadScene("0");


        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayTapSound();
    }

    void onexit()
    {
        Application.Quit();



        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayTapSound();
    }
}