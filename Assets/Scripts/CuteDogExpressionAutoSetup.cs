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

public class CuteDogExpressionAutoSetup : MonoBehaviour
{
    public enum DogExpressionState { Happy, Sad, Angry, Surprised, Sleepy, Wink }

    [System.Serializable]
    public struct QuizQuestion
    {
        public string question;
        public string[] options;
        public int correctIndex;
    }

    [Header("Scene Navigation")]
    public string homeSceneName = "Home";

    [Header("Framing & Character Scale")]
    public float dogScale = 0.20f;
    public Vector3 rootStartLocalPos = new Vector3(0f, -0.22f, 2.65f);

    [Header("Runtime State")]
    public DogExpressionState currentExpression = DogExpressionState.Happy;
    public float animSpeed = 1.0f;

    private Camera activeCamera;
    private GameObject dogRoot;
    private Transform bodyPivot;
    private Transform headPivot;
    private Transform leftEarPivot;
    private Transform rightEarPivot;
    private Transform tailPivot;

    private Transform leftEyeRoot;
    private Transform rightEyeRoot;
    private Transform leftEyeLid;
    private Transform rightEyeLid;
    private Transform leftBrow;
    private Transform rightBrow;
    private Transform mouthPart;
    private Transform tonguePart;

    private Transform frontLeftLeg;
    private Transform frontRightLeg;
    private Transform backLeftLeg;
    private Transform backRightLeg;

    private Vector3 headLookEulerOffset = Vector3.zero;
    private Vector3 targetHeadLookEuler = Vector3.zero;
    private Vector3 targetHeadEuler = Vector3.zero;
    private Vector3 targetBodyEuler = Vector3.zero;

    private float leftEarBoost = 0f;
    private float rightEarBoost = 0f;
    private float tailBoost = 0f;
    private float animTime = 0f;

    // UI References
    private Text infoText;
    private Text statusText;
    private Text speedLabelText;
    private Slider speedSlider;

    private GameObject quizPanel;
    private Text quizQuestionText;
    private Text quizScoreText;
    private Text quizFeedbackText;
    private Button[] quizOptionButtons = new Button[4];
    private Text[] quizOptionLabels = new Text[4];

    private List<QuizQuestion> questions = new List<QuizQuestion>();
    private int currentQuestionIndex = 0;
    private int score = 0;
    private bool answeredCurrent = false;

    void Awake()
    {
        dogScale = 0.20f;
        rootStartLocalPos = new Vector3(0f, -0.22f, 2.65f);

        InitQuizQuestions();
        SetupEnvironmentAndCamera();
        ClearFullscreenYellowOverlays();
        CreateCuteDogCharacter();
        ApplyExpressionPose(currentExpression);
        CreateAutoUI();
        UpdateExplanationAndUI();
    }

    void Start()
    {
        ClearFullscreenYellowOverlays();
        EnsureDogInFrontOfCamera();
    }

    void InitQuizQuestions()
    {
        questions.Clear();

        questions.Add(new QuizQuestion
        {
            question = "1. What does Character Expression Animation control?",
            options = new[]
            {
                "Facial cues like eyes, eyebrows, mouth, ears, and posture to show emotion",
                "Only the background sky color",
                "Deleting the main camera",
                "Changing audio sample rate"
            },
            correctIndex = 0
        });

        questions.Add(new QuizQuestion
        {
            question = "2. Which visual cue usually signals a HAPPY puppy?",
            options = new[]
            {
                "Bright eyes, perked/lively ears, wagging tail, and relaxed open mouth/smile",
                "Drooped head with zero ear or tail movement",
                "Angled angry brows and stiff posture",
                "Closed eyes with no reaction"
            },
            correctIndex = 0
        });

        questions.Add(new QuizQuestion
        {
            question = "3. Why are separate pivots used for ears, head, and tail?",
            options = new[]
            {
                "Each part can rotate independently around its joint for natural emotion",
                "They replace all UI buttons",
                "They automatically compile C# shaders",
                "They disable lighting"
            },
            correctIndex = 0
        });

        questions.Add(new QuizQuestion
        {
            question = "4. What do Look Left / Look Right / Look Up / Look Down do?",
            options = new[]
            {
                "Aim the character's head and gaze direction toward the chosen direction",
                "Load the Home scene",
                "Reset the quiz score",
                "Destroy the dog mesh"
            },
            correctIndex = 0
        });

        questions.Add(new QuizQuestion
        {
            question = "5. How does a WINK differ from SLEEPY?",
            options = new[]
            {
                "Wink closes one eye playfully while keeping the other open; Sleepy lowers both lids",
                "Wink closes both eyes for a long time",
                "Sleepy only moves the tail",
                "There is no difference"
            },
            correctIndex = 0
        });
    }

    Material CreateSafeMaterial(Color color, float smoothness = 0.28f, float metallic = 0.0f)
    {
        Shader sh = Shader.Find("Universal Render Pipeline/Lit");
        if (sh == null) sh = Shader.Find("Standard");
        if (sh == null) sh = Shader.Find("Unlit/Color");

        Material mat = new Material(sh);
        if (mat.HasProperty("_BaseColor"))
            mat.SetColor("_BaseColor", color);
        if (mat.HasProperty("_Color"))
            mat.SetColor("_Color", color);
        if (mat.HasProperty("_Smoothness"))
            mat.SetFloat("_Smoothness", smoothness);
        if (mat.HasProperty("_Metallic"))
            mat.SetFloat("_Metallic", metallic);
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
            GameObject keyGo = new GameObject("Key Light");
            Light key = keyGo.AddComponent<Light>();
            key.type = LightType.Directional;
            key.intensity = 1.25f;
            key.color = new Color(1.0f, 0.97f, 0.92f);
            keyGo.transform.rotation = Quaternion.Euler(35f, -25f, 0f);
        }

        if (GameObject.Find("Rim Fill Light") == null)
        {
            GameObject rimGo = new GameObject("Rim Fill Light");
            Light rim = rimGo.AddComponent<Light>();
            rim.type = LightType.Directional;
            rim.intensity = 0.45f;
            rim.color = new Color(0.60f, 0.80f, 1.0f);
            rimGo.transform.rotation = Quaternion.Euler(20f, 145f, 0f);
        }

#if UNITY_XR_ARFOUNDATION
        XROrigin xrOrigin = FindAnyObjectByType<XROrigin>();
        if (xrOrigin != null && xrOrigin.Camera != null)
        {
            activeCamera = xrOrigin.Camera;
        }
        else if (Camera.main != null)
        {
            activeCamera = Camera.main;
        }
        else
        {
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            Camera cam = camGo.AddComponent<Camera>();
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 100f;
            camGo.AddComponent<AudioListener>();
            activeCamera = cam;
        }
#else
        activeCamera = Camera.main;
        if (activeCamera == null)
        {
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            activeCamera = camGo.AddComponent<Camera>();
            activeCamera.nearClipPlane = 0.05f;
            activeCamera.farClipPlane = 100f;
            camGo.AddComponent<AudioListener>();
        }
#endif

        if (activeCamera != null)
        {
            activeCamera.enabled = true;
            activeCamera.clearFlags = CameraClearFlags.SolidColor;
            activeCamera.backgroundColor = new Color(0.12f, 0.16f, 0.26f, 1f);
            activeCamera.cullingMask = ~0;
        }
    }

    void ClearFullscreenYellowOverlays()
    {
        Image[] allImages = FindObjectsByType<Image>();
        foreach (Image img in allImages)
        {
            if (img == null || img.transform.IsChildOf(transform)) continue;
            if (img.name.StartsWith("AutoDog")) continue;

            RectTransform rt = img.rectTransform;
            bool stretchesFullScreen = rt.anchorMin == Vector2.zero && rt.anchorMax == Vector2.one;
            bool isYellowish = img.color.r > 0.65f && img.color.g > 0.60f && img.color.b < 0.45f && img.color.a > 0.4f;

            if (stretchesFullScreen && isYellowish)
            {
                img.gameObject.SetActive(false);
            }
        }
    }

    void EnsureDogInFrontOfCamera()
    {
        if (dogRoot == null) return;

        if (activeCamera == null)
            activeCamera = Camera.main;

        if (activeCamera != null)
        {
            Vector3 forwardFlat = new Vector3(activeCamera.transform.forward.x, 0f, activeCamera.transform.forward.z);
            if (forwardFlat.sqrMagnitude < 0.001f) forwardFlat = Vector3.forward;
            forwardFlat.Normalize();

            dogRoot.transform.position = activeCamera.transform.position +
                forwardFlat * rootStartLocalPos.z +
                Vector3.up * rootStartLocalPos.y;
            dogRoot.transform.rotation = Quaternion.LookRotation(-forwardFlat, Vector3.up);
        }
        else
        {
            dogRoot.transform.position = rootStartLocalPos;
            dogRoot.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        }

        dogRoot.transform.localScale = Vector3.one * dogScale;
        dogRoot.SetActive(true);
    }

    void CreateCuteDogCharacter()
    {
        if (dogRoot != null) Destroy(dogRoot);

        dogRoot = new GameObject("CutePuppyCharacter");
        EnsureDogInFrontOfCamera();

        Material furMainMat = CreateSafeMaterial(new Color(0.84f, 0.58f, 0.34f), 0.30f);
        Material furCreamMat = CreateSafeMaterial(new Color(0.96f, 0.89f, 0.78f), 0.28f);
        Material earDarkMat = CreateSafeMaterial(new Color(0.45f, 0.26f, 0.13f), 0.34f);
        Material browDarkMat = CreateSafeMaterial(new Color(0.22f, 0.11f, 0.05f), 0.35f);
        Material noseDarkMat = CreateSafeMaterial(new Color(0.11f, 0.10f, 0.12f), 0.55f);
        Material eyeWhiteMat = CreateSafeMaterial(new Color(0.98f, 0.98f, 1.0f), 0.60f);
        Material pupilMat = CreateSafeMaterial(new Color(0.08f, 0.07f, 0.07f), 0.65f);
        Material tongueMat = CreateSafeMaterial(new Color(0.95f, 0.42f, 0.52f), 0.45f);
        Material collarMat = CreateSafeMaterial(new Color(0.16f, 0.56f, 0.92f), 0.35f);
        Material tagGoldMat = CreateSafeMaterial(new Color(0.96f, 0.78f, 0.20f), 0.65f, 0.6f);

        GameObject bodyGo = new GameObject("BodyPivot");
        bodyGo.transform.SetParent(dogRoot.transform, false);
        bodyGo.transform.localPosition = new Vector3(0f, 0.45f, 0f);
        bodyPivot = bodyGo.transform;

        GameObject chest = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        chest.name = "PuppyChest";
        chest.transform.SetParent(bodyPivot, false);
        chest.transform.localPosition = new Vector3(0f, 0.12f, 0.05f);
        chest.transform.localScale = new Vector3(0.34f, 0.32f, 0.38f);
        chest.GetComponent<Renderer>().material = furMainMat;

        GameObject bellyPatch = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bellyPatch.name = "BellyPatch";
        bellyPatch.transform.SetParent(bodyPivot, false);
        bellyPatch.transform.localPosition = new Vector3(0f, 0.09f, 0.15f);
        bellyPatch.transform.localScale = new Vector3(0.24f, 0.24f, 0.22f);
        bellyPatch.GetComponent<Renderer>().material = furCreamMat;

        GameObject rump = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        rump.name = "PuppyRump";
        rump.transform.SetParent(bodyPivot, false);
        rump.transform.localPosition = new Vector3(0f, 0.11f, -0.14f);
        rump.transform.localScale = new Vector3(0.32f, 0.30f, 0.32f);
        rump.GetComponent<Renderer>().material = furMainMat;

        GameObject collar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        collar.name = "Collar";
        collar.transform.SetParent(bodyPivot, false);
        collar.transform.localPosition = new Vector3(0f, 0.29f, 0.12f);
        collar.transform.localRotation = Quaternion.Euler(28f, 0f, 0f);
        collar.transform.localScale = new Vector3(0.25f, 0.032f, 0.25f);
        collar.GetComponent<Renderer>().material = collarMat;

        GameObject tag = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        tag.name = "CollarTag";
        tag.transform.SetParent(collar.transform, false);
        tag.transform.localPosition = new Vector3(0f, -0.35f, 1.05f);
        tag.transform.localScale = new Vector3(0.24f, 1.35f, 0.22f);
        tag.GetComponent<Renderer>().material = tagGoldMat;

        GameObject headGo = new GameObject("HeadPivot");
        headGo.transform.SetParent(bodyPivot, false);
        headGo.transform.localPosition = new Vector3(0f, 0.36f, 0.16f);
        headPivot = headGo.transform;

        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.name = "PuppyHead";
        head.transform.SetParent(headPivot, false);
        head.transform.localPosition = new Vector3(0f, 0.16f, 0.04f);
        head.transform.localScale = new Vector3(0.42f, 0.38f, 0.40f);
        head.GetComponent<Renderer>().material = furMainMat;

        GameObject snout = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        snout.name = "CuteSnout";
        snout.transform.SetParent(headPivot, false);
        snout.transform.localPosition = new Vector3(0f, 0.11f, 0.23f);
        snout.transform.localScale = new Vector3(0.23f, 0.16f, 0.19f);
        snout.GetComponent<Renderer>().material = furCreamMat;

        GameObject nose = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        nose.name = "CuteNose";
        nose.transform.SetParent(headPivot, false);
        nose.transform.localPosition = new Vector3(0f, 0.165f, 0.315f);
        nose.transform.localScale = new Vector3(0.095f, 0.072f, 0.075f);
        nose.GetComponent<Renderer>().material = noseDarkMat;

        GameObject cheekL = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        cheekL.name = "CheekL";
        cheekL.transform.SetParent(headPivot, false);
        cheekL.transform.localPosition = new Vector3(-0.135f, 0.12f, 0.16f);
        cheekL.transform.localScale = new Vector3(0.13f, 0.11f, 0.13f);
        cheekL.GetComponent<Renderer>().material = furCreamMat;

        GameObject cheekR = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        cheekR.name = "CheekR";
        cheekR.transform.SetParent(headPivot, false);
        cheekR.transform.localPosition = new Vector3(0.135f, 0.12f, 0.16f);
        cheekR.transform.localScale = new Vector3(0.13f, 0.11f, 0.13f);
        cheekR.GetComponent<Renderer>().material = furCreamMat;

        GameObject mouthGo = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        mouthGo.name = "Mouth";
        mouthGo.transform.SetParent(headPivot, false);
        mouthGo.transform.localPosition = new Vector3(0f, 0.070f, 0.252f);
        mouthGo.transform.localScale = new Vector3(0.12f, 0.052f, 0.078f);
        mouthGo.GetComponent<Renderer>().material = noseDarkMat;
        mouthPart = mouthGo.transform;

        GameObject tongueGo = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        tongueGo.name = "Tongue";
        tongueGo.transform.SetParent(headPivot, false);
        tongueGo.transform.localPosition = new Vector3(0.025f, 0.036f, 0.285f);
        tongueGo.transform.localRotation = Quaternion.Euler(26f, 0f, -10f);
        tongueGo.transform.localScale = new Vector3(0.085f, 0.032f, 0.125f);
        tongueGo.GetComponent<Renderer>().material = tongueMat;
        tonguePart = tongueGo.transform;

        BuildPuppyEye(headPivot, "Left", new Vector3(-0.088f, 0.215f, 0.195f),
            eyeWhiteMat, pupilMat, browDarkMat, furMainMat, out leftEyeRoot, out leftEyeLid, out leftBrow);
        BuildPuppyEye(headPivot, "Right", new Vector3(0.088f, 0.215f, 0.195f),
            eyeWhiteMat, pupilMat, browDarkMat, furMainMat, out rightEyeRoot, out rightEyeLid, out rightBrow);

        leftEarPivot = BuildFloppyEar(headPivot, "LeftEarPivot", new Vector3(-0.205f, 0.25f, 0.04f), earDarkMat, -1f);
        rightEarPivot = BuildFloppyEar(headPivot, "RightEarPivot", new Vector3(0.205f, 0.25f, 0.04f), earDarkMat, 1f);

        GameObject tailGo = new GameObject("TailPivot");
        tailGo.transform.SetParent(bodyPivot, false);
        tailGo.transform.localPosition = new Vector3(0f, 0.18f, -0.28f);
        tailPivot = tailGo.transform;

        GameObject tailMesh = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        tailMesh.name = "PuppyTail";
        tailMesh.transform.SetParent(tailPivot, false);
        tailMesh.transform.localPosition = new Vector3(0f, 0.07f, -0.06f);
        tailMesh.transform.localRotation = Quaternion.Euler(-42f, 0f, 0f);
        tailMesh.transform.localScale = new Vector3(0.065f, 0.12f, 0.065f);
        tailMesh.GetComponent<Renderer>().material = furMainMat;

        GameObject tailTip = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        tailTip.name = "TailTip";
        tailTip.transform.SetParent(tailPivot, false);
        tailTip.transform.localPosition = new Vector3(0f, 0.14f, -0.13f);
        tailTip.transform.localScale = new Vector3(0.078f, 0.085f, 0.078f);
        tailTip.GetComponent<Renderer>().material = furCreamMat;

        frontLeftLeg = BuildPuppyLeg(bodyPivot, "FrontLeftLeg", new Vector3(-0.115f, 0.02f, 0.14f), furMainMat, furCreamMat);
        frontRightLeg = BuildPuppyLeg(bodyPivot, "FrontRightLeg", new Vector3(0.115f, 0.02f, 0.14f), furMainMat, furCreamMat);
        backLeftLeg = BuildPuppyLeg(bodyPivot, "BackLeftLeg", new Vector3(-0.115f, 0.02f, -0.14f), furMainMat, furCreamMat);
        backRightLeg = BuildPuppyLeg(bodyPivot, "BackRightLeg", new Vector3(0.115f, 0.02f, -0.14f), furMainMat, furCreamMat);
    }

    void BuildPuppyEye(Transform parent, string side, Vector3 localPos,
        Material scleraMat, Material pupilMat, Material browMat, Material lidMat,
        out Transform eyeRoot, out Transform lidTransform, out Transform browTransform)
    {
        GameObject rootGo = new GameObject(side + "EyeRoot");
        rootGo.transform.SetParent(parent, false);
        rootGo.transform.localPosition = localPos;
        eyeRoot = rootGo.transform;

        GameObject eyeball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        eyeball.name = side + "Eyeball";
        eyeball.transform.SetParent(eyeRoot, false);
        eyeball.transform.localScale = new Vector3(0.088f, 0.095f, 0.065f);
        eyeball.GetComponent<Renderer>().material = scleraMat;

        GameObject pupil = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        pupil.name = side + "Pupil";
        pupil.transform.SetParent(eyeRoot, false);
        pupil.transform.localPosition = new Vector3(0f, -0.004f, 0.030f);
        pupil.transform.localScale = new Vector3(0.048f, 0.056f, 0.025f);
        pupil.GetComponent<Renderer>().material = pupilMat;

        GameObject glint = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        glint.name = side + "EyeGlint";
        glint.transform.SetParent(eyeRoot, false);
        glint.transform.localPosition = new Vector3(0.013f, 0.014f, 0.041f);
        glint.transform.localScale = new Vector3(0.016f, 0.016f, 0.012f);
        glint.GetComponent<Renderer>().material = scleraMat;

        GameObject lidGo = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        lidGo.name = side + "Eyelid";
        lidGo.transform.SetParent(eyeRoot, false);
        lidGo.transform.localPosition = new Vector3(0f, 0.052f, 0.008f);
        lidGo.transform.localScale = new Vector3(0.098f, 0.068f, 0.078f);
        lidGo.GetComponent<Renderer>().material = lidMat;
        lidTransform = lidGo.transform;

        GameObject browGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
        browGo.name = side + "Eyebrow";
        browGo.transform.SetParent(parent, false);
        browGo.transform.localPosition = localPos + new Vector3(0f, 0.072f, 0.022f);
        browGo.transform.localScale = new Vector3(0.092f, 0.024f, 0.026f);
        browGo.GetComponent<Renderer>().material = browMat;
        browTransform = browGo.transform;
    }

    Transform BuildFloppyEar(Transform parent, string name, Vector3 localPos, Material earMat, float dirSign)
    {
        GameObject pivotGo = new GameObject(name);
        pivotGo.transform.SetParent(parent, false);
        pivotGo.transform.localPosition = localPos;

        GameObject earUpper = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        earUpper.name = name + "_Upper";
        earUpper.transform.SetParent(pivotGo.transform, false);
        earUpper.transform.localPosition = new Vector3(dirSign * 0.055f, -0.075f, 0f);
        earUpper.transform.localRotation = Quaternion.Euler(0f, 0f, dirSign * 22f);
        earUpper.transform.localScale = new Vector3(0.085f, 0.11f, 0.042f);
        earUpper.GetComponent<Renderer>().material = earMat;

        GameObject earTip = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        earTip.name = name + "_Tip";
        earTip.transform.SetParent(pivotGo.transform, false);
        earTip.transform.localPosition = new Vector3(dirSign * 0.088f, -0.155f, 0f);
        earTip.transform.localScale = new Vector3(0.082f, 0.095f, 0.040f);
        earTip.GetComponent<Renderer>().material = earMat;

        return pivotGo.transform;
    }

    Transform BuildPuppyLeg(Transform parent, string name, Vector3 localPos, Material legMat, Material pawMat)
    {
        GameObject legPivotGo = new GameObject(name);
        legPivotGo.transform.SetParent(parent, false);
        legPivotGo.transform.localPosition = localPos;

        GameObject legCol = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        legCol.name = name + "_Shaft";
        legCol.transform.SetParent(legPivotGo.transform, false);
        legCol.transform.localPosition = new Vector3(0f, -0.18f, 0f);
        legCol.transform.localScale = new Vector3(0.082f, 0.14f, 0.082f);
        legCol.GetComponent<Renderer>().material = legMat;

        GameObject paw = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        paw.name = name + "_Paw";
        paw.transform.SetParent(legPivotGo.transform, false);
        paw.transform.localPosition = new Vector3(0f, -0.32f, 0.025f);
        paw.transform.localScale = new Vector3(0.095f, 0.065f, 0.125f);
        paw.GetComponent<Renderer>().material = pawMat;

        return legPivotGo.transform;
    }

    void ApplyExpressionPose(DogExpressionState state)
    {
        currentExpression = state;

        switch (state)
        {
            case DogExpressionState.Happy:
                targetHeadEuler = new Vector3(-8f, 0f, 0f);
                targetBodyEuler = new Vector3(-2f, 0f, 0f);
                SetEyeScale(1.16f, 1.16f);
                SetLidHeights(0.056f, 0.056f);
                SetBrowAngles(-12f, 12f, 0.082f);
                if (mouthPart != null) mouthPart.localScale = new Vector3(0.155f, 0.065f, 0.085f);
                if (tonguePart != null)
                {
                    tonguePart.gameObject.SetActive(true);
                    tonguePart.localPosition = new Vector3(0.028f, 0.032f, 0.295f);
                    tonguePart.localScale = new Vector3(0.092f, 0.034f, 0.135f);
                }
                break;

            case DogExpressionState.Sad:
                targetHeadEuler = new Vector3(24f, 0f, 0f);
                targetBodyEuler = new Vector3(8f, 0f, 0f);
                SetEyeScale(0.92f, 0.85f);
                SetLidHeights(0.018f, 0.018f);
                SetBrowAngles(26f, -26f, 0.060f);
                if (mouthPart != null) mouthPart.localScale = new Vector3(0.072f, 0.020f, 0.048f);
                if (tonguePart != null) tonguePart.gameObject.SetActive(false);
                break;

            case DogExpressionState.Angry:
                targetHeadEuler = new Vector3(8f, 0f, 0f);
                targetBodyEuler = new Vector3(-6f, 0f, 0f);
                SetEyeScale(0.95f, 0.72f);
                SetLidHeights(0.014f, 0.014f);
                SetBrowAngles(-32f, 32f, 0.055f);
                if (mouthPart != null) mouthPart.localScale = new Vector3(0.135f, 0.028f, 0.065f);
                if (tonguePart != null) tonguePart.gameObject.SetActive(false);
                break;

            case DogExpressionState.Surprised:
                targetHeadEuler = new Vector3(-16f, 0f, 0f);
                targetBodyEuler = new Vector3(-7f, 0f, 0f);
                SetEyeScale(1.38f, 1.42f);
                SetLidHeights(0.072f, 0.072f);
                SetBrowAngles(-18f, 18f, 0.102f);
                if (mouthPart != null) mouthPart.localScale = new Vector3(0.105f, 0.105f, 0.085f);
                if (tonguePart != null) tonguePart.gameObject.SetActive(false);
                break;

            case DogExpressionState.Sleepy:
                targetHeadEuler = new Vector3(26f, 0f, 16f);
                targetBodyEuler = new Vector3(9f, 0f, 0f);
                SetEyeScale(1.0f, 0.82f);
                SetLidHeights(-0.008f, -0.008f);
                SetBrowAngles(12f, -12f, 0.046f);
                if (mouthPart != null) mouthPart.localScale = new Vector3(0.065f, 0.020f, 0.045f);
                if (tonguePart != null) tonguePart.gameObject.SetActive(false);
                break;

            case DogExpressionState.Wink:
                targetHeadEuler = new Vector3(-5f, 0f, -15f);
                targetBodyEuler = Vector3.zero;
                SetEyeScale(1.14f, 1.14f);
                SetLidHeights(-0.010f, 0.062f);
                SetBrowAngles(-14f, 16f, 0.080f);
                if (mouthPart != null) mouthPart.localScale = new Vector3(0.145f, 0.055f, 0.078f);
                if (tonguePart != null)
                {
                    tonguePart.gameObject.SetActive(true);
                    tonguePart.localPosition = new Vector3(0.024f, 0.034f, 0.288f);
                    tonguePart.localScale = new Vector3(0.080f, 0.030f, 0.115f);
                }
                break;
        }

        UpdateExplanationAndUI();
    }

    void SetEyeScale(float sx, float sy)
    {
        if (leftEyeRoot != null) leftEyeRoot.localScale = new Vector3(sx, sy, 1f);
        if (rightEyeRoot != null) rightEyeRoot.localScale = new Vector3(sx, sy, 1f);
    }

    void SetLidHeights(float leftY, float rightY)
    {
        if (leftEyeLid != null)
            leftEyeLid.localPosition = new Vector3(leftEyeLid.localPosition.x, leftY, leftEyeLid.localPosition.z);
        if (rightEyeLid != null)
            rightEyeLid.localPosition = new Vector3(rightEyeLid.localPosition.x, rightY, rightEyeLid.localPosition.z);
    }

    void SetBrowAngles(float leftZ, float rightZ, float yPos)
    {
        if (leftBrow != null)
        {
            leftBrow.localRotation = Quaternion.Euler(0f, 0f, leftZ);
            leftBrow.localPosition = new Vector3(leftBrow.localPosition.x, yPos, leftBrow.localPosition.z);
        }
        if (rightBrow != null)
        {
            rightBrow.localRotation = Quaternion.Euler(0f, 0f, rightZ);
            rightBrow.localPosition = new Vector3(rightBrow.localPosition.x, yPos, rightBrow.localPosition.z);
        }
    }

    void Update()
    {
        if (dogRoot != null)
            dogRoot.transform.localScale = Vector3.one * dogScale;

        HandleDesktopCameraControls();
        AnimateDog();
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

    void AnimateDog()
    {
        if (dogRoot == null) return;

        animTime += Time.deltaTime * animSpeed;
        headLookEulerOffset = Vector3.Lerp(headLookEulerOffset, targetHeadLookEuler, Time.deltaTime * 10f);

        leftEarBoost = Mathf.Lerp(leftEarBoost, 0f, Time.deltaTime * 3.2f);
        rightEarBoost = Mathf.Lerp(rightEarBoost, 0f, Time.deltaTime * 3.2f);
        tailBoost = Mathf.Lerp(tailBoost, 0f, Time.deltaTime * 2.5f);

        float breath = Mathf.Sin(animTime * 2.4f);
        float wagSpeed = currentExpression == DogExpressionState.Happy ? 14f :
                         currentExpression == DogExpressionState.Sad ? 2.5f : 6f;
        float wagAmp = currentExpression == DogExpressionState.Happy ? 32f :
                       currentExpression == DogExpressionState.Sad ? 6f : 14f;

        if (bodyPivot != null)
        {
            bodyPivot.localPosition = new Vector3(0f, 0.45f + breath * 0.008f, 0f);
            Quaternion targetBody = Quaternion.Euler(
                targetBodyEuler.x + breath * 1.2f,
                targetBodyEuler.y + Mathf.Sin(animTime * 1.5f) * 2.5f,
                targetBodyEuler.z
            );
            bodyPivot.localRotation = Quaternion.Lerp(bodyPivot.localRotation, targetBody, Time.deltaTime * 10f);
        }

        if (headPivot != null)
        {
            Quaternion targetHead = Quaternion.Euler(
                targetHeadEuler.x + headLookEulerOffset.x + breath * 1.8f,
                targetHeadEuler.y + headLookEulerOffset.y,
                targetHeadEuler.z + headLookEulerOffset.z + Mathf.Sin(animTime * 2.0f) * 1.5f
            );
            headPivot.localRotation = Quaternion.Lerp(headPivot.localRotation, targetHead, Time.deltaTime * 10f);
        }

        float earWave = Mathf.Sin(animTime * 7.5f) * 10f;
        float droopBase = currentExpression == DogExpressionState.Sad ? 22f :
                          currentExpression == DogExpressionState.Sleepy ? 26f : -8f;

        if (leftEarPivot != null)
        {
            Quaternion lEar = Quaternion.Euler(0f, 0f, droopBase + earWave * 0.5f + leftEarBoost);
            leftEarPivot.localRotation = Quaternion.Lerp(leftEarPivot.localRotation, lEar, Time.deltaTime * 12f);
        }

        if (rightEarPivot != null)
        {
            Quaternion rEar = Quaternion.Euler(0f, 0f, -droopBase - earWave * 0.5f - rightEarBoost);
            rightEarPivot.localRotation = Quaternion.Lerp(rightEarPivot.localRotation, rEar, Time.deltaTime * 12f);
        }

        if (tailPivot != null)
        {
            float tailWag = Mathf.Sin(animTime * wagSpeed) * (wagAmp + tailBoost);
            float tailPitch = currentExpression == DogExpressionState.Happy ? -22f :
                              currentExpression == DogExpressionState.Sad ? 26f : 0f;
            Quaternion targetTail = Quaternion.Euler(tailPitch, tailWag, 0f);
            tailPivot.localRotation = Quaternion.Lerp(tailPivot.localRotation, targetTail, Time.deltaTime * 14f);
        }

        float legShift = Mathf.Sin(animTime * 2.0f) * 2.0f;
        if (frontLeftLeg != null) frontLeftLeg.localRotation = Quaternion.Euler(legShift, 0f, 0f);
        if (frontRightLeg != null) frontRightLeg.localRotation = Quaternion.Euler(-legShift, 0f, 0f);
        if (backLeftLeg != null) backLeftLeg.localRotation = Quaternion.Euler(-legShift * 0.7f, 0f, 0f);
        if (backRightLeg != null) backRightLeg.localRotation = Quaternion.Euler(legShift * 0.7f, 0f, 0f);
    }

    public void SetHappy() { ApplyExpressionPose(DogExpressionState.Happy); tailBoost = 18f; }
    public void SetSad() { ApplyExpressionPose(DogExpressionState.Sad); }
    public void SetAngry() { ApplyExpressionPose(DogExpressionState.Angry); }
    public void SetSurprised() { ApplyExpressionPose(DogExpressionState.Surprised); leftEarBoost = 16f; rightEarBoost = 16f; }
    public void SetSleepy() { ApplyExpressionPose(DogExpressionState.Sleepy); }
    public void SetWink() { ApplyExpressionPose(DogExpressionState.Wink); rightEarBoost = 14f; }

    public void LookLeft() { targetHeadLookEuler = new Vector3(0f, -28f, 0f); }
    public void LookRight() { targetHeadLookEuler = new Vector3(0f, 28f, 0f); }
    public void LookUp() { targetHeadLookEuler = new Vector3(-20f, 0f, 0f); }
    public void LookDown() { targetHeadLookEuler = new Vector3(20f, 0f, 0f); }
    public void ResetHead() { targetHeadLookEuler = Vector3.zero; }

    public void WiggleLeftEar() { leftEarBoost = 32f; }
    public void WiggleRightEar() { rightEarBoost = 32f; }
    public void WiggleBothEars() { leftEarBoost = 32f; rightEarBoost = 32f; }
    public void WagTail() { tailBoost = 35f; }

    public void RotateDogLeft()
    {
        if (dogRoot != null) dogRoot.transform.Rotate(0f, -25f, 0f, Space.World);
    }

    public void RotateDogRight()
    {
        if (dogRoot != null) dogRoot.transform.Rotate(0f, 25f, 0f, Space.World);
    }

    public void OnSpeedSliderChanged(float val)
    {
        animSpeed = Mathf.Round(val * 10f) / 10f;
        UpdateExplanationAndUI();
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
        if (quizPanel != null) quizPanel.SetActive(false);
    }

    void DisplayQuestion()
    {
        answeredCurrent = false;

        if (currentQuestionIndex >= questions.Count)
        {
            quizQuestionText.text = "QUIZ COMPLETED!\nGreat job exploring Dog Expressions.";
            quizScoreText.text = $"Final Score: {score} / {questions.Count}";
            quizFeedbackText.text = "Tap RESTART to try again or CLOSE to return.";
            for (int i = 0; i < quizOptionButtons.Length; i++)
                quizOptionButtons[i].gameObject.SetActive(false);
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
            if (hasOption) quizOptionLabels[i].text = q.options[i];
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
            quizFeedbackText.text = $"Not quite! Answer: {q.options[q.correctIndex]}";
        }

        quizScoreText.text = $"Question {currentQuestionIndex + 1} / {questions.Count}   |   Score: {score}";
        for (int i = 0; i < quizOptionButtons.Length; i++)
            quizOptionButtons[i].interactable = false;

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

    void UpdateExplanationAndUI()
    {
        if (speedLabelText != null)
            speedLabelText.text = $"Speed: {animSpeed:0.0}x";

        if (infoText != null)
        {
            string desc = currentExpression switch
            {
                DogExpressionState.Happy => "HAPPY: Bright eyes, raised brows, playful tongue, and lively wagging tail.",
                DogExpressionState.Sad => "SAD: Lowered head, drooped ears, angled sad brows, and slow tail.",
                DogExpressionState.Angry => "ANGRY: Furrowed brows, narrowed eyes, and firm stance.",
                DogExpressionState.Surprised => "SURPRISED: Wide eyes, lifted brows, and perked ears.",
                DogExpressionState.Sleepy => "SLEEPY: Heavy eyelids, tilted head, and calm resting posture.",
                DogExpressionState.Wink => "WINK: Playful single-eye wink with a cheerful smile.",
                _ => ""
            };

            infoText.text = $"DOG EXPRESSION — {currentExpression.ToString().ToUpper()}\n{desc}";
        }

        if (statusText != null)
            statusText.text = $"Expression: {currentExpression}  |  Speed: {animSpeed:0.0}x  |  Desktop: WASD/Arrows, Q/E";
    }

    void CreateAutoUI()
    {
        GameObject canvasGo = new GameObject("AutoDogCanvas");
        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 25;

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

        GameObject topPanel = CreatePanel(canvasGo.transform, "TopExplanationPanel",
            new Vector2(0.04f, 0.80f), new Vector2(0.96f, 0.935f), new Color(0.05f, 0.08f, 0.16f, 0.90f));

        infoText = CreateLabel(topPanel.transform, "InfoText", "",
            builtinFont, 22, TextAnchor.UpperLeft, Color.white);
        SetFullStretch(infoText.rectTransform, 14f);

        statusText = CreateLabel(topPanel.transform, "StatusText", "",
            builtinFont, 18, TextAnchor.LowerLeft, new Color(0.55f, 0.95f, 0.75f));
        SetFullStretch(statusText.rectTransform, 10f);

        GameObject bottomPanel = CreatePanel(canvasGo.transform, "BottomControlsPanel",
            new Vector2(0.03f, 0.02f), new Vector2(0.97f, 0.31f), new Color(0.05f, 0.08f, 0.16f, 0.90f));

        MakeButton(bottomPanel.transform, "HappyBtn", "HAPPY", new Vector2(0.015f, 0.74f), new Vector2(0.175f, 0.95f),
            new Color(0.16f, 0.72f, 0.45f), builtinFont, SetHappy, 17);
        MakeButton(bottomPanel.transform, "SadBtn", "SAD", new Vector2(0.185f, 0.74f), new Vector2(0.340f, 0.95f),
            new Color(0.22f, 0.52f, 0.85f), builtinFont, SetSad, 17);
        MakeButton(bottomPanel.transform, "AngryBtn", "ANGRY", new Vector2(0.350f, 0.74f), new Vector2(0.505f, 0.95f),
            new Color(0.80f, 0.24f, 0.24f), builtinFont, SetAngry, 17);
        MakeButton(bottomPanel.transform, "SurprisedBtn", "SURPRISE", new Vector2(0.515f, 0.74f), new Vector2(0.670f, 0.95f),
            new Color(0.85f, 0.58f, 0.14f), builtinFont, SetSurprised, 16);
        MakeButton(bottomPanel.transform, "SleepyBtn", "SLEEPY", new Vector2(0.680f, 0.74f), new Vector2(0.830f, 0.95f),
            new Color(0.45f, 0.34f, 0.78f), builtinFont, SetSleepy, 16);
        MakeButton(bottomPanel.transform, "WinkBtn", "WINK", new Vector2(0.840f, 0.74f), new Vector2(0.985f, 0.95f),
            new Color(0.82f, 0.32f, 0.65f), builtinFont, SetWink, 17);

        MakeButton(bottomPanel.transform, "LookLeftBtn", "LOOK L", new Vector2(0.015f, 0.49f), new Vector2(0.175f, 0.69f),
            new Color(0.22f, 0.28f, 0.40f), builtinFont, LookLeft, 16);
        MakeButton(bottomPanel.transform, "LookRightBtn", "LOOK R", new Vector2(0.185f, 0.49f), new Vector2(0.340f, 0.69f),
            new Color(0.22f, 0.28f, 0.40f), builtinFont, LookRight, 16);
        MakeButton(bottomPanel.transform, "LookUpBtn", "LOOK UP", new Vector2(0.350f, 0.49f), new Vector2(0.505f, 0.69f),
            new Color(0.22f, 0.28f, 0.40f), builtinFont, LookUp, 16);
        MakeButton(bottomPanel.transform, "LookDownBtn", "LOOK DN", new Vector2(0.515f, 0.49f), new Vector2(0.670f, 0.69f),
            new Color(0.22f, 0.28f, 0.40f), builtinFont, LookDown, 16);
        MakeButton(bottomPanel.transform, "ResetHeadBtn", "RESET HD", new Vector2(0.680f, 0.49f), new Vector2(0.830f, 0.69f),
            new Color(0.65f, 0.25f, 0.25f), builtinFont, ResetHead, 15);
        MakeButton(bottomPanel.transform, "WagTailBtn", "WAG TAIL", new Vector2(0.840f, 0.49f), new Vector2(0.985f, 0.69f),
            new Color(0.18f, 0.62f, 0.52f), builtinFont, WagTail, 15);

        MakeButton(bottomPanel.transform, "EarLeftBtn", "EAR L", new Vector2(0.015f, 0.25f), new Vector2(0.325f, 0.44f),
            new Color(0.28f, 0.33f, 0.46f), builtinFont, WiggleLeftEar, 17);
        MakeButton(bottomPanel.transform, "EarRightBtn", "EAR R", new Vector2(0.340f, 0.25f), new Vector2(0.655f, 0.44f),
            new Color(0.28f, 0.33f, 0.46f), builtinFont, WiggleRightEar, 17);
        MakeButton(bottomPanel.transform, "EarBothBtn", "BOTH EARS", new Vector2(0.670f, 0.25f), new Vector2(0.985f, 0.44f),
            new Color(0.35f, 0.28f, 0.56f), builtinFont, WiggleBothEars, 17);

        MakeButton(bottomPanel.transform, "RotLeftBtn", "ROTATE L", new Vector2(0.015f, 0.04f), new Vector2(0.25f, 0.21f),
            new Color(0.20f, 0.24f, 0.34f), builtinFont, RotateDogLeft, 16);

        speedLabelText = CreateLabel(bottomPanel.transform, "SpeedLabel", "Speed: 1.0x",
            builtinFont, 17, TextAnchor.UpperCenter, Color.white);
        SetAnchorRect(speedLabelText.rectTransform, new Vector2(0.27f, 0.12f), new Vector2(0.73f, 0.23f));

        CreateSpeedSlider(bottomPanel.transform, new Vector2(0.28f, 0.04f), new Vector2(0.72f, 0.13f));

        MakeButton(bottomPanel.transform, "RotRightBtn", "ROTATE R", new Vector2(0.75f, 0.04f), new Vector2(0.985f, 0.21f),
            new Color(0.20f, 0.24f, 0.34f), builtinFont, RotateDogRight, 16);

        CreateQuizPanel(canvasGo.transform, builtinFont);
    }

    void CreateSpeedSlider(Transform parent, Vector2 anchorMin, Vector2 anchorMax)
    {
        GameObject sliderGo = new GameObject("SpeedSlider");
        sliderGo.transform.SetParent(parent, false);
        RectTransform rt = sliderGo.AddComponent<RectTransform>();
        SetAnchorRect(rt, anchorMin, anchorMax);

        Image bg = sliderGo.AddComponent<Image>();
        bg.color = new Color(0.15f, 0.18f, 0.25f);

        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(sliderGo.transform, false);
        RectTransform fillAreaRt = fillArea.AddComponent<RectTransform>();
        SetAnchorRect(fillAreaRt, new Vector2(0.04f, 0.2f), new Vector2(0.96f, 0.8f));

        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(fillArea.transform, false);
        RectTransform fillRt = fill.AddComponent<RectTransform>();
        fillRt.sizeDelta = Vector2.zero;
        Image fillImg = fill.AddComponent<Image>();
        fillImg.color = new Color(0.25f, 0.75f, 0.55f);

        GameObject handleArea = new GameObject("Handle Slide Area");
        handleArea.transform.SetParent(sliderGo.transform, false);
        RectTransform handleAreaRt = handleArea.AddComponent<RectTransform>();
        SetAnchorRect(handleAreaRt, new Vector2(0.04f, 0f), new Vector2(0.96f, 1f));

        GameObject handle = new GameObject("Handle");
        handle.transform.SetParent(handleArea.transform, false);
        RectTransform handleRt = handle.AddComponent<RectTransform>();
        handleRt.sizeDelta = new Vector2(24f, 0f);
        Image handleImg = handle.AddComponent<Image>();
        handleImg.color = Color.white;

        speedSlider = sliderGo.AddComponent<Slider>();
        speedSlider.fillRect = fillRt;
        speedSlider.handleRect = handleRt;
        speedSlider.targetGraphic = handleImg;
        speedSlider.minValue = 0.2f;
        speedSlider.maxValue = 2.5f;
        speedSlider.value = animSpeed;
        speedSlider.onValueChanged.AddListener(OnSpeedSliderChanged);
    }

    void CreateQuizPanel(Transform canvasParent, Font font)
    {
        quizPanel = CreatePanel(canvasParent, "QuizPanel",
            new Vector2(0.05f, 0.32f), new Vector2(0.95f, 0.78f), new Color(0.07f, 0.10f, 0.20f, 0.97f));

        quizScoreText = CreateLabel(quizPanel.transform, "QuizScoreText", "",
            font, 21, TextAnchor.UpperLeft, new Color(0.55f, 0.95f, 0.75f));
        SetAnchorRect(quizScoreText.rectTransform, new Vector2(0.04f, 0.88f), new Vector2(0.76f, 0.97f));

        MakeButton(quizPanel.transform, "CloseQuizBtn", "CLOSE",
            new Vector2(0.78f, 0.88f), new Vector2(0.96f, 0.97f),
            new Color(0.75f, 0.25f, 0.25f), font, CloseQuiz, 18);

        quizQuestionText = CreateLabel(quizPanel.transform, "QuizQuestionText", "",
            font, 23, TextAnchor.UpperLeft, Color.white);
        SetAnchorRect(quizQuestionText.rectTransform, new Vector2(0.04f, 0.66f), new Vector2(0.96f, 0.86f));

        float[] yTops = { 0.62f, 0.49f, 0.36f, 0.23f };
        float[] yBots = { 0.51f, 0.38f, 0.25f, 0.12f };

        for (int i = 0; i < 4; i++)
        {
            int capturedIdx = i;
            GameObject optGo = new GameObject($"OptionBtn_{i}");
            optGo.transform.SetParent(quizPanel.transform, false);

            RectTransform rt = optGo.AddComponent<RectTransform>();
            SetAnchorRect(rt, new Vector2(0.04f, yBots[i]), new Vector2(0.96f, yTops[i]));

            Image img = optGo.AddComponent<Image>();
            img.color = new Color(0.18f, 0.24f, 0.36f);

            Button btn = optGo.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => OnAnswerSelected(capturedIdx));

            Text lbl = CreateLabel(optGo.transform, "Label", "", font, 19, TextAnchor.MiddleLeft, Color.white);
            SetFullStretch(lbl.rectTransform, 10f);

            quizOptionButtons[i] = btn;
            quizOptionLabels[i] = lbl;
        }

        quizFeedbackText = CreateLabel(quizPanel.transform, "QuizFeedbackText", "",
            font, 20, TextAnchor.MiddleLeft, new Color(1f, 0.85f, 0.35f));
        SetAnchorRect(quizFeedbackText.rectTransform, new Vector2(0.04f, 0.02f), new Vector2(0.72f, 0.10f));

        MakeButton(quizPanel.transform, "RestartQuizBtn", "RESTART",
            new Vector2(0.74f, 0.02f), new Vector2(0.96f, 0.10f),
            new Color(0.20f, 0.55f, 0.85f), font, RestartQuiz, 18);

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
        Color bgColor, Font font, UnityEngine.Events.UnityAction onClick, int fontSize = 20)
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

        Text txt = CreateLabel(btnGo.transform, "Label", label, font, fontSize, TextAnchor.MiddleCenter, Color.white);
        SetFullStretch(txt.rectTransform, 3f);
    }
}