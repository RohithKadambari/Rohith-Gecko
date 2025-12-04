using UnityEngine;

public class ConfettiManager : MonoBehaviour
{
    public static ConfettiManager Instance;

    public ParticleSystem leftConfetti;
    public ParticleSystem rightConfetti;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {

        if (leftConfetti != null)
        {
            var main = leftConfetti.main;
            main.useUnscaledTime = true;
            leftConfetti.Stop();
        }

        if (rightConfetti != null)
        {
            var main = rightConfetti.main;
            main.useUnscaledTime = true;
            rightConfetti.Stop();
        }
    }

    public void PlayConfetti()
    {
        Debug.Log("PlayConfetti called");

        if (leftConfetti != null)
        {
            leftConfetti.Stop();
            leftConfetti.Play();
            Debug.Log("Left confetti playing: " + leftConfetti.isPlaying);
        }

        if (rightConfetti != null)
        {
            rightConfetti.Stop();
            rightConfetti.Play();
            Debug.Log("Right confetti playing: " + rightConfetti.isPlaying);
        }
    }

    public void StopConfetti()
    {
        if (leftConfetti != null)
            leftConfetti.Stop();

        if (rightConfetti != null)
            rightConfetti.Stop();
    }
}