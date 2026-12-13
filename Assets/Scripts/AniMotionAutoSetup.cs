using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
#if UNITY_XR_ARFOUNDATION
using Unity.XR.CoreUtils;
using UnityEngine.XR.ARFoundation;
#endif

public class AniMotionAutoSetup : MonoBehaviour
{
    public enum DemoTarget { Cube, Sphere }
    public enum AnimMode { Bounce, Rotate, Scale }

    [System.Serializable]
    public struct QuizQuestion
    {
        public string question;
        public string[] options;
        public int correctIndex;
    }

    [Header("Scene Navigation")]
    public string homeSceneName = "Home";

    [Header("Runtime State")]
    public DemoTarget currentTarget = DemoTarget.Cube;
    public AnimMode currentMode = AnimMode.Bounce;
    public float speedMultiplier = 1f;

    private GameObject cubeObj;
    private GameObject sphereObj;
    private GameObject demoRoot;
    private Camera activeCamera;

    private Vector3 cubeBasePos = new Vector3(-0.35f, 0f, 1.8f);
    private Vector3 sphereBasePos = new Vector3(0.35f, 0f, 1.8f);
    private float animTimer = 0f;

    // UI References
    private Text infoText;
    private Text statusText;
    private GameObject quizPanel;
    private Text quizQuestionText;
    private Text quizScoreText;
    private Text quizFeedbackText;
    private Button[] quizOptionButtons = new Button[4];
    private Text[] quizOptionLabels = new Text[4];

    // 5 Animation Quiz Questions
    private List<QuizQuestion> questions = new List<QuizQuestion>();
    private int currentQuestionIndex = 0;
    private int score = 0;
    private bool answeredCurrent = false;

    void Awake()
    {
        InitQuizQuestions();
        SetupEnvironmentAndCamera();
        CreateDemoObjects();
        CreateAutoUI();
        UpdateExplanationAndStatus();
    }

    void InitQuizQuestions()
    {
        questions.Clear();

        questions.Add(new QuizQuestion
        {
            question = "1. What is Computer Animation?",
            options = new[]
            {
                "Creating illusion of motion by changing frames/properties over time",
                "Printing static images on paper",
                "Compiling C# scripts into APK",
                "Deleting scene cameras"
            },
            correctIndex = 0
        });

        questions.Add(new QuizQuestion
        {
            question = "2. Which transform property moves an object from one place to another?",
            options = new[] { "Scale", "Position", "Color", "Shader" },
            correctIndex = 1
        });

        questions.Add(new QuizQuestion
        {
            question = "3. What does changing Scale do to an object?",
            options = new[] { "Rotates on Y-axis", "Changes size (bigger/smaller)", "Changes camera FOV", "Loads next scene" },
            correctIndex = 1
        });

        questions.Add(new QuizQuestion
        {
            question = "4. How does 2x speed affect an animation compared to 1x?",
            options = new[] { "Half as fast", "Twice as fast", "Stops animation", "Reverses gravity" },
            correctIndex = 1
        });

        questions.Add(new QuizQuestion
        {
            question = "5. What is a Keyframe in animation?",
            options = new[]
            {
                "A frame that defines a key state (position/rotation/scale) at a time",
                "A keyboard shortcut to quit Unity",
                "A type of 3D mesh collider",
                "An audio clip format"
            },
            correctIndex = 0
        });
    }

    Material CreateSafeMaterial(Color color)
    {
        Shader sh = Shader.Find("Universal Render Pipeline/Lit");
        if (sh == null) sh = Shader.Find("Standard");
        if (sh == null) sh = Shader.Find("Unlit/Color");

        Material mat = new Material(sh);
        if (mat.HasProperty("_BaseColor"))
            mat.SetColor("_BaseColor", color);
        if (mat.HasProperty("_Color"))
            mat.SetColor("_Color", color);
        return mat;
    }

    void SetupEnvironmentAndCamera()
    {
        if (FindAnyObjectByType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        if (FindAnyObjectByType<Light>() == null)
        {
            GameObject lightGo = new GameObject("Directional Light");
            Light l = lightGo.AddComponent<Light>();
            l.type = LightType.Directional;
            l.intensity = 1.1f;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }

#if UNITY_XR_ARFOUNDATION
        // Parana standalone Main Camera ekak thiyenawa nam XR Origin camera conflict nowenna disable karanawa
        foreach (Camera c in FindObjectsByType<Camera>(FindObjectsSortMode.None))
        {
            if (c.GetComponentInParent<XROrigin>() == null)
            {
                c.gameObject.SetActive(false);
            }
        }

        if (FindAnyObjectByType<ARSession>() == null)
        {
            GameObject arSessionGo = new GameObject("AR Session");
            arSessionGo.AddComponent<ARSession>();
            arSessionGo.AddComponent<ARInputManager>();
        }

        XROrigin xrOrigin = FindAnyObjectByType<XROrigin>();
        if (xrOrigin == null)
        {
            GameObject xrGo = new GameObject("XR Origin");
            xrOrigin = xrGo.AddComponent<XROrigin>();

            GameObject offsetGo = new GameObject("Camera Offset");
            offsetGo.transform.SetParent(xrGo.transform, false);

            GameObject camGo = new GameObject("Main Camera");
            camGo.transform.SetParent(offsetGo.transform, false);
            camGo.tag = "MainCamera";

            Camera cam = camGo.AddComponent<Camera>();
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 100f;

            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<ARCameraManager>();
            camGo.AddComponent<ARCameraBackground>();

            xrOrigin.Camera = cam;
            xrOrigin.CameraFloorOffsetObject = offsetGo;
            activeCamera = cam;
        }
        else
        {
            activeCamera = xrOrigin.Camera != null ? xrOrigin.Camera : Camera.main;
            if (activeCamera != null)
            {
                if (activeCamera.GetComponent<ARCameraManager>() == null)
                    activeCamera.gameObject.AddComponent<ARCameraManager>();
                if (activeCamera.GetComponent<ARCameraBackground>() == null)
                    activeCamera.gameObject.AddComponent<ARCameraBackground>();
            }
        }
#else
        Camera existingCam = Camera.main;
        if (existingCam == null)
        {
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            existingCam = camGo.AddComponent<Camera>();
            existingCam.clearFlags = CameraClearFlags.SolidColor;
            existingCam.backgroundColor = new Color(0.10f, 0.12f, 0.18f, 1f);
            existingCam.nearClipPlane = 0.05f;
            existingCam.farClipPlane = 100f;
            camGo.AddComponent<AudioListener>();
        }
        activeCamera = existingCam;
#endif

        demoRoot = new GameObject("AR_Demo_Root");
        if (activeCamera != null)
        {
            demoRoot.transform.position = activeCamera.transform.position + activeCamera.transform.forward * 1.8f;
            demoRoot.transform.rotation = Quaternion.identity;
        }
    }

    void CreateDemoObjects()
    {
        cubeObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cubeObj.name = "DemoCube";
        cubeObj.transform.SetParent(demoRoot.transform, false);
        cubeObj.transform.localPosition = cubeBasePos;
        cubeObj.transform.localScale = Vector3.one * 0.35f;
        cubeObj.GetComponent<Renderer>().material = CreateSafeMaterial(new Color(0.15f, 0.85f, 0.45f));

        sphereObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sphereObj.name = "DemoSphere";
        sphereObj.transform.SetParent(demoRoot.transform, false);
        sphereObj.transform.localPosition = sphereBasePos;
        sphereObj.transform.localScale = Vector3.one * 0.38f;
        sphereObj.GetComponent<Renderer>().material = CreateSafeMaterial(new Color(0.25f, 0.60f, 1.00f));
    }

    void Update()
    {
        HandleDesktopCameraControls();
        AnimateTarget();
    }

    void HandleDesktopCameraControls()
    {
        if (activeCamera == null) return;

        float moveSpeed = 2.0f * Time.deltaTime;
        float lookSpeed = 75.0f * Time.deltaTime;
        Vector3 move = Vector3.zero;

#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) move += activeCamera.transform.forward;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) move -= activeCamera.transform.forward;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) move -= activeCamera.transform.right;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) move += activeCamera.transform.right;

            if (kb.qKey.isPressed) activeCamera.transform.Rotate(0f, -lookSpeed, 0f, Space.World);
            if (kb.eKey.isPressed) activeCamera.transform.Rotate(0f, lookSpeed, 0f, Space.World);
        }
#else
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) move += activeCamera.transform.forward;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) move -= activeCamera.transform.forward;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) move -= activeCamera.transform.right;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) move += activeCamera.transform.right;

        if (Input.GetKey(KeyCode.Q)) activeCamera.transform.Rotate(0f, -lookSpeed, 0f, Space.World);
        if (Input.GetKey(KeyCode.E)) activeCamera.transform.Rotate(0f, lookSpeed, 0f, Space.World);
#endif

        if (move != Vector3.zero)
        {
            activeCamera.transform.position += move.normalized * moveSpeed;
        }
    }

    void AnimateTarget()
    {
        animTimer += Time.deltaTime * speedMultiplier;

        GameObject activeObj = (currentTarget == DemoTarget.Cube) ? cubeObj : sphereObj;
        Vector3 basePos = (currentTarget == DemoTarget.Cube) ? cubeBasePos : sphereBasePos;
        float baseScale = (currentTarget == DemoTarget.Cube) ? 0.35f : 0.38f;

        GameObject idleObj = (currentTarget == DemoTarget.Cube) ? sphereObj : cubeObj;
        Vector3 idlePos = (currentTarget == DemoTarget.Cube) ? sphereBasePos : cubeBasePos;
        float idleScale = (currentTarget == DemoTarget.Cube) ? 0.38f : 0.35f;
        idleObj.transform.localPosition = Vector3.Lerp(idleObj.transform.localPosition, idlePos, Time.deltaTime * 8f);
        idleObj.transform.localScale = Vector3.Lerp(idleObj.transform.localScale, Vector3.one * idleScale, Time.deltaTime * 8f);

        switch (currentMode)
        {
            case AnimMode.Bounce:
                float yOffset = Mathf.Abs(Mathf.Sin(animTimer * 2.5f)) * 0.35f;
                activeObj.transform.localPosition = basePos + new Vector3(0f, yOffset, 0f);
                activeObj.transform.localScale = Vector3.one * baseScale;
                break;

            case AnimMode.Rotate:
                activeObj.transform.localPosition = basePos;
                activeObj.transform.localScale = Vector3.one * baseScale;
                activeObj.transform.Rotate(35f * speedMultiplier * Time.deltaTime, 90f * speedMultiplier * Time.deltaTime, 0f);
                break;

            case AnimMode.Scale:
                activeObj.transform.localPosition = basePos;
                float pulse = 1f + 0.35f * Mathf.Sin(animTimer * 3f);
                activeObj.transform.localScale = Vector3.one * (baseScale * pulse);
                break;
        }
    }

    public void SelectCube() { currentTarget = DemoTarget.Cube; UpdateExplanationAndStatus(); }
    public void SelectSphere() { currentTarget = DemoTarget.Sphere; UpdateExplanationAndStatus(); }
    public void SetBounce() { currentMode = AnimMode.Bounce; UpdateExplanationAndStatus(); }
    public void SetRotate() { currentMode = AnimMode.Rotate; UpdateExplanationAndStatus(); }
    public void SetScale() { currentMode = AnimMode.Scale; UpdateExplanationAndStatus(); }
    public void SetSpeed(float spd) { speedMultiplier = spd; UpdateExplanationAndStatus(); }

    public void ResetAll()
    {
        currentTarget = DemoTarget.Cube;
        currentMode = AnimMode.Bounce;
        speedMultiplier = 1f;
        animTimer = 0f;

        if (activeCamera != null)
        {
            activeCamera.transform.position = Vector3.zero;
            activeCamera.transform.rotation = Quaternion.identity;
        }

        if (demoRoot != null && activeCamera != null)
        {
            demoRoot.transform.position = activeCamera.transform.position + activeCamera.transform.forward * 1.8f;
            demoRoot.transform.rotation = Quaternion.identity;
        }

        cubeObj.transform.localPosition = cubeBasePos;
        cubeObj.transform.localRotation = Quaternion.identity;
        cubeObj.transform.localScale = Vector3.one * 0.35f;

        sphereObj.transform.localPosition = sphereBasePos;
        sphereObj.transform.localRotation = Quaternion.identity;
        sphereObj.transform.localScale = Vector3.one * 0.38f;

        UpdateExplanationAndStatus();
    }

    public void GoToHomeScene()
    {
        if (!string.IsNullOrEmpty(homeSceneName))
        {
            SceneManager.LoadScene(homeSceneName);
        }
    }

    public void OpenQuiz()
    {
        if (quizPanel == null) return;
        currentQuestionIndex = 0;
        score = 0;
        quizPanel.SetActive(true);
        DisplayQuestion();
    }

    public void CloseQuiz()
    {
        if (quizPanel != null)
        {
            quizPanel.SetActive(false);
        }
    }

    void DisplayQuestion()
    {
        answeredCurrent = false;

        if (currentQuestionIndex >= questions.Count)
        {
            quizQuestionText.text = "QUIZ COMPLETED!\nGreat job learning Computer Animation basics.";
            quizScoreText.text = $"Final Score: {score} / {questions.Count}";
            quizFeedbackText.text = "Tap 'Restart Quiz' to try again or 'Close' to return to AR Demo.";

            for (int i = 0; i < quizOptionButtons.Length; i++)
            {
                quizOptionButtons[i].gameObject.SetActive(false);
            }
            return;
        }

        QuizQuestion q = questions[currentQuestionIndex];
        quizQuestionText.text = q.question;
        quizScoreText.text = $"Question {currentQuestionIndex + 1} / {questions.Count}   |   Score: {score}";
        quizFeedbackText.text = "Select an answer:";

        for (int i = 0; i < quizOptionButtons.Length; i++)
        {
            bool hasOption = i < q.options.Length;
            quizOptionButtons[i].gameObject.SetActive(hasOption);
            quizOptionButtons[i].interactable = true;
            if (hasOption)
            {
                quizOptionLabels[i].text = q.options[i];
            }
        }
    }

    void OnAnswerSelected(int index)
    {
        if (answeredCurrent || currentQuestionIndex >= questions.Count) return;
        answeredCurrent = true;

        QuizQuestion q = questions[currentQuestionIndex];
        if (index == q.correctIndex)
        {
            score++;
            quizFeedbackText.text = "Correct!";
        }
        else
        {
            quizFeedbackText.text = $"Not quite! Correct answer: {q.options[q.correctIndex]}";
        }

        quizScoreText.text = $"Question {currentQuestionIndex + 1} / {questions.Count}   |   Score: {score}";

        for (int i = 0; i < quizOptionButtons.Length; i++)
        {
            quizOptionButtons[i].interactable = false;
        }

        Invoke(nameof(NextQuestion), 1.1f);
    }

    void NextQuestion()
    {
        currentQuestionIndex++;
        DisplayQuestion();
    }

    void RestartQuiz()
    {
        CancelInvoke(nameof(NextQuestion));
        currentQuestionIndex = 0;
        score = 0;
        DisplayQuestion();
    }

    void UpdateExplanationAndStatus()
    {
        if (infoText != null)
        {
            string targetName = currentTarget == DemoTarget.Cube ? "Cube" : "Sphere";
            string modeExplanation = currentMode switch
            {
                AnimMode.Bounce => $"BOUNCE (Position): Moves the {targetName} up and down along the Y-axis over time.",
                AnimMode.Rotate => $"ROTATE (Rotation): Turns the {targetName} around its axes smoothly over time.",
                AnimMode.Scale => $"SCALE (Size): Expands and shrinks the {targetName} rhythmically over time.",
                _ => ""
            };

            string speedExplanation = speedMultiplier < 0.9f
                ? "0.5x Speed: Slow motion — easier to observe frame-by-frame changes."
                : speedMultiplier > 1.1f
                    ? "2x Speed: Fast motion — animation plays at double speed."
                    : "1x Speed: Normal real-time animation speed.";

            infoText.text =
                $"ACTIVE: {targetName.ToUpper()} | {modeExplanation}\n" +
                $"{speedExplanation}";
        }

        if (statusText != null)
        {
            statusText.text = $"Target: {currentTarget} | Mode: {currentMode} | Speed: {speedMultiplier}x | Move: WASD/Arrows, Turn: Q/E";
        }
    }

    void CreateAutoUI()
    {
        GameObject canvasGo = new GameObject("AutoCanvas");
        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0.5f;

        canvasGo.AddComponent<GraphicRaycaster>();

        Font builtinFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (builtinFont == null) builtinFont = Resources.GetBuiltinResource<Font>("Arial.ttf");

        MakeButton(canvasGo.transform, "HomeBtn", "HOME",
            new Vector2(0.04f, 0.945f), new Vector2(0.28f, 0.988f),
            new Color(0.80f, 0.45f, 0.10f), builtinFont, GoToHomeScene);

        MakeButton(canvasGo.transform, "QuizBtn", "QUIZ (5)",
            new Vector2(0.72f, 0.945f), new Vector2(0.96f, 0.988f),
            new Color(0.55f, 0.25f, 0.85f), builtinFont, OpenQuiz);

        GameObject topPanel = CreatePanel(canvasGo.transform, "TopInfoPanel",
            new Vector2(0.04f, 0.78f), new Vector2(0.96f, 0.935f), new Color(0.05f, 0.08f, 0.16f, 0.90f));

        infoText = CreateLabel(topPanel.transform, "InfoText", "",
            builtinFont, 23, TextAnchor.UpperLeft, Color.white);
        SetFullStretch(infoText.rectTransform, 16f);

        statusText = CreateLabel(topPanel.transform, "StatusText", "",
            builtinFont, 19, TextAnchor.LowerLeft, new Color(0.55f, 0.95f, 0.75f));
        SetFullStretch(statusText.rectTransform, 12f);

        GameObject bottomPanel = CreatePanel(canvasGo.transform, "BottomControlsPanel",
            new Vector2(0.04f, 0.03f), new Vector2(0.96f, 0.24f), new Color(0.05f, 0.08f, 0.16f, 0.88f));

        MakeButton(bottomPanel.transform, "CubeBtn", "CUBE", new Vector2(0.03f, 0.68f), new Vector2(0.24f, 0.92f),
            new Color(0.15f, 0.65f, 0.35f), builtinFont, SelectCube);
        MakeButton(bottomPanel.transform, "SphereBtn", "SPHERE", new Vector2(0.27f, 0.68f), new Vector2(0.48f, 0.92f),
            new Color(0.18f, 0.48f, 0.85f), builtinFont, SelectSphere);
        MakeButton(bottomPanel.transform, "ResetBtn", "RESET", new Vector2(0.75f, 0.68f), new Vector2(0.97f, 0.92f),
            new Color(0.75f, 0.25f, 0.25f), builtinFont, ResetAll);

        MakeButton(bottomPanel.transform, "BounceBtn", "BOUNCE", new Vector2(0.03f, 0.37f), new Vector2(0.32f, 0.62f),
            new Color(0.25f, 0.28f, 0.38f), builtinFont, SetBounce);
        MakeButton(bottomPanel.transform, "RotateBtn", "ROTATE", new Vector2(0.355f, 0.37f), new Vector2(0.645f, 0.62f),
            new Color(0.25f, 0.28f, 0.38f), builtinFont, SetRotate);
        MakeButton(bottomPanel.transform, "ScaleBtn", "SCALE", new Vector2(0.68f, 0.37f), new Vector2(0.97f, 0.62f),
            new Color(0.25f, 0.28f, 0.38f), builtinFont, SetScale);

        MakeButton(bottomPanel.transform, "Spd05Btn", "0.5x", new Vector2(0.03f, 0.06f), new Vector2(0.32f, 0.31f),
            new Color(0.18f, 0.20f, 0.28f), builtinFont, () => SetSpeed(0.5f));
        MakeButton(bottomPanel.transform, "Spd1Btn", "1x", new Vector2(0.355f, 0.06f), new Vector2(0.645f, 0.31f),
            new Color(0.18f, 0.20f, 0.28f), builtinFont, () => SetSpeed(1f));
        MakeButton(bottomPanel.transform, "Spd2Btn", "2x", new Vector2(0.68f, 0.06f), new Vector2(0.97f, 0.31f),
            new Color(0.18f, 0.20f, 0.28f), builtinFont, () => SetSpeed(2f));

        CreateQuizPanel(canvasGo.transform, builtinFont);
    }

    void CreateQuizPanel(Transform canvasParent, Font font)
    {
        quizPanel = CreatePanel(canvasParent, "QuizPanel",
            new Vector2(0.05f, 0.26f), new Vector2(0.95f, 0.76f), new Color(0.07f, 0.10f, 0.20f, 0.97f));

        quizScoreText = CreateLabel(quizPanel.transform, "QuizScoreText", "",
            font, 22, TextAnchor.UpperLeft, new Color(0.55f, 0.95f, 0.75f));
        SetAnchorRect(quizScoreText.rectTransform, new Vector2(0.04f, 0.88f), new Vector2(0.76f, 0.97f));

        MakeButton(quizPanel.transform, "CloseQuizBtn", "CLOSE",
            new Vector2(0.78f, 0.88f), new Vector2(0.96f, 0.97f),
            new Color(0.75f, 0.25f, 0.25f), font, CloseQuiz);

        quizQuestionText = CreateLabel(quizPanel.transform, "QuizQuestionText", "",
            font, 25, TextAnchor.UpperLeft, Color.white);
        SetAnchorRect(quizQuestionText.rectTransform, new Vector2(0.04f, 0.66f), new Vector2(0.96f, 0.86f));

        float[] yTops = { 0.62f, 0.49f, 0.36f, 0.23f };
        float[] yBots = { 0.51f, 0.38f, 0.25f, 0.12f };

        for (int i = 0; i < 4; i++)
        {
            int capturedIdx = i;
            GameObject optGo = new GameObject($"OptionBtn_{i}");
            optGo.transform.SetParent(quizPanel.transform, false);

            RectTransform rt = optGo.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.04f, yBots[i]);
            rt.anchorMax = new Vector2(0.96f, yTops[i]);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            Image img = optGo.AddComponent<Image>();
            img.color = new Color(0.18f, 0.24f, 0.36f);

            Button btn = optGo.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => OnAnswerSelected(capturedIdx));

            Text lbl = CreateLabel(optGo.transform, "Label", "", font, 20, TextAnchor.MiddleLeft, Color.white);
            SetFullStretch(lbl.rectTransform, 10f);

            quizOptionButtons[i] = btn;
            quizOptionLabels[i] = lbl;
        }

        quizFeedbackText = CreateLabel(quizPanel.transform, "QuizFeedbackText", "",
            font, 21, TextAnchor.MiddleLeft, new Color(1f, 0.85f, 0.35f));
        SetAnchorRect(quizFeedbackText.rectTransform, new Vector2(0.04f, 0.02f), new Vector2(0.72f, 0.10f));

        MakeButton(quizPanel.transform, "RestartQuizBtn", "RESTART",
            new Vector2(0.74f, 0.02f), new Vector2(0.96f, 0.10f),
            new Color(0.20f, 0.55f, 0.85f), font, RestartQuiz);

        quizPanel.SetActive(false);
    }

    void SetAnchorRect(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax)
    {
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    GameObject CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        SetAnchorRect(rt, anchorMin, anchorMax);

        Image img = go.AddComponent<Image>();
        img.color = color;
        return go;
    }

    Text CreateLabel(Transform parent, string name, string content, Font font, int fontSize, TextAnchor align, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        Text txt = go.AddComponent<Text>();
        txt.text = content;
        txt.font = font;
        txt.fontSize = fontSize;
        txt.alignment = align;
        txt.color = color;
        txt.horizontalOverflow = HorizontalWrapMode.Wrap;
        txt.verticalOverflow = VerticalWrapMode.Overflow;
        return txt;
    }

    void SetFullStretch(RectTransform rt, float padding)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(padding, padding);
        rt.offsetMax = new Vector2(-padding, -padding);
    }

    void MakeButton(Transform parent, string name, string label, Vector2 anchorMin, Vector2 anchorMax,
        Color bgColor, Font font, UnityEngine.Events.UnityAction onClick)
    {
        GameObject btnGo = new GameObject(name);
        btnGo.transform.SetParent(parent, false);

        RectTransform rt = btnGo.AddComponent<RectTransform>();
        SetAnchorRect(rt, anchorMin, anchorMax);

        Image img = btnGo.AddComponent<Image>();
        img.color = bgColor;

        Button btn = btnGo.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.onClick.AddListener(onClick);

        Text txt = CreateLabel(btnGo.transform, "Label", label, font, 24, TextAnchor.MiddleCenter, Color.white);
        SetFullStretch(txt.rectTransform, 4f);
    }
}