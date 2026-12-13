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

public class MiniUniverseStudioAutoSetup : MonoBehaviour
{
    private class PlanetEntry
    {
        public string name;
        public Transform pivot;
        public Transform body;
        public Transform moonPivot;
        public float orbitRadius;
        public float orbitSpeed;
        public float selfSpinSpeed;
        public float angle;
        public float moonAngle;
    }

    private class AsteroidEntry
    {
        public Transform pivot;
        public Transform mesh;
        public float radius;
        public float speed;
        public float angle;
    }

    [System.Serializable]
    public struct QuizQuestion
    {
        public string question;
        public string[] options;
        public int correctIndex;
    }

    [Header("Scene Navigation")]
    public string homeSceneName = "Home";

    [Header("Universe Settings")]
    public float orbitSpeedMultiplier = 1.0f;
    public float universeScale = 1.0f;
    public bool isPaused = false;
    public bool isDayMode = true;
    public bool blackHoleActive = true;

    private Camera activeCamera;
    private Light mainLight;
    private GameObject universeRoot;
    private Transform sunTransform;
    private Transform blackHoleRoot;
    private Transform blackHoleDisk;
    private Transform asteroidBeltRoot;

    private List<PlanetEntry> planets = new List<PlanetEntry>();
    private List<AsteroidEntry> asteroids = new List<AsteroidEntry>();

    private Color[] planetColors = new[]
    {
        new Color(0.22f, 0.58f, 0.96f),
        new Color(0.92f, 0.42f, 0.25f),
        new Color(0.88f, 0.72f, 0.35f),
        new Color(0.30f, 0.82f, 0.68f),
        new Color(0.76f, 0.44f, 0.94f),
        new Color(0.95f, 0.55f, 0.72f)
    };
    private int planetCreateCount = 0;

    private Vector3 defaultOffsetFromCam = new Vector3(0f, -0.35f, 2.2f);

    // UI References
    private Text statusText;
    private Text infoText;
    private GameObject quizPanel;
    private Text quizQuestionText;
    private Text quizScoreText;
    private Text quizFeedbackText;
    private Button[] quizOptionButtons = new Button[4];
    private Text[] quizOptionLabels = new Text[4];

    private List<QuizQuestion> questions = new List<QuizQuestion>();
    private int qIndex = 0;
    private int score = 0;
    private bool answered = false;

    void Awake()
    {
        InitQuiz();
        SetupCameraAndAR();
        BuildUniverse();
        BuildUI();
        UpdateHUD("Mini Universe ready! Tap '+ PLANET' to add worlds, toggle Black Hole or Day/Night, or place in AR.");
    }

    void InitQuiz()
    {
        questions.Clear();
        questions.Add(new QuizQuestion
        {
            question = "1. What keeps planets orbiting around a star/sun in a simulation?",
            options = new[] { "Orbital angle/speed around a central point/gravity", "Canvas UI raycasters", "Audio listener clip plane", "Build profile index" },
            correctIndex = 0
        });
        questions.Add(new QuizQuestion
        {
            question = "2. How does a moon revolve around a planet in a hierarchy?",
            options = new[] { "Using a pivot/parent centered on the planet", "By deleting the planet", "By disabling the camera", "By changing screen resolution" },
            correctIndex = 0
        });
        questions.Add(new QuizQuestion
        {
            question = "3. What characterizes an asteroid belt in a mini universe?",
            options = new[] { "Many smaller orbiting bodies moving along a ring/belt", "A single static UI button", "A directional light only", "A text input field" },
            correctIndex = 0
        });
        questions.Add(new QuizQuestion
        {
            question = "4. What is a strong visual cue for a Black Hole animation?",
            options = new[] { "Dark core with a spinning accretion/swirl ring", "Flat white rectangle", "Static grey background", "Muted audio" },
            correctIndex = 0
        });
        questions.Add(new QuizQuestion
        {
            question = "5. How does Day & Night simulation change a scene's mood?",
            options = new[] { "Adjusts directional lighting intensity, color, and ambient mood", "Deletes 3D meshes", "Locks all buttons", "Exits the app" },
            correctIndex = 0
        });
    }

    Material CreateMat(Color color, bool emissive = false)
    {
        Shader sh = Shader.Find("Universal Render Pipeline/Lit");
        if (sh == null) sh = Shader.Find("Standard");
        if (sh == null) sh = Shader.Find("Unlit/Color");

        Material mat = new Material(sh);
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);

        if (emissive)
        {
            if (mat.HasProperty("_EmissionColor"))
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", color * 1.4f);
            }
        }
        return mat;
    }

    void SetupCameraAndAR()
    {
        if (FindAnyObjectByType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        mainLight = FindAnyObjectByType<Light>();
        if (mainLight == null)
        {
            GameObject lGo = new GameObject("Directional Light");
            mainLight = lGo.AddComponent<Light>();
            mainLight.type = LightType.Directional;
            mainLight.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
        }

#if UNITY_XR_ARFOUNDATION
        foreach (Camera c in FindObjectsByType<Camera>(FindObjectsSortMode.None))
        {
            if (c.GetComponentInParent<XROrigin>() == null)
                c.gameObject.SetActive(false);
        }

        if (FindAnyObjectByType<ARSession>() == null)
        {
            GameObject arGo = new GameObject("AR Session");
            arGo.AddComponent<ARSession>();
            arGo.AddComponent<ARInputManager>();
        }

        XROrigin xr = FindAnyObjectByType<XROrigin>();
        if (xr == null)
        {
            GameObject xrGo = new GameObject("XR Origin");
            xr = xrGo.AddComponent<XROrigin>();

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

            xr.Camera = cam;
            xr.CameraFloorOffsetObject = offsetGo;
            activeCamera = cam;
        }
        else
        {
            activeCamera = xr.Camera != null ? xr.Camera : Camera.main;
            if (activeCamera != null)
            {
                if (activeCamera.GetComponent<ARCameraManager>() == null)
                    activeCamera.gameObject.AddComponent<ARCameraManager>();
                if (activeCamera.GetComponent<ARCameraBackground>() == null)
                    activeCamera.gameObject.AddComponent<ARCameraBackground>();
            }
        }
#else
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.05f, 0.07f, 0.14f, 1f);
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 100f;
            camGo.AddComponent<AudioListener>();
        }
        activeCamera = cam;
#endif
        ApplyDayNightLighting();
    }

    void BuildUniverse()
    {
        if (universeRoot != null) Destroy(universeRoot);
        planets.Clear();
        asteroids.Clear();
        planetCreateCount = 0;

        universeRoot = new GameObject("MiniUniverseRoot");
        PlaceUniverseInFrontOfCamera();
        universeRoot.transform.localScale = Vector3.one * universeScale;

        GameObject baseDisc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        baseDisc.name = "AR_TableStage";
        baseDisc.transform.SetParent(universeRoot.transform, false);
        baseDisc.transform.localPosition = new Vector3(0f, -0.04f, 0f);
        baseDisc.transform.localScale = new Vector3(2.3f, 0.015f, 2.3f);
        baseDisc.GetComponent<Renderer>().material = CreateMat(new Color(0.12f, 0.16f, 0.26f));

        GameObject sunGo = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sunGo.name = "Sun";
        sunGo.transform.SetParent(universeRoot.transform, false);
        sunGo.transform.localPosition = new Vector3(0f, 0.25f, 0f);
        sunGo.transform.localScale = Vector3.one * 0.34f;
        sunGo.GetComponent<Renderer>().material = CreateMat(new Color(1.00f, 0.78f, 0.18f), true);
        sunTransform = sunGo.transform;

        AddPlanetInternal("World_1", 0.58f, 0.85f, 0.11f, true);
        AddPlanetInternal("World_2", 0.88f, 0.55f, 0.14f, true);

        asteroidBeltRoot = new GameObject("AsteroidBelt").transform;
        asteroidBeltRoot.SetParent(universeRoot.transform, false);
        asteroidBeltRoot.localPosition = new Vector3(0f, 0.25f, 0f);

        Material rockMat = CreateMat(new Color(0.48f, 0.45f, 0.42f));
        int asteroidCount = 18;
        for (int i = 0; i < asteroidCount; i++)
        {
            float ang = (i / (float)asteroidCount) * Mathf.PI * 2f;
            float rad = Random.Range(0.68f, 0.78f);
            float yOff = Random.Range(-0.04f, 0.04f);

            GameObject piv = new GameObject($"AsteroidPivot_{i}");
            piv.transform.SetParent(asteroidBeltRoot, false);
            piv.transform.localPosition = new Vector3(0f, yOff, 0f);

            GameObject ast = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ast.name = $"Asteroid_{i}";
            ast.transform.SetParent(piv.transform, false);
            ast.transform.localPosition = new Vector3(Mathf.Cos(ang) * rad, 0f, Mathf.Sin(ang) * rad);
            float rScale = Random.Range(0.025f, 0.045f);
            ast.transform.localScale = new Vector3(rScale * 1.2f, rScale * 0.8f, rScale);
            ast.GetComponent<Renderer>().material = rockMat;

            asteroids.Add(new AsteroidEntry
            {
                pivot = piv.transform,
                mesh = ast.transform,
                radius = rad,
                speed = Random.Range(0.45f, 0.85f),
                angle = ang
            });
        }

        GameObject bhGo = new GameObject("BlackHole");
        bhGo.transform.SetParent(universeRoot.transform, false);
        bhGo.transform.localPosition = new Vector3(0.95f, 0.25f, -0.55f);
        blackHoleRoot = bhGo.transform;

        GameObject core = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        core.name = "EventHorizonCore";
        core.transform.SetParent(blackHoleRoot, false);
        core.transform.localScale = Vector3.one * 0.14f;
        core.GetComponent<Renderer>().material = CreateMat(new Color(0.02f, 0.02f, 0.04f));

        GameObject disk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        disk.name = "AccretionSwirl";
        disk.transform.SetParent(blackHoleRoot, false);
        disk.transform.localScale = new Vector3(0.34f, 0.012f, 0.34f);
        disk.GetComponent<Renderer>().material = CreateMat(new Color(0.68f, 0.25f, 0.98f), true);
        blackHoleDisk = disk.transform;

        blackHoleRoot.gameObject.SetActive(blackHoleActive);
    }

    void AddPlanetInternal(string baseName, float radius, float speed, float size, bool withMoon)
    {
        planetCreateCount++;
        Color col = planetColors[(planetCreateCount - 1) % planetColors.Length];

        GameObject piv = new GameObject($"{baseName}_OrbitPivot");
        piv.transform.SetParent(universeRoot.transform, false);
        piv.transform.localPosition = new Vector3(0f, 0.25f, 0f);

        float startAngle = planetCreateCount * 1.2f;
        GameObject pGo = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        pGo.name = baseName;
        pGo.transform.SetParent(piv.transform, false);
        pGo.transform.localPosition = new Vector3(Mathf.Cos(startAngle) * radius, 0f, Mathf.Sin(startAngle) * radius);
        pGo.transform.localScale = Vector3.one * size;
        pGo.GetComponent<Renderer>().material = CreateMat(col);

        Transform mPivot = null;
        if (withMoon)
        {
            GameObject moonPiv = new GameObject($"{baseName}_MoonPivot");
            moonPiv.transform.SetParent(pGo.transform, false);
            moonPiv.transform.localPosition = Vector3.zero;

            GameObject moon = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            moon.name = $"{baseName}_Moon";
            moon.transform.SetParent(moonPiv.transform, false);
            moon.transform.localPosition = new Vector3(1.65f, 0.25f, 0f);
            moon.transform.localScale = Vector3.one * 0.32f;
            moon.GetComponent<Renderer>().material = CreateMat(new Color(0.82f, 0.84f, 0.88f));
            mPivot = moonPiv.transform;
        }

        planets.Add(new PlanetEntry
        {
            name = baseName,
            pivot = piv.transform,
            body = pGo.transform,
            moonPivot = mPivot,
            orbitRadius = radius,
            orbitSpeed = speed,
            selfSpinSpeed = 45f,
            angle = startAngle,
            moonAngle = 0f
        });
    }

    void PlaceUniverseInFrontOfCamera()
    {
        if (universeRoot == null || activeCamera == null) return;
        universeRoot.transform.position = activeCamera.transform.position +
            activeCamera.transform.forward * defaultOffsetFromCam.z +
            Vector3.up * defaultOffsetFromCam.y;
        universeRoot.transform.rotation = Quaternion.identity;
    }

    void ApplyDayNightLighting()
    {
        if (mainLight != null)
        {
            if (isDayMode)
            {
                mainLight.intensity = 1.25f;
                mainLight.color = new Color(1.00f, 0.96f, 0.88f);
                mainLight.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            }
            else
            {
                mainLight.intensity = 0.28f;
                mainLight.color = new Color(0.35f, 0.50f, 0.95f);
                mainLight.transform.rotation = Quaternion.Euler(18f, 65f, 0f);
            }
        }

#if !UNITY_XR_ARFOUNDATION
        if (activeCamera != null)
        {
            activeCamera.backgroundColor = isDayMode
                ? new Color(0.08f, 0.12f, 0.22f, 1f)
                : new Color(0.02f, 0.02f, 0.06f, 1f);
        }
#endif
    }

    void Update()
    {
        HandleDesktopCameraControls();
        AnimateUniverse();
    }

    void HandleDesktopCameraControls()
    {
        if (activeCamera == null) return;
        float moveSpeed = 2.0f * Time.deltaTime;
        float turnSpeed = 75.0f * Time.deltaTime;
        Vector3 move = Vector3.zero;

#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) move += activeCamera.transform.forward;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) move -= activeCamera.transform.forward;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) move -= activeCamera.transform.right;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) move += activeCamera.transform.right;
            if (kb.qKey.isPressed) activeCamera.transform.Rotate(0f, -turnSpeed, 0f, Space.World);
            if (kb.eKey.isPressed) activeCamera.transform.Rotate(0f, turnSpeed, 0f, Space.World);
        }
#else
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) move += activeCamera.transform.forward;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) move -= activeCamera.transform.forward;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) move -= activeCamera.transform.right;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) move += activeCamera.transform.right;
        if (Input.GetKey(KeyCode.Q)) activeCamera.transform.Rotate(0f, -turnSpeed, 0f, Space.World);
        if (Input.GetKey(KeyCode.E)) activeCamera.transform.Rotate(0f, turnSpeed, 0f, Space.World);
#endif
        if (move != Vector3.zero)
            activeCamera.transform.position += move.normalized * moveSpeed;
    }

    void AnimateUniverse()
    {
        if (isPaused) return;
        float dt = Time.deltaTime * orbitSpeedMultiplier;

        if (sunTransform != null)
            sunTransform.Rotate(0f, 22f * dt, 0f, Space.Self);

        for (int i = 0; i < planets.Count; i++)
        {
            PlanetEntry p = planets[i];
            p.angle += p.orbitSpeed * dt;
            if (p.body != null)
            {
                p.body.localPosition = new Vector3(Mathf.Cos(p.angle) * p.orbitRadius, 0f, Mathf.Sin(p.angle) * p.orbitRadius);
                p.body.Rotate(0f, p.selfSpinSpeed * dt, 0f, Space.Self);
            }
            if (p.moonPivot != null)
            {
                p.moonAngle += 3.2f * dt;
                p.moonPivot.localRotation = Quaternion.Euler(0f, p.moonAngle * Mathf.Rad2Deg, 0f);
            }
        }

        for (int i = 0; i < asteroids.Count; i++)
        {
            AsteroidEntry a = asteroids[i];
            a.angle += a.speed * dt;
            if (a.mesh != null)
            {
                a.mesh.localPosition = new Vector3(Mathf.Cos(a.angle) * a.radius, 0f, Mathf.Sin(a.angle) * a.radius);
                a.mesh.Rotate(60f * dt, 90f * dt, 45f * dt, Space.Self);
            }
        }

        if (blackHoleActive && blackHoleDisk != null)
        {
            blackHoleDisk.Rotate(0f, 180f * dt, 0f, Space.Self);
        }
    }

    public void CreateNewPlanet()
    {
        if (planets.Count >= 6)
        {
            UpdateHUD("Max 6 planets reached in this mini universe. Tap RESET to start fresh.");
            return;
        }
        float nextRadius = 0.42f + (planets.Count * 0.16f);
        float nextSpeed = Mathf.Max(0.30f, 1.10f - (planets.Count * 0.13f));
        float nextSize = Random.Range(0.08f, 0.15f);
        bool hasMoon = (planets.Count % 2 == 0);

        AddPlanetInternal($"Planet_{planetCreateCount + 1}", nextRadius, nextSpeed, nextSize, hasMoon);
        UpdateHUD($"Created Planet_{planetCreateCount} (Orbit r={nextRadius:0.00}, Moon: {(hasMoon ? "Yes" : "No")}).");
    }

    public void ToggleBlackHole()
    {
        blackHoleActive = !blackHoleActive;
        if (blackHoleRoot != null) blackHoleRoot.gameObject.SetActive(blackHoleActive);
        UpdateHUD($"Black Hole {(blackHoleActive ? "ACTIVE" : "HIDDEN")}.");
    }

    public void ToggleDayNight()
    {
        isDayMode = !isDayMode;
        ApplyDayNightLighting();
        UpdateHUD($"Mode switched to {(isDayMode ? "DAY (Bright Solar Light)" : "NIGHT (Deep Space / Low Light)")}.");
    }

    public void PlaceOnARTable()
    {
        PlaceUniverseInFrontOfCamera();
        UpdateHUD("Placed Mini Universe in front of camera / AR table view.");
    }

    public void ChangeUniverseScale()
    {
        universeScale = universeScale < 0.9f ? 1.0f : (universeScale < 1.2f ? 1.25f : 0.75f);
        if (universeRoot != null) universeRoot.transform.localScale = Vector3.one * universeScale;
        UpdateHUD($"Universe scale: {universeScale:0.00}x");
    }

    public void ChangeSpeed(float delta)
    {
        orbitSpeedMultiplier = Mathf.Clamp(orbitSpeedMultiplier + delta, 0.2f, 3.0f);
        UpdateHUD($"Orbit speed: {orbitSpeedMultiplier:0.0}x");
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        UpdateHUD(isPaused ? "Universe PAUSED" : "Universe RUNNING");
    }

    public void ResetUniverse()
    {
        orbitSpeedMultiplier = 1.0f;
        universeScale = 1.0f;
        isPaused = false;
        isDayMode = true;
        blackHoleActive = true;
        if (activeCamera != null)
        {
            activeCamera.transform.position = Vector3.zero;
            activeCamera.transform.rotation = Quaternion.identity;
        }
        ApplyDayNightLighting();
        BuildUniverse();
        UpdateHUD("Universe reset to default solar system.");
    }

    public void GoHome()
    {
        if (!string.IsNullOrEmpty(homeSceneName))
            SceneManager.LoadScene(homeSceneName);
    }

    public void OpenQuiz()
    {
        if (quizPanel == null) return;
        qIndex = 0;
        score = 0;
        quizPanel.SetActive(true);
        ShowQuestion();
    }

    public void CloseQuiz() { if (quizPanel != null) quizPanel.SetActive(false); }

    void ShowQuestion()
    {
        answered = false;
        if (qIndex >= questions.Count)
        {
            quizQuestionText.text = "QUIZ COMPLETED!\nGreat job exploring Mini Universe Animation Studio.";
            quizScoreText.text = $"Score: {score} / {questions.Count}";
            quizFeedbackText.text = "Tap CLOSE to return or RESTART to retry.";
            for (int i = 0; i < quizOptionButtons.Length; i++) quizOptionButtons[i].gameObject.SetActive(false);
            return;
        }

        QuizQuestion q = questions[qIndex];
        quizQuestionText.text = q.question;
        quizScoreText.text = $"Question {qIndex + 1}/{questions.Count}  |  Score: {score}";
        quizFeedbackText.text = "Select an answer:";

        for (int i = 0; i < quizOptionButtons.Length; i++)
        {
            bool active = i < q.options.Length;
            quizOptionButtons[i].gameObject.SetActive(active);
            quizOptionButtons[i].interactable = true;
            if (active) quizOptionLabels[i].text = q.options[i];
        }
    }

    void AnswerQuestion(int idx)
    {
        if (answered || qIndex >= questions.Count) return;
        answered = true;
        QuizQuestion q = questions[qIndex];
        if (idx == q.correctIndex)
        {
            score++;
            quizFeedbackText.text = "Correct!";
        }
        else
        {
            quizFeedbackText.text = $"Answer: {q.options[q.correctIndex]}";
        }
        for (int i = 0; i < quizOptionButtons.Length; i++) quizOptionButtons[i].interactable = false;
        Invoke(nameof(NextQ), 1.0f);
    }

    void NextQ() { qIndex++; ShowQuestion(); }
    void RestartQ() { CancelInvoke(nameof(NextQ)); qIndex = 0; score = 0; ShowQuestion(); }

    void UpdateHUD(string msg)
    {
        if (statusText != null)
            statusText.text = $"Planets: {planets.Count} | Asteroids: {asteroids.Count} | BlackHole: {(blackHoleActive ? "ON" : "OFF")} | {(isDayMode ? "DAY" : "NIGHT")} | Speed: {orbitSpeedMultiplier:0.0}x";
        if (infoText != null)
            infoText.text = msg;
    }

    void BuildUI()
    {
        GameObject canvasGo = new GameObject("UniverseCanvas");
        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>();

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");

        MakeBtn(canvasGo.transform, "HomeBtn", "HOME", new Vector2(0.03f, 0.945f), new Vector2(0.24f, 0.988f),
            new Color(0.80f, 0.45f, 0.10f), font, GoHome);
        MakeBtn(canvasGo.transform, "QuizBtn", "QUIZ", new Vector2(0.76f, 0.945f), new Vector2(0.97f, 0.988f),
            new Color(0.55f, 0.25f, 0.85f), font, OpenQuiz);

        GameObject topBox = MakePanel(canvasGo.transform, "TopHUD", new Vector2(0.03f, 0.825f), new Vector2(0.97f, 0.94f),
            new Color(0.05f, 0.08f, 0.16f, 0.88f));
        statusText = MakeLabel(topBox.transform, "StatusTxt", "", font, 19, TextAnchor.UpperLeft, new Color(0.55f, 0.95f, 0.78f));
        Stretch(statusText.rectTransform, 10f);
        infoText = MakeLabel(topBox.transform, "InfoTxt", "", font, 20, TextAnchor.LowerLeft, Color.white);
        Stretch(infoText.rectTransform, 10f);

        GameObject botBox = MakePanel(canvasGo.transform, "BottomControls", new Vector2(0.03f, 0.02f), new Vector2(0.97f, 0.23f),
            new Color(0.05f, 0.08f, 0.16f, 0.88f));

        MakeBtn(botBox.transform, "AddPlanetBtn", "+ PLANET", new Vector2(0.02f, 0.68f), new Vector2(0.20f, 0.94f),
            new Color(0.18f, 0.58f, 0.90f), font, CreateNewPlanet);
        MakeBtn(botBox.transform, "BlackHoleBtn", "BLACK HOLE", new Vector2(0.21f, 0.68f), new Vector2(0.41f, 0.94f),
            new Color(0.52f, 0.24f, 0.82f), font, ToggleBlackHole);
        MakeBtn(botBox.transform, "DayNightBtn", "DAY/NIGHT", new Vector2(0.42f, 0.68f), new Vector2(0.61f, 0.94f),
            new Color(0.85f, 0.62f, 0.15f), font, ToggleDayNight);
        MakeBtn(botBox.transform, "ARPlaceBtn", "AR PLACE", new Vector2(0.62f, 0.68f), new Vector2(0.80f, 0.94f),
            new Color(0.16f, 0.68f, 0.45f), font, PlaceOnARTable);
        MakeBtn(botBox.transform, "ScaleBtn", "SCALE", new Vector2(0.81f, 0.68f), new Vector2(0.98f, 0.94f),
            new Color(0.28f, 0.32f, 0.42f), font, ChangeUniverseScale);

        MakeBtn(botBox.transform, "SpdMinusBtn", "SPEED -", new Vector2(0.02f, 0.20f), new Vector2(0.24f, 0.54f),
            new Color(0.22f, 0.26f, 0.36f), font, () => ChangeSpeed(-0.25f));
        MakeBtn(botBox.transform, "SpdPlusBtn", "SPEED +", new Vector2(0.26f, 0.20f), new Vector2(0.48f, 0.54f),
            new Color(0.22f, 0.26f, 0.36f), font, () => ChangeSpeed(0.25f));
        MakeBtn(botBox.transform, "PauseBtn", "PAUSE", new Vector2(0.50f, 0.20f), new Vector2(0.73f, 0.54f),
            new Color(0.72f, 0.48f, 0.12f), font, TogglePause);
        MakeBtn(botBox.transform, "ResetBtn", "RESET", new Vector2(0.75f, 0.20f), new Vector2(0.98f, 0.54f),
            new Color(0.75f, 0.25f, 0.25f), font, ResetUniverse);

        BuildQuizPanel(canvasGo.transform, font);
    }

    void BuildQuizPanel(Transform parent, Font font)
    {
        quizPanel = MakePanel(parent, "QuizPanel", new Vector2(0.05f, 0.26f), new Vector2(0.95f, 0.76f),
            new Color(0.07f, 0.10f, 0.20f, 0.97f));

        quizScoreText = MakeLabel(quizPanel.transform, "QuizScore", "", font, 21, TextAnchor.UpperLeft, new Color(0.55f, 0.95f, 0.75f));
        SetRect(quizScoreText.rectTransform, new Vector2(0.04f, 0.88f), new Vector2(0.76f, 0.97f));

        MakeBtn(quizPanel.transform, "CloseQuiz", "CLOSE", new Vector2(0.78f, 0.88f), new Vector2(0.96f, 0.97f),
            new Color(0.75f, 0.25f, 0.25f), font, CloseQuiz);

        quizQuestionText = MakeLabel(quizPanel.transform, "QuizQ", "", font, 23, TextAnchor.UpperLeft, Color.white);
        SetRect(quizQuestionText.rectTransform, new Vector2(0.04f, 0.66f), new Vector2(0.96f, 0.86f));

        float[] tops = { 0.62f, 0.49f, 0.36f, 0.23f };
        float[] bots = { 0.51f, 0.38f, 0.25f, 0.12f };

        for (int i = 0; i < 4; i++)
        {
            int idx = i;
            GameObject opt = new GameObject($"Opt_{i}");
            opt.transform.SetParent(quizPanel.transform, false);
            SetRect(opt.AddComponent<RectTransform>(), new Vector2(0.04f, bots[i]), new Vector2(0.96f, tops[i]));
            Image img = opt.AddComponent<Image>();
            img.color = new Color(0.18f, 0.24f, 0.36f);
            Button btn = opt.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => AnswerQuestion(idx));

            Text lbl = MakeLabel(opt.transform, "Lbl", "", font, 19, TextAnchor.MiddleLeft, Color.white);
            Stretch(lbl.rectTransform, 10f);
            quizOptionButtons[i] = btn;
            quizOptionLabels[i] = lbl;
        }

        quizFeedbackText = MakeLabel(quizPanel.transform, "QuizFb", "", font, 20, TextAnchor.MiddleLeft, new Color(1f, 0.85f, 0.35f));
        SetRect(quizFeedbackText.rectTransform, new Vector2(0.04f, 0.02f), new Vector2(0.72f, 0.10f));

        MakeBtn(quizPanel.transform, "RetryQuiz", "RESTART", new Vector2(0.74f, 0.02f), new Vector2(0.96f, 0.10f),
            new Color(0.20f, 0.55f, 0.85f), font, RestartQ);

        quizPanel.SetActive(false);
    }

    void SetRect(RectTransform rt, Vector2 min, Vector2 max) { rt.anchorMin = min; rt.anchorMax = max; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero; }
    void Stretch(RectTransform rt, float pad) { rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = new Vector2(pad, pad); rt.offsetMax = new Vector2(-pad, -pad); }

    GameObject MakePanel(Transform p, string name, Vector2 min, Vector2 max, Color col)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(p, false);
        SetRect(go.AddComponent<RectTransform>(), min, max);
        go.AddComponent<Image>().color = col;
        return go;
    }

    Text MakeLabel(Transform p, string name, string text, Font font, int size, TextAnchor align, Color col)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(p, false);
        Text t = go.AddComponent<Text>();
        t.text = text;
        t.font = font;
        t.fontSize = size;
        t.alignment = align;
        t.color = col;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        return t;
    }

    void MakeBtn(Transform p, string name, string label, Vector2 min, Vector2 max, Color col, Font font, UnityEngine.Events.UnityAction onClick)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(p, false);
        SetRect(go.AddComponent<RectTransform>(), min, max);
        Image img = go.AddComponent<Image>();
        img.color = col;
        Button b = go.AddComponent<Button>();
        b.targetGraphic = img;
        b.onClick.AddListener(onClick);
        Text lbl = MakeLabel(go.transform, "Label", label, font, 19, TextAnchor.MiddleCenter, Color.white);
        Stretch(lbl.rectTransform, 4f);
    }
}