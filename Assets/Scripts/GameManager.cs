using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public List<Snake> allSnakes;

    private int currentSequenceIndex = 0;
    private bool sequentialSnakesCompleted = false;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
        {
            CheckForSnakeTap();
        }
    }

    private void CheckForSnakeTap()
    {
        // Don't process taps if game is paused (timeScale = 0)
        if (Time.timeScale == 0f)
            return;

        Vector2 screenPos = GetScreenPosition();
        Ray ray = Camera.main.ScreenPointToRay(screenPos);
        RaycastHit2D hit = Physics2D.GetRayIntersection(ray);

        if (hit.collider != null)
        {
            Snake clickedSnake = hit.collider.GetComponentInParent<Snake>();

            if (clickedSnake != null && !clickedSnake.IsMoving() && !clickedSnake.HasCompleted())
            {
                if (CanSnakeMove(clickedSnake))
                {
                    clickedSnake.StartMoving();
                    if (AudioManager.Instance != null)
                        AudioManager.Instance.PlayTapSound();
                }
                else
                {
                    // Player tapped wrong snake - lose a life
                    if (UIManager.Instance != null)
                        UIManager.Instance.LoseLife();

                    if (AudioManager.Instance != null)
                    {
                        AudioManager.Instance.PlayWrongTapSound();
                        AudioManager.Instance.Vibrate();
                    }
                }
            }
        }
    }

    private bool CanSnakeMove(Snake snake)
    {
        int snakeIndex = allSnakes.IndexOf(snake);

        if (snakeIndex < 2)
        {
            return snakeIndex == currentSequenceIndex;
        }
        else
        {
            return sequentialSnakesCompleted;
        }
    }

    private Vector2 GetScreenPosition()
    {
        if (Input.touchCount > 0)
            return Input.GetTouch(0).position;
        else
            return Input.mousePosition;
    }

    public void OnSnakeCompleted(Snake completedSnake)
    {
        int completedIndex = allSnakes.IndexOf(completedSnake);

        if (completedIndex < 2)
        {
            if (completedIndex == currentSequenceIndex)
            {
                currentSequenceIndex++;
                if (currentSequenceIndex >= 2)
                {
                    sequentialSnakesCompleted = true;
                }
            }
        }

        CheckLevelCompletion();
    }

    private void CheckLevelCompletion()
    {
        foreach (Snake snake in allSnakes)
        {
            if (snake != null && !snake.HasCompleted())
                return;
        }


        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayWinSound();

        if (UIManager.Instance != null)
            UIManager.Instance.ShowWinUI();


        if (ConfettiManager.Instance != null)
            ConfettiManager.Instance.PlayConfetti();
    }

    public void ResetLevel()
    {
        currentSequenceIndex = 0;
        sequentialSnakesCompleted = false;

        foreach (Snake snake in allSnakes)
        {
            if (snake != null)
                snake.ResetSnake();
        }
    }
}