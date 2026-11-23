
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PuppyQuizController : MonoBehaviour
{
    [Header("Panels")]
    public GameObject quizPanel;
    public GameObject expressionPanel;

    [Header("Quiz UI")]
    public TMP_Text questionText;
    public TMP_Text feedbackText;
    public TMP_Text scoreText;

    public Button[] answerButtons;
    public TMP_Text[] answerButtonTexts;

    public Button nextButton;
    public Button retryButton;

    private string[] questions =
    {
        "What is a 3D Character?",
        "What is Facial Expression?",
        "What is Animation?",
        "What is Eye Movement?",
        "What is Character Interaction?"
    };

    private string[,] answers =
    {
        {"A character in 3D space", "A 2D drawing", "A sound file", "A text document"},
        {"Showing emotions on a face", "Moving an object", "Changing background", "Playing music"},
        {"Creating movement", "Creating text", "Changing color only", "Saving a file"},
        {"Movement of eyes", "Movement of legs", "Body rotation", "Sound effect"},
        {"User interacting with character", "Deleting character", "Closing application", "Changing scene"}
    };

    private int[] correctAnswers = { 0, 0, 0, 0, 0 };

    private int currentQuestion = 0;
    private int score = 0;
    private bool answered = false;

    void Start()
    {
        nextButton.onClick.AddListener(NextQuestion);
        retryButton.onClick.AddListener(RestartQuiz);

        for (int i = 0; i < answerButtons.Length; i++)
        {
            int index = i;
            answerButtons[i].onClick.AddListener(() => SelectAnswer(index));
        }

        quizPanel.SetActive(false);
        retryButton.gameObject.SetActive(false);
        nextButton.gameObject.SetActive(false);
    }

    public void OpenQuiz()
    {
        quizPanel.SetActive(true);
        expressionPanel.SetActive(false);
        RestartQuiz();
    }

    public void CloseQuiz()
    {
        quizPanel.SetActive(false);
        expressionPanel.SetActive(true);
    }

    void LoadQuestion()
    {
        answered = false;

        if (questionText == null ||
            feedbackText == null ||
            scoreText == null ||
            nextButton == null ||
            retryButton == null)
        {
            Debug.LogError("Quiz UI references are missing!");
            return;
        }

        if (answerButtons == null || answerButtons.Length != 4 ||
            answerButtonTexts == null || answerButtonTexts.Length != 4)
        {
            Debug.LogError("Answer arrays must contain 4 elements!");
            return;
        }

        questionText.text = "Question " +
            (currentQuestion + 1) + "/5\n" +
            questions[currentQuestion];

        feedbackText.text = "";

        nextButton.gameObject.SetActive(false);
        retryButton.gameObject.SetActive(false);

        for (int i = 0; i < 4; i++)
        {
            if (answerButtons[i] == null ||
                answerButtonTexts[i] == null)
            {
                Debug.LogError("Missing Answer Button at index: " + i);
                return;
            }

            answerButtonTexts[i].text =
                answers[currentQuestion, i];

            answerButtons[i].interactable = true;
        }

        scoreText.text = "Score: " + score;
    }

    void SelectAnswer(int selectedAnswer)
    {
        if (answered)
            return;

        answered = true;

        if (selectedAnswer == correctAnswers[currentQuestion])
        {
            score++;

            feedbackText.text = "Correct! Well done!";
        }
        else
        {
            feedbackText.text =
                "Incorrect! Correct answer: " +
                answers[currentQuestion,
                correctAnswers[currentQuestion]];
        }

        for (int i = 0; i < 4; i++)
        {
            answerButtons[i].interactable = false;
        }

        scoreText.text = "Score: " + score;

        if (currentQuestion < 4)
        {
            nextButton.gameObject.SetActive(true);
        }
        else
        {
            feedbackText.text += "\n\nQuiz Completed!";
            feedbackText.text += "\nFinal Score: " + score + "/5";

            retryButton.gameObject.SetActive(true);
        }
    }

    void NextQuestion()
    {
        if (currentQuestion < 4)
        {
            currentQuestion++;
            LoadQuestion();
        }
    }

    public void RestartQuiz()
    {
        currentQuestion = 0;
        score = 0;
        LoadQuestion();
    }
}
