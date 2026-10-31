using UnityEngine;
using TMPro;

public class KeyframeQuizManager : MonoBehaviour
{
    public TMP_Text questionText;
    public TMP_Text feedbackText;

    public GameObject quizPanel;

    // Open Quiz Panel
    public void OpenQuiz()
    {
        quizPanel.SetActive(true);

        feedbackText.text = "";
        questionText.text =
            "Question 1: What is a keyframe in computer animation?";
    }

    // Correct Answer - A
    public void CheckAnswerA()
    {
        feedbackText.text =
            "Correct! A keyframe defines an important position of an object at a specific time.";

        feedbackText.color = Color.green;
    }

    // Wrong Answer - B
    public void CheckAnswerB()
    {
        feedbackText.text =
            "Incorrect! A keyframe can define any important point in an animation, not only the final point.";

        feedbackText.color = Color.red;
    }

    // Wrong Answer - C
    public void CheckAnswerC()
    {
        feedbackText.text =
            "Incorrect! A keyframe defines animation properties, not only the object's colour.";

        feedbackText.color = Color.red;
    }

    // Wrong Answer - D
    public void CheckAnswerD()
    {
        feedbackText.text =
            "Incorrect! A keyframe can define position, rotation, scale and other properties.";

        feedbackText.color = Color.red;
    }

    // Close Quiz Panel
    public void CloseQuiz()
    {
        quizPanel.SetActive(false);
    }
}