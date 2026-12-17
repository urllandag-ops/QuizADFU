using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuizManager : MonoBehaviour
{
    public List<QuizAnswer> QnA;
    public GameObject[] options;
    public int currentQuestion;

    public TMP_Text QuestionTxt;
    public GameObject quizPanel;
    public GameObject endPanel;
    public TMP_Text endText;
    int score = 0;
    int total;

    private void Start()
    {
        total = QnA.Count;
        quizPanel.SetActive(true);
        endPanel.SetActive(false);
        generateQuestion();
    }

    public void correct()
    {
        score++;
        QnA.RemoveAt(currentQuestion);
        generateQuestion();
    }

    public void wrong()
    {
        QnA.RemoveAt(currentQuestion);
        generateQuestion();
    }

    void SetAnswers()
    {
        for (int i = 0; i < options.Length; i++)
        {
            options[i].GetComponent<AnswerScript>().isCorrect = false;
            options[i].transform.GetChild(0).GetComponent<TMP_Text>().text = QnA[currentQuestion].Answers[i];

            if (QnA[currentQuestion].CorrectAnswer == i + 1)
            {
                options[i].GetComponent<AnswerScript>().isCorrect = true;

            }

        }
    }

    void generateQuestion()
    {
        if (QnA.Count == 0)
        {
            quizPanel.SetActive(false);
            endPanel.SetActive(true);
            endText.text = (score * 2 >= total ? "Gagné !" : "Perdu...") + "\nScore : " + score + " / " + total;
            return;
        }

        currentQuestion = Random.Range(0, QnA.Count);

        QuestionTxt.text = QnA[currentQuestion].Question;
        SetAnswers();

    }

    public void Recommencer()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("test_KDM 1");
    }
}




