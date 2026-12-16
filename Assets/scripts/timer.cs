using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    public float timeRemaining = 120f;
    public TMP_Text timerText;

    private bool timerRunning = true;

    void Update()
    {
        if (timerRunning)
        {
            timeRemaining -= Time.deltaTime;

            if (timeRemaining <= 0)
            {
                timeRemaining = 0;
                timerRunning = false;
                GameOver();
            }

            DisplayTime();
        }
    }

    void DisplayTime()
    {
        int time = Mathf.CeilToInt(timeRemaining);
        int minutes = time / 60;
        int seconds = time % 60;

        timerText.text = string.Format(
            "{0:00}:{1:00}", minutes, seconds);
    }

    void GameOver()
    {
        Debug.Log("Temps écoulé !");
        Time.timeScale = 0f;
    }
}