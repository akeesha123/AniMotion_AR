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

    // -----------------------------------
    // EVENT SYSTEM
    // -----------------------------------

    private void CreateEventSystem()
    {
        if (EventSystem.current != null)
            return;

        GameObject eventSystemObject = new GameObject("EventSystem");

        eventSystemObject.AddComponent<EventSystem>();
        eventSystemObject.AddComponent<StandaloneInputModule>();
    }

    // -----------------------------------
    // CANVAS
    // -----------------------------------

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

    // -----------------------------------
    // HEADER
    // -----------------------------------

    private void CreateHeader(Transform parent)
    {
        GameObject panel = CreatePanel(
            "HeaderPanel",
            parent,
            new Vector2(0, 1),
            new Vector2(1, 1),
            new Vector2(0, 0),
            new Vector2(0, -140),
            new Color(0.035f, 0.07f, 0.15f, 0.96f)
        );

        CreateText(
            "AppTitle",
            panel.transform,
            "AniMotion AR",
            48,
            FontStyles.Bold,
            new Vector2(0.04f, 0.1f),
            new Vector2(0.75f, 0.9f),
            TextAlignmentOptions.Left
        );

        CreateText(
            "Subtitle",
            panel.transform,
            "ADVANCED ANIMATION STUDIO",
            20,
            FontStyles.Normal,
            new Vector2(0.04f, 0.0f),
            new Vector2(0.75f, 0.35f),
            TextAlignmentOptions.Left
        );

        Button homeButton = CreateButton(
            "HOME",
            panel.transform,
            new Vector2(0.78f, 0.2f),
            new Vector2(0.96f, 0.8f),
            new Color(0.12f, 0.28f, 0.48f)
        );

        homeButton.onClick.AddListener(OpenHome);
    }

    // -----------------------------------
    // LESSON PANEL
    // -----------------------------------

    private void CreateLessonPanel(Transform parent)
    {
        GameObject panel = CreatePanel(
            "LessonPanel",
            parent,
            new Vector2(0.04f, 0.66f),
            new Vector2(0.96f, 0.88f),
            Vector2.zero,
            Vector2.zero,
            new Color(0.035f, 0.09f, 0.19f, 0.94f)
        );

        lessonNumberText = CreateText(
            "LessonNumber",
            panel.transform,
            "LESSON 01 / 12",
            23,
            FontStyles.Bold,
            new Vector2(0.05f, 0.75f),
            new Vector2(0.95f, 0.95f),
            TextAlignmentOptions.Left
        );

        lessonTitleText = CreateText(
            "LessonTitle",
            panel.transform,
            "Squash and Stretch",
            38,
            FontStyles.Bold,
            new Vector2(0.05f, 0.48f),
            new Vector2(0.95f, 0.76f),
            TextAlignmentOptions.Left
        );

        lessonDescriptionText = CreateText(
            "LessonDescription",
            panel.transform,
            "",
            24,
            FontStyles.Normal,
            new Vector2(0.05f, 0.05f),
            new Vector2(0.95f, 0.45f),
            TextAlignmentOptions.TopLeft
        );
    }

    // -----------------------------------
    // CONTROL PANEL
    // -----------------------------------

    private void CreateControlsPanel(Transform parent)
    {
        GameObject panel = CreatePanel(
            "ControlsPanel",
            parent,
            new Vector2(0.04f, 0.025f),
            new Vector2(0.96f, 0.22f),
            Vector2.zero,
            Vector2.zero,
            new Color(0.035f, 0.07f, 0.15f, 0.97f)
        );

        // Previous Button

        Button previousButton = CreateButton(
            "PREVIOUS",
            panel.transform,
            new Vector2(0.04f, 0.68f),
            new Vector2(0.32f, 0.9f),
            new Color(0.12f, 0.25f, 0.42f)
        );

        previousButton.onClick.AddListener(PreviousLesson);

        // Next Button

        Button nextButton = CreateButton(
            "NEXT",
            panel.transform,
            new Vector2(0.68f, 0.68f),
            new Vector2(0.96f, 0.9f),
            new Color(0.12f, 0.35f, 0.65f)
        );

        nextButton.onClick.AddListener(NextLesson);

        // Play Button

        Button playButton = CreateButton(
            "PLAY",
            panel.transform,
            new Vector2(0.04f, 0.40f),
            new Vector2(0.32f, 0.63f),
            new Color(0.05f, 0.48f, 0.32f)
        );

        playButton.onClick.AddListener(
            () => animationController.PlayAnimation()
        );

        // Pause Button

        Button pauseButton = CreateButton(
            "PAUSE",
            panel.transform,
            new Vector2(0.36f, 0.40f),
            new Vector2(0.64f, 0.63f),
            new Color(0.55f, 0.35f, 0.08f)
        );

        pauseButton.onClick.AddListener(
            () => animationController.PauseAnimation()
        );

        // Reset Button

        Button resetButton = CreateButton(
            "RESET",
            panel.transform,
            new Vector2(0.68f, 0.40f),
            new Vector2(0.96f, 0.63f),
            new Color(0.55f, 0.15f, 0.20f)
        );

        resetButton.onClick.AddListener(
            () => animationController.ResetAnimation()
        );

        // Speed Label

        speedText = CreateText(
            "SpeedLabel",
            panel.transform,
            "Animation Speed: 1.0x",
            22,
            FontStyles.Bold,
            new Vector2(0.05f, 0.20f),
            new Vector2(0.95f, 0.37f),
            TextAlignmentOptions.Center
        );

        // Speed Slider

        GameObject sliderObject = new GameObject("SpeedSlider");

        sliderObject.transform.SetParent(panel.transform, false);

        RectTransform sliderRect =
            sliderObject.AddComponent<RectTransform>();

        sliderRect.anchorMin = new Vector2(0.12f, 0.05f);
        sliderRect.anchorMax = new Vector2(0.88f, 0.18f);
        sliderRect.offsetMin = Vector2.zero;
        sliderRect.offsetMax = Vector2.zero;

        speedSlider = sliderObject.AddComponent<Slider>();

        Image sliderBackground = sliderObject.AddComponent<Image>();
        sliderBackground.color = new Color(0.15f, 0.22f, 0.32f);

        GameObject fillArea = new GameObject("FillArea");
        fillArea.transform.SetParent(sliderObject.transform, false);

        RectTransform fillAreaRect =
            fillArea.AddComponent<RectTransform>();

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

        RectTransform handleAreaRect =
            handleArea.AddComponent<RectTransform>();

        handleAreaRect.anchorMin = Vector2.zero;
        handleAreaRect.anchorMax = Vector2.one;
        handleAreaRect.offsetMin = new Vector2(5, 0);
        handleAreaRect.offsetMax = new Vector2(-5, 0);

        GameObject handle = new GameObject("Handle");
        handle.transform.SetParent(handleArea.transform, false);

        RectTransform handleRect =
            handle.AddComponent<RectTransform>();

        handleRect.sizeDelta = new Vector2(30, 30);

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

    // -----------------------------------
    // UPDATE LESSON
    // -----------------------------------

    private void UpdateLessonUI()
    {
        lessonNumberText.text =
            "LESSON " + (currentIndex + 1).ToString("00") + " / 12";

        lessonTitleText.text = principleNames[currentIndex];

        lessonDescriptionText.text =
            principleDescriptions[currentIndex];
    }

    // -----------------------------------
    // NAVIGATION
    // -----------------------------------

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

    // -----------------------------------
    // SPEED
    // -----------------------------------

    private void ChangeSpeed(float value)
    {
        animationController.SetAnimationSpeed(value);

        speedText.text = "Animation Speed: " + value.ToString("F1") + "x";
    }

    // -----------------------------------
    // HOME
    // -----------------------------------

    private void OpenHome()
    {
        SceneManager.LoadScene("Home");
    }

    // -----------------------------------
    // UI HELPER METHODS
    // -----------------------------------

    private GameObject CreatePanel(
        string objectName,
        Transform parent,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 positionMin,
        Vector2 positionMax,
        Color color)
    {
        GameObject panel = new GameObject(objectName);

        panel.transform.SetParent(parent, false);

        RectTransform rect = panel.AddComponent<RectTransform>();

        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;

        rect.offsetMin = positionMin;
        rect.offsetMax = positionMax;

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

        RectTransform rect =
            textObject.AddComponent<RectTransform>();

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
        Color buttonColor)
    {
        GameObject buttonObject = new GameObject(buttonText + "Button");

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
        colors.highlightedColor = new Color(
            buttonColor.r + 0.1f,
            buttonColor.g + 0.1f,
            buttonColor.b + 0.1f
        );

        colors.pressedColor = buttonColor * 0.8f;

        button.colors = colors;

        TextMeshProUGUI label = CreateText(
            "ButtonText",
            buttonObject.transform,
            buttonText,
            23,
            FontStyles.Bold,
            Vector2.zero,
            Vector2.one,
            TextAlignmentOptions.Center
        );

        label.raycastTarget = false;

        return button;
    }
}