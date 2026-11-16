using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HumanAnimationQuiz : MonoBehaviour
{
    [Header("Quiz UI")]
    public GameObject quizPanel;
    public TMP_Text questionText;
    public Button[] answerButtons;
    public TMP_Text[] answerButtonTexts;
    public TMP_Text scoreText;
    public TMP_Text feedbackText;
    public Button nextQuestionButton;

    private int currentQuestion = 0;
    private int score = 0;
    private bool answered = false;

    private string[] questions =
    {
        "1. Which component controls animations in Unity?",
        "2. Which animation makes a character move on foot?",
        "3. Which animation makes a character move faster?",
        "4. Which function changes animation speed?",
        "5. Which animation makes a character jump?",
        "6. Which animation is used to wave a hand?",
        "7. What does an Idle animation mean?",
        "8. Which component stores animation parameters?",
        "9. What does a Rotation control do?",
        "10. Which UI element is used to select animation speed?"
    };

    private string[,] options =
    {
        { "Animator", "Camera", "Canvas", "Light" },
        { "Jump", "Walk", "Wave", "Idle" },
        { "Idle", "Wave", "Run", "Jump" },
        { "SetTrigger()", "Rotate()", "speed", "Destroy()" },
        { "Wave", "Run", "Jump", "Idle" },
        { "Walk", "Wave", "Run", "Stop" },
        { "Character is resting", "Character is running", "Character is jumping", "Character is waving" },
        { "Animator Controller", "Camera", "Canvas", "Rigidbody" },
        { "Changes direction", "Changes color", "Changes size", "Deletes object" },
        { "Button", "Slider", "Image", "Panel" }
    };

    private int[] correctAnswers =
    {
        0, 1, 2, 2, 2, 1, 0, 0, 0, 1
    };

    void Start()
    {
        quizPanel.SetActive(false);
        nextQuestionButton.onClick.AddListener(NextQuestion);
    }

    public void OpenQuiz()
    {
        quizPanel.SetActive(true);

        currentQuestion = 0;
        score = 0;

        ShowQuestion();
    }

    void ShowQuestion()
    {
        answered = false;

        questionText.text = questions[currentQuestion];

        scoreText.text = "Score: " + score + "/10";

        feedbackText.text = "";

        nextQuestionButton.gameObject.SetActive(false);

        for (int i = 0; i < answerButtons.Length; i++)
        {
            answerButtonTexts[i].text = options[currentQuestion, i];

            answerButtons[i].interactable = true;

            int index = i;

            answerButtons[i].onClick.RemoveAllListeners();

            answerButtons[i].onClick.AddListener(
                () => CheckAnswer(index)
            );
        }
    }

    void CheckAnswer(int selectedAnswer)
    {
        if (answered)
            return;

        answered = true;

        if (selectedAnswer == correctAnswers[currentQuestion])
        {
            score++;

            feedbackText.text = "Correct Answer!";
        }
        else
        {
            feedbackText.text = "Wrong Answer!";
        }

        scoreText.text = "Score: " + score + "/10";

        foreach (Button button in answerButtons)
        {
            button.interactable = false;
        }

        nextQuestionButton.gameObject.SetActive(true);
    }

    void NextQuestion()
    {
        currentQuestion++;

        if (currentQuestion < questions.Length)
        {
            ShowQuestion();
        }
        else
        {
            ShowResult();
        }
    }

    void ShowResult()
    {
        questionText.text = "Quiz Completed!";

        feedbackText.text =
            "Your Final Score: " + score + "/10";

        scoreText.text = "Final Result";

        foreach (Button button in answerButtons)
        {
            button.gameObject.SetActive(false);
        }

        nextQuestionButton.gameObject.SetActive(false);
    }

    public void CloseQuiz()
    {
        quizPanel.SetActive(false);

        foreach (Button button in answerButtons)
        {
            button.gameObject.SetActive(true);
        }
    }
}