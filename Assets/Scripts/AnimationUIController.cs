using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using TMPro;

public class AnimationUIController : MonoBehaviour
{
    private AdvancedAnimationController animationController;

    private Canvas canvas;

    private TextMeshProUGUI lessonNumberText;
    private TextMeshProUGUI lessonTitleText;
    private TextMeshProUGUI lessonDescriptionText;
    private TextMeshProUGUI speedText;

    private Slider speedSlider;

    private int currentIndex = 0;

    // QUIZ VARIABLES

    private GameObject quizOverlay;
    private TextMeshProUGUI quizQuestionText;
    private TextMeshProUGUI quizProgressText;
    private TextMeshProUGUI quizFeedbackText;
    private TextMeshProUGUI quizScoreText;

    private Button[] answerButtons = new Button[4];

    private int currentQuestion = 0;
    private int score = 0;
    private bool answerSelected = false;
    private bool quizFinished = false;

    private readonly Color navy = new Color(0.025f, 0.055f, 0.12f);
    private readonly Color cardColor = new Color(0.055f, 0.10f, 0.19f, 0.96f);
    private readonly Color blue = new Color(0.12f, 0.38f, 0.85f);
    private readonly Color green = new Color(0.05f, 0.58f, 0.34f);
    private readonly Color orange = new Color(0.90f, 0.43f, 0.08f);
    private readonly Color red = new Color(0.75f, 0.16f, 0.22f);
    private readonly Color teal = new Color(0.0f, 0.65f, 0.65f);

    private readonly string[] principleNames =
    {
        "Squash and Stretch",
        "Anticipation",
        "Staging",
        "Straight Ahead & Pose to Pose",
        "Follow Through & Overlapping Action",
        "Slow In and Slow Out",
        "Arcs",
        "Secondary Action",
        "Timing",
        "Exaggeration",
        "Solid Drawing",
        "Appeal"
    };

    private readonly string[] principleDescriptions =
    {
        "Objects change shape during movement to show weight and flexibility.",
        "A character prepares before performing an action. This makes movement feel natural.",
        "Present the action clearly so the audience understands what is happening.",
        "Straight Ahead creates animation frame by frame. Pose to Pose starts with key poses.",
        "Parts of a character continue moving even after the main body stops.",
        "Movement starts slowly, becomes faster, and slows down before stopping.",
        "Natural movement often follows curved paths instead of straight lines.",
        "Small additional movements make the main action more interesting.",
        "The number of frames controls how fast or slow an animation appears.",
        "Exaggerated movements make animations more expressive and interesting.",
        "Characters should have clear 3D volume, balance, and structure.",
        "Appealing character designs attract attention and create interest."
    };

    // QUIZ QUESTIONS

    private readonly string[] quizQuestions =
    {
        "What is the main purpose of Squash and Stretch?",

        "What does Anticipation show in animation?",

        "What is the main purpose of Staging?",

        "What happens in Follow Through?",

        "What does Timing control in animation?"
    };

    private readonly string[,] quizOptions =
    {
        {
            "Show weight and flexibility",
            "Change character color",
            "Stop the animation",
            "Remove objects"
        },

        {
            "The final result",
            "Preparation before an action",
            "Changing the background",
            "Changing object color"
        },

        {
            "Hide the character",
            "Make animation slower",
            "Present the action clearly",
            "Remove unnecessary frames"
        },

        {
            "All movement stops together",
            "Parts continue moving after the body stops",
            "The character disappears",
            "The object changes color"
        },

        {
            "Character appearance",
            "Background brightness",
            "Object size",
            "The speed and duration of movement"
        }
    };

    private readonly int[] correctAnswers =
    {
        0, 1, 2, 1, 3
    };

    private void Start()
    {
        animationController = GetComponent<AdvancedAnimationController>();

        if (animationController == null)
        {
            Debug.LogError("AdvancedAnimationController not found!");
            return;
        }

        CreateEventSystem();
        CreateCanvas();
        UpdateLessonUI();
    }

    // EVENT SYSTEM

    private void CreateEventSystem()
    {
        if (EventSystem.current != null)
            return;

        GameObject eventSystemObject = new GameObject("EventSystem");

        eventSystemObject.AddComponent<EventSystem>();
        eventSystemObject.AddComponent<StandaloneInputModule>();
    }

    // CANVAS

    private void CreateCanvas()
    {
        GameObject canvasObject = new GameObject("AnimationStudioCanvas");

        canvasObject.transform.SetParent(transform, false);

        canvas = canvasObject.AddComponent<Canvas>();

        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();

        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObject.AddComponent<GraphicRaycaster>();

        CreateHeader(canvasObject.transform);
        CreateLessonPanel(canvasObject.transform);
        CreateControlsPanel(canvasObject.transform);
    }

    // HEADER

    private void CreateHeader(Transform parent)
    {
        GameObject panel = CreatePanel(
            "HeaderPanel",
            parent,
            new Vector2(0, 0.925f),
            new Vector2(1, 1),
            navy
        );

        CreateText(
            "AppTitle",
            panel.transform,
            "AniMotion AR",
            42,
            FontStyles.Bold,
            new Vector2(0.04f, 0.35f),
            new Vector2(0.68f, 0.95f),
            TextAlignmentOptions.Left
        );

        CreateText(
            "Subtitle",
            panel.transform,
            "ADVANCED ANIMATION STUDIO",
            17,
            FontStyles.Normal,
            new Vector2(0.04f, 0.05f),
            new Vector2(0.72f, 0.38f),
            TextAlignmentOptions.Left
        );

        Button homeButton = CreateButton(
            "HOME",
            panel.transform,
            new Vector2(0.79f, 0.20f),
            new Vector2(0.96f, 0.80f),
            teal,
            22
        );

        homeButton.onClick.AddListener(OpenHome);
    }

    // LESSON PANEL

    private void CreateLessonPanel(Transform parent)
    {
        GameObject panel = CreatePanel(
            "LessonPanel",
            parent,
            new Vector2(0.04f, 0.755f),
            new Vector2(0.96f, 0.915f),
            cardColor
        );

        lessonNumberText = CreateText(
            "LessonNumber",
            panel.transform,
            "LESSON 01 / 12",
            22,
            FontStyles.Bold,
            new Vector2(0.05f, 0.73f),
            new Vector2(0.95f, 0.98f),
            TextAlignmentOptions.Left
        );

        lessonTitleText = CreateText(
            "LessonTitle",
            panel.transform,
            "Squash and Stretch",
            34,
            FontStyles.Bold,
            new Vector2(0.05f, 0.43f),
            new Vector2(0.95f, 0.75f),
            TextAlignmentOptions.Left
        );

        lessonDescriptionText = CreateText(
            "LessonDescription",
            panel.transform,
            "",
            21,
            FontStyles.Normal,
            new Vector2(0.05f, 0.05f),
            new Vector2(0.95f, 0.40f),
            TextAlignmentOptions.TopLeft
        );
    }

    // CONTROLS PANEL

    private void CreateControlsPanel(Transform parent)
    {
        GameObject panel = CreatePanel(
            "ControlsPanel",
            parent,
            new Vector2(0.04f, 0.015f),
            new Vector2(0.96f, 0.265f),
            navy
        );

        Button previousButton = CreateButton(
            "PREVIOUS",
            panel.transform,
            new Vector2(0.04f, 0.78f),
            new Vector2(0.46f, 0.94f),
            new Color(0.12f, 0.25f, 0.42f),
            23
        );

        previousButton.onClick.AddListener(PreviousLesson);

        Button nextButton = CreateButton(
            "NEXT",
            panel.transform,
            new Vector2(0.54f, 0.78f),
            new Vector2(0.96f, 0.94f),
            blue,
            23
        );

        nextButton.onClick.AddListener(NextLesson);

        Button playButton = CreateButton(
            "PLAY",
            panel.transform,
            new Vector2(0.04f, 0.51f),
            new Vector2(0.32f, 0.70f),
            green,
            24
        );

        playButton.onClick.AddListener(
            () => animationController.PlayAnimation()
        );

        Button pauseButton = CreateButton(
            "PAUSE",
            panel.transform,
            new Vector2(0.36f, 0.51f),
            new Vector2(0.64f, 0.70f),
            orange,
            24
        );

        pauseButton.onClick.AddListener(
            () => animationController.PauseAnimation()
        );

        Button resetButton = CreateButton(
            "RESET",
            panel.transform,
            new Vector2(0.68f, 0.51f),
            new Vector2(0.96f, 0.70f),
            red,
            24
        );

        resetButton.onClick.AddListener(
            () => animationController.ResetAnimation()
        );

        speedText = CreateText(
            "SpeedLabel",
            panel.transform,
            "Animation Speed: 1.0x",
            21,
            FontStyles.Bold,
            new Vector2(0.05f, 0.32f),
            new Vector2(0.95f, 0.46f),
            TextAlignmentOptions.Center
        );

        CreateSpeedSlider(panel.transform);

        // FINAL QUIZ BUTTON

        Button quizButton = CreateButton(
            "FINAL QUIZ",
            panel.transform,
            new Vector2(0.25f, 0.03f),
            new Vector2(0.75f, 0.22f),
            teal,
            23
        );

        quizButton.onClick.AddListener(OpenQuiz);
    }

    // SPEED SLIDER

    private void CreateSpeedSlider(Transform parent)
    {
        GameObject sliderObject = new GameObject("SpeedSlider");

        sliderObject.transform.SetParent(parent, false);

        RectTransform rect = sliderObject.AddComponent<RectTransform>();

        rect.anchorMin = new Vector2(0.12f, 0.23f);
        rect.anchorMax = new Vector2(0.88f, 0.30f);

        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        speedSlider = sliderObject.AddComponent<Slider>();

        Image background = sliderObject.AddComponent<Image>();
        background.color = new Color(0.15f, 0.22f, 0.32f);

        GameObject fillArea = new GameObject("FillArea");
        fillArea.transform.SetParent(sliderObject.transform, false);

        RectTransform fillAreaRect = fillArea.AddComponent<RectTransform>();

        fillAreaRect.anchorMin = Vector2.zero;
        fillAreaRect.anchorMax = Vector2.one;
        fillAreaRect.offsetMin = new Vector2(5, 5);
        fillAreaRect.offsetMax = new Vector2(-5, -5);

        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(fillArea.transform, false);

        RectTransform fillRect = fill.AddComponent<RectTransform>();

        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;

        Image fillImage = fill.AddComponent<Image>();
        fillImage.color = new Color(0.15f, 0.55f, 0.95f);

        GameObject handleArea = new GameObject("HandleArea");
        handleArea.transform.SetParent(sliderObject.transform, false);

        RectTransform handleAreaRect = handleArea.AddComponent<RectTransform>();

        handleAreaRect.anchorMin = Vector2.zero;
        handleAreaRect.anchorMax = Vector2.one;
        handleAreaRect.offsetMin = new Vector2(5, 0);
        handleAreaRect.offsetMax = new Vector2(-5, 0);

        GameObject handle = new GameObject("Handle");
        handle.transform.SetParent(handleArea.transform, false);

        RectTransform handleRect = handle.AddComponent<RectTransform>();

        handleRect.sizeDelta = new Vector2(36, 36);

        Image handleImage = handle.AddComponent<Image>();
        handleImage.color = Color.white;

        speedSlider.fillRect = fillRect;
        speedSlider.handleRect = handleRect;
        speedSlider.targetGraphic = handleImage;

        speedSlider.minValue = 0.25f;
        speedSlider.maxValue = 2.5f;
        speedSlider.value = 1f;

        speedSlider.onValueChanged.AddListener(ChangeSpeed);
    }

    // UPDATE LESSON

    private void UpdateLessonUI()
    {
        lessonNumberText.text =
            "LESSON " + (currentIndex + 1).ToString("00") + " / 12";

        lessonTitleText.text = principleNames[currentIndex];

        lessonDescriptionText.text =
            principleDescriptions[currentIndex];
    }

    // NAVIGATION

    private void NextLesson()
    {
        if (currentIndex >= 11)
            return;

        currentIndex++;

        animationController.ShowPrinciple(currentIndex);

        UpdateLessonUI();
    }

    private void PreviousLesson()
    {
        if (currentIndex <= 0)
            return;

        currentIndex--;

        animationController.ShowPrinciple(currentIndex);

        UpdateLessonUI();
    }

    // SPEED

    private void ChangeSpeed(float value)
    {
        animationController.SetAnimationSpeed(value);

        speedText.text =
            "Animation Speed: " + value.ToString("F1") + "x";
    }

    // HOME

    private void OpenHome()
    {
        SceneManager.LoadScene("Home");
    }

    // ===================================
    // FINAL QUIZ SYSTEM
    // ===================================

    private void OpenQuiz()
    {
        if (quizOverlay != null)
            return;

        currentQuestion = 0;
        score = 0;
        answerSelected = false;
        quizFinished = false;

        CreateQuizUI();

        ShowQuestion();
    }

    private void CreateQuizUI()
    {
        quizOverlay = new GameObject("FinalQuizOverlay");

        quizOverlay.transform.SetParent(canvas.transform, false);

        RectTransform overlayRect =
            quizOverlay.AddComponent<RectTransform>();

        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.offsetMin = Vector2.zero;
        overlayRect.offsetMax = Vector2.zero;

        Image overlayImage = quizOverlay.AddComponent<Image>();
        overlayImage.color = new Color(0, 0, 0, 0.88f);

        GameObject quizPanel = CreatePanel(
            "QuizPanel",
            quizOverlay.transform,
            new Vector2(0.06f, 0.19f),
            new Vector2(0.94f, 0.81f),
            cardColor
        );

        CreateText(
            "QuizTitle",
            quizPanel.transform,
            "FINAL QUIZ",
            38,
            FontStyles.Bold,
            new Vector2(0.05f, 0.86f),
            new Vector2(0.95f, 0.98f),
            TextAlignmentOptions.Center
        );

        quizProgressText = CreateText(
            "QuizProgress",
            quizPanel.transform,
            "QUESTION 1 / 5",
            23,
            FontStyles.Bold,
            new Vector2(0.05f, 0.75f),
            new Vector2(0.95f, 0.84f),
            TextAlignmentOptions.Center
        );

        quizQuestionText = CreateText(
            "QuizQuestion",
            quizPanel.transform,
            "",
            27,
            FontStyles.Bold,
            new Vector2(0.07f, 0.57f),
            new Vector2(0.93f, 0.74f),
            TextAlignmentOptions.Center
        );

        float top = 0.53f;
        float height = 0.095f;
        float gap = 0.018f;

        for (int i = 0; i < 4; i++)
        {
            int answerIndex = i;

            float yMax = top - i * (height + gap);
            float yMin = yMax - height;

            answerButtons[i] = CreateButton(
                "ANSWER " + (i + 1),
                quizPanel.transform,
                new Vector2(0.08f, yMin),
                new Vector2(0.92f, yMax),
                new Color(0.12f, 0.25f, 0.42f),
                19
            );

            answerButtons[i].onClick.AddListener(
                () => SelectAnswer(answerIndex)
            );
        }

        quizFeedbackText = CreateText(
            "QuizFeedback",
            quizPanel.transform,
            "",
            22,
            FontStyles.Bold,
            new Vector2(0.06f, 0.055f),
            new Vector2(0.94f, 0.15f),
            TextAlignmentOptions.Center
        );

        quizScoreText = CreateText(
            "QuizScore",
            quizPanel.transform,
            "",
            24,
            FontStyles.Bold,
            new Vector2(0.06f, 0.36f),
            new Vector2(0.94f, 0.48f),
            TextAlignmentOptions.Center
        );

        Button nextButton = CreateButton(
            "NEXT",
            quizPanel.transform,
            new Vector2(0.54f, 0.005f),
            new Vector2(0.92f, 0.09f),
            blue,
            22
        );

        nextButton.onClick.AddListener(NextQuizQuestion);

        Button closeButton = CreateButton(
            "CLOSE",
            quizPanel.transform,
            new Vector2(0.08f, 0.005f),
            new Vector2(0.46f, 0.09f),
            red,
            22
        );

        closeButton.onClick.AddListener(CloseQuiz);
    }

    private void ShowQuestion()
    {
        answerSelected = false;

        quizProgressText.text =
            "QUESTION " + (currentQuestion + 1) + " / 5";

        quizQuestionText.text =
            quizQuestions[currentQuestion];

        quizFeedbackText.text = "";
        quizScoreText.text = "";

        for (int i = 0; i < 4; i++)
        {
            TextMeshProUGUI label =
                answerButtons[i].GetComponentInChildren<TextMeshProUGUI>();

            label.text = quizOptions[currentQuestion, i];

            answerButtons[i].interactable = true;

            Image image = answerButtons[i].GetComponent<Image>();

            image.color = new Color(0.12f, 0.25f, 0.42f);
        }
    }

    private void SelectAnswer(int selectedAnswer)
    {
        if (answerSelected || quizFinished)
            return;

        answerSelected = true;

        bool correct =
            selectedAnswer == correctAnswers[currentQuestion];

        if (correct)
        {
            score++;

            quizFeedbackText.text = "Correct Answer! Great Job!";
            quizFeedbackText.color = Color.green;
        }
        else
        {
            quizFeedbackText.text = "Incorrect! Try the next question.";
            quizFeedbackText.color = new Color(1f, 0.45f, 0.45f);
        }

        for (int i = 0; i < 4; i++)
        {
            answerButtons[i].interactable = false;

            Image image = answerButtons[i].GetComponent<Image>();

            if (i == correctAnswers[currentQuestion])
            {
                image.color = green;
            }
            else if (i == selectedAnswer && !correct)
            {
                image.color = red;
            }
        }

        quizScoreText.text = "Current Score: " + score + " / 5";
    }

    private void NextQuizQuestion()
    {
        if (!answerSelected)
        {
            quizFeedbackText.text = "Please select an answer first!";
            quizFeedbackText.color = orange;
            return;
        }

        if (currentQuestion < 4)
        {
            currentQuestion++;

            ShowQuestion();
        }
        else
        {
            ShowQuizResult();
        }
    }

    private void ShowQuizResult()
    {
        quizFinished = true;

        quizProgressText.text = "QUIZ COMPLETED";

        quizQuestionText.text = "Well Done!";

        for (int i = 0; i < 4; i++)
        {
            answerButtons[i].gameObject.SetActive(false);
        }

        quizFeedbackText.text = "You completed the Final Quiz!";
        quizFeedbackText.color = Color.white;

        quizScoreText.text =
            "FINAL SCORE\n" + score + " / 5\n" +
            ((score / 5f) * 100f).ToString("F0") + "%";

        Button retryButton = CreateButton(
            "RETRY QUIZ",
            quizOverlay.transform.GetChild(0),
            new Vector2(0.08f, 0.20f),
            new Vector2(0.46f, 0.31f),
            green,
            20
        );

        retryButton.onClick.AddListener(RetryQuiz);
    }

    private void RetryQuiz()
    {
        currentQuestion = 0;
        score = 0;
        answerSelected = false;
        quizFinished = false;

        for (int i = 0; i < 4; i++)
        {
            answerButtons[i].gameObject.SetActive(true);
        }

        ShowQuestion();
    }

    private void CloseQuiz()
    {
        if (quizOverlay != null)
        {
            Destroy(quizOverlay);
            quizOverlay = null;
        }
    }

    // ===================================
    // UI HELPER METHODS
    // ===================================

    private GameObject CreatePanel(
        string objectName,
        Transform parent,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Color color)
    {
        GameObject panel = new GameObject(objectName);

        panel.transform.SetParent(parent, false);

        RectTransform rect = panel.AddComponent<RectTransform>();

        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;

        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image image = panel.AddComponent<Image>();
        image.color = color;

        return panel;
    }

    private TextMeshProUGUI CreateText(
        string objectName,
        Transform parent,
        string content,
        float fontSize,
        FontStyles style,
        Vector2 anchorMin,
        Vector2 anchorMax,
        TextAlignmentOptions alignment)
    {
        GameObject textObject = new GameObject(objectName);

        textObject.transform.SetParent(parent, false);

        RectTransform rect = textObject.AddComponent<RectTransform>();

        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;

        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        TextMeshProUGUI text =
            textObject.AddComponent<TextMeshProUGUI>();

        text.text = content;
        text.fontSize = fontSize;
        text.fontStyle = style;
        text.color = Color.white;
        text.alignment = alignment;
        text.textWrappingMode = TextWrappingModes.Normal;

        return text;
    }

    private Button CreateButton(
        string buttonText,
        Transform parent,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Color buttonColor,
        float fontSize)
    {
        GameObject buttonObject =
            new GameObject(buttonText + "Button");

        buttonObject.transform.SetParent(parent, false);

        RectTransform rect =
            buttonObject.AddComponent<RectTransform>();

        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;

        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image image = buttonObject.AddComponent<Image>();
        image.color = buttonColor;

        Button button = buttonObject.AddComponent<Button>();

        ColorBlock colors = button.colors;

        colors.normalColor = buttonColor;

        colors.highlightedColor =
            Color.Lerp(buttonColor, Color.white, 0.2f);

        colors.pressedColor = buttonColor * 0.75f;

        button.colors = colors;

        TextMeshProUGUI label = CreateText(
            "ButtonText",
            buttonObject.transform,
            buttonText,
            fontSize,
            FontStyles.Bold,
            Vector2.zero,
            Vector2.one,
            TextAlignmentOptions.Center
        );

        label.raycastTarget = false;

        return button;
    }
}