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

public class SecondAnimationAutoSetup : MonoBehaviour
{
    public enum HumanAnimState { Idle, Walk, Run, Jump, Wave }

    [System.Serializable]
    public struct QuizQuestion
    {
        public string question;
        public string[] options;
        public int correctIndex;
    }

    [Header("Scene Navigation")]
    public string homeSceneName = "Home";

    [Header("Optional Existing Animator & Model")]
    public Animator optionalHumanAnimator;
    [Tooltip("Optional prefab in Assets/Resources/Characters/RealHuman.prefab")]
    public string resourceHumanPrefabPath = "Characters/RealHuman";

    [Header("Framing & Character Scale")]
    [Tooltip("Overall height scale so the full character fits cleanly between top and bottom UI")]
    public float characterScale = 0.68f;
    public Vector3 rootStartLocalPos = new Vector3(0f, -0.44f, 2.55f);

    [Header("Runtime State")]
    public HumanAnimState currentAnim = HumanAnimState.Idle;
    public float animSpeed = 1.0f;

    private Camera activeCamera;
    private GameObject characterRoot;
    private Transform bodyRigRoot;
    private Transform headPivot;
    private Transform leftArmPivot;
    private Transform rightArmPivot;
    private Transform leftForearmPivot;
    private Transform rightForearmPivot;
    private Transform leftLegPivot;
    private Transform rightLegPivot;
    private Transform leftShinPivot;
    private Transform rightShinPivot;

    private float animTime = 0f;
    private float jumpPhase = 0f;
    private bool isJumping = false;

    // Cached procedural meshes
    private Mesh torsoMesh;
    private Mesh limbMesh;
    private Mesh shoeMesh;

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
        InitQuizQuestions();
        BuildProceduralMeshes();
        SetupEnvironmentAndCamera();
        CreateProceduralHumanCharacter();
        CreateAutoUI();
        UpdateExplanationAndUI();
    }

    void OnDestroy()
    {
        if (torsoMesh != null) Destroy(torsoMesh);
        if (limbMesh != null) Destroy(limbMesh);
        if (shoeMesh != null) Destroy(shoeMesh);
    }

    void InitQuizQuestions()
    {
        questions.Clear();

        questions.Add(new QuizQuestion
        {
            question = "1. What is Skeletal / Character Animation?",
            options = new[]
            {
                "Moving connected body parts/bones over time to create natural motion",
                "Changing only the screen resolution",
                "Deleting audio listeners from the scene",
                "Saving a text file"
            },
            correctIndex = 0
        });

        questions.Add(new QuizQuestion
        {
            question = "2. How does a WALK cycle differ from a RUN cycle?",
            options = new[]
            {
                "Run is faster with larger stride and brief airborne/high-energy motion",
                "Walk has no leg movement at all",
                "Run only rotates the camera",
                "Walk reverses time"
            },
            correctIndex = 0
        });

        questions.Add(new QuizQuestion
        {
            question = "3. What happens when you press STOP on a character animation?",
            options = new[]
            {
                "Returns to a calm Idle/rest pose and stops active movement",
                "Loads the Home scene immediately",
                "Destroys the character mesh",
                "Sets speed to 100x"
            },
            correctIndex = 0
        });

        questions.Add(new QuizQuestion
        {
            question = "4. What does increasing the animation speed multiplier (e.g., 1.0x to 2.0x) do?",
            options = new[]
            {
                "Makes the animation cycle play faster",
                "Makes the character invisible",
                "Turns off lighting",
                "Locks the camera"
            },
            correctIndex = 0
        });

        questions.Add(new QuizQuestion
        {
            question = "5. Why are pivot points (like hips, shoulders, head) important in human animation?",
            options = new[]
            {
                "Each limb rotates naturally around its joint pivot instead of floating apart",
                "They replace all UI buttons",
                "They automatically translate text",
                "They reduce APK size to zero"
            },
            correctIndex = 0
        });
    }

    // --- CUSTOM PROCEDURAL MESHES WITH OUTWARD NORMALS ---
    void BuildProceduralMeshes()
    {
        torsoMesh = CreateLoftedBodyMesh(
            new[] { 0.00f, 0.12f, 0.25f, 0.40f, 0.54f },
            new[] { 0.145f, 0.132f, 0.125f, 0.195f, 0.175f },
            new[] { 0.105f, 0.095f, 0.095f, 0.122f, 0.105f },
            28
        );

        limbMesh = CreateLoftedBodyMesh(
            new[] { -0.34f, -0.27f, -0.17f, -0.06f, 0.00f },
            new[] { 0.036f, 0.046f, 0.055f, 0.062f, 0.056f },
            new[] { 0.036f, 0.046f, 0.056f, 0.064f, 0.056f },
            20
        );

        shoeMesh = CreateSculptedShoeMesh(0.105f, 0.065f, 0.22f);
    }

    Mesh CreateLoftedBodyMesh(float[] yLevels, float[] rxLevels, float[] rzLevels, int radialSegs)
    {
        int rings = yLevels.Length;
        List<Vector3> verts = new List<Vector3>();
        List<int> tris = new List<int>();

        for (int r = 0; r < rings; r++)
        {
            float y = yLevels[r];
            float rx = rxLevels[r];
            float rz = rzLevels[r];
            for (int s = 0; s <= radialSegs; s++)
            {
                float u = s / (float)radialSegs;
                float ang = u * Mathf.PI * 2f;
                float x = Mathf.Cos(ang) * rx;
                float z = Mathf.Sin(ang) * rz;
                verts.Add(new Vector3(x, y, z));
            }
        }

        int stride = radialSegs + 1;
        for (int r = 0; r < rings - 1; r++)
        {
            for (int s = 0; s < radialSegs; s++)
            {
                int i0 = r * stride + s;
                int i1 = i0 + 1;
                int i2 = (r + 1) * stride + s;
                int i3 = i2 + 1;

                tris.Add(i0);
                tris.Add(i1);
                tris.Add(i2);

                tris.Add(i1);
                tris.Add(i3);
                tris.Add(i2);
            }
        }

        int bottomCenterIdx = verts.Count;
        verts.Add(new Vector3(0f, yLevels[0], 0f));
        for (int s = 0; s < radialSegs; s++)
        {
            tris.Add(bottomCenterIdx);
            tris.Add(s);
            tris.Add(s + 1);
        }

        int topRingStart = (rings - 1) * stride;
        int topCenterIdx = verts.Count;
        verts.Add(new Vector3(0f, yLevels[rings - 1], 0f));
        for (int s = 0; s < radialSegs; s++)
        {
            tris.Add(topCenterIdx);
            tris.Add(topRingStart + s + 1);
            tris.Add(topRingStart + s);
        }

        Mesh m = new Mesh();
        m.name = "ProceduralLoftMesh";
        m.SetVertices(verts);
        m.SetTriangles(tris, 0);
        m.RecalculateNormals();
        m.RecalculateBounds();
        return m;
    }

    Mesh CreateSculptedShoeMesh(float width, float height, float depth)
    {
        GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Mesh m = Instantiate(temp.GetComponent<MeshFilter>().sharedMesh);
        DestroyImmediate(temp);

        Vector3[] v = m.vertices;
        for (int i = 0; i < v.Length; i++)
        {
            float sx = Mathf.Sign(v[i].x);
            float sy = Mathf.Sign(v[i].y);
            float sz = Mathf.Sign(v[i].z);

            float px = sx * (width * 0.5f);
            float py = sy * (height * 0.5f);
            float pz = sz * (depth * 0.5f);

            // Toe points along +Z local (which faces camera after 180 deg Y rotation)
            if (v[i].z > 0f)
            {
                px *= 0.84f;
                if (v[i].y > 0f) py *= 0.72f;
            }
            v[i] = new Vector3(px, py, pz);
        }

        m.vertices = v;
        m.RecalculateNormals();
        m.RecalculateBounds();
        return m;
    }

    GameObject CreateMeshPart(Transform parent, string name, Mesh mesh, Material mat, Vector3 localPos, Vector3 localEuler, Vector3 localScale)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localRotation = Quaternion.Euler(localEuler);
        go.transform.localScale = localScale;

        MeshFilter mf = go.AddComponent<MeshFilter>();
        mf.sharedMesh = mesh;

        MeshRenderer mr = go.AddComponent<MeshRenderer>();
        mr.sharedMaterial = mat;
        return go;
    }

    Material CreateSafeMaterial(Color color, float smoothness = 0.32f, float metallic = 0.0f)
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
            GameObject lightGo = new GameObject("Key Light");
            Light l = lightGo.AddComponent<Light>();
            l.type = LightType.Directional;
            l.intensity = 1.25f;
            l.color = new Color(1.0f, 0.97f, 0.92f);
            lightGo.transform.rotation = Quaternion.Euler(35f, -25f, 0f);
        }

        if (GameObject.Find("Rim Fill Light") == null)
        {
            GameObject rimGo = new GameObject("Rim Fill Light");
            Light rim = rimGo.AddComponent<Light>();
            rim.type = LightType.Directional;
            rim.intensity = 0.45f;
            rim.color = new Color(0.55f, 0.75f, 1.0f);
            rimGo.transform.rotation = Quaternion.Euler(20f, 145f, 0f);
        }

#if UNITY_XR_ARFOUNDATION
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
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.11f, 0.14f, 0.22f, 1f);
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
        }
#else
        Camera existingCam = Camera.main;
        if (existingCam == null)
        {
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            existingCam = camGo.AddComponent<Camera>();
            existingCam.clearFlags = CameraClearFlags.SolidColor;
            existingCam.backgroundColor = new Color(0.11f, 0.14f, 0.22f, 1f);
            existingCam.nearClipPlane = 0.05f;
            existingCam.farClipPlane = 100f;
            camGo.AddComponent<AudioListener>();
        }
        activeCamera = existingCam;
#endif
    }

    void CreateProceduralHumanCharacter()
    {
        if (characterRoot != null) Destroy(characterRoot);

        characterRoot = new GameObject("HumanAnimationCharacter");
        if (activeCamera != null)
        {
            characterRoot.transform.position = activeCamera.transform.position +
                activeCamera.transform.forward * rootStartLocalPos.z +
                Vector3.up * rootStartLocalPos.y;
            // Rotated 180 deg so local +Z points toward camera (-Z world)
            characterRoot.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        }
        characterRoot.transform.localScale = Vector3.one * characterScale;

        GameObject rigGo = new GameObject("BodyRig");
        rigGo.transform.SetParent(characterRoot.transform, false);
        bodyRigRoot = rigGo.transform;

        if (!string.IsNullOrEmpty(resourceHumanPrefabPath))
        {
            GameObject prefab = Resources.Load<GameObject>(resourceHumanPrefabPath);
            if (prefab != null)
            {
                GameObject inst = Instantiate(prefab, bodyRigRoot, false);
                inst.name = "RealHumanPrefab";
                inst.transform.localPosition = Vector3.zero;
                inst.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                if (optionalHumanAnimator == null)
                    optionalHumanAnimator = inst.GetComponentInChildren<Animator>();
                return;
            }
        }

        if (optionalHumanAnimator == null)
        {
            optionalHumanAnimator = characterRoot.GetComponent<Animator>();
        }

        Material skinMat = CreateSafeMaterial(new Color(0.91f, 0.70f, 0.54f), 0.36f);
        Material hairMat = CreateSafeMaterial(new Color(0.10f, 0.07f, 0.05f), 0.34f);
        Material shirtMat = CreateSafeMaterial(new Color(0.18f, 0.48f, 0.85f), 0.24f);
        Material collarMat = CreateSafeMaterial(new Color(0.94f, 0.96f, 0.99f), 0.25f);
        Material beltMat = CreateSafeMaterial(new Color(0.12f, 0.11f, 0.10f), 0.40f);
        Material pantsMat = CreateSafeMaterial(new Color(0.16f, 0.21f, 0.32f), 0.18f);
        Material shoeMat = CreateSafeMaterial(new Color(0.08f, 0.08f, 0.10f), 0.42f);
        Material soleMat = CreateSafeMaterial(new Color(0.75f, 0.77f, 0.80f), 0.25f);
        Material eyeWhiteMat = CreateSafeMaterial(new Color(0.97f, 0.97f, 0.99f), 0.55f);
        Material irisMat = CreateSafeMaterial(new Color(0.15f, 0.10f, 0.07f), 0.55f);
        Material lipMat = CreateSafeMaterial(new Color(0.75f, 0.42f, 0.40f), 0.40f);

        // Torso
        CreateMeshPart(bodyRigRoot, "TorsoMesh", torsoMesh, shirtMat,
            new Vector3(0f, 0.82f, 0f), Vector3.zero, Vector3.one);

        // Belt & Hip base
        GameObject belt = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        belt.name = "Belt";
        belt.transform.SetParent(bodyRigRoot, false);
        belt.transform.localPosition = new Vector3(0f, 0.94f, 0f);
        belt.transform.localScale = new Vector3(0.268f, 0.020f, 0.194f);
        belt.GetComponent<Renderer>().material = beltMat;

        GameObject hipBase = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        hipBase.name = "HipBase";
        hipBase.transform.SetParent(bodyRigRoot, false);
        hipBase.transform.localPosition = new Vector3(0f, 0.83f, 0f);
        hipBase.transform.localScale = new Vector3(0.285f, 0.105f, 0.205f);
        hipBase.GetComponent<Renderer>().material = pantsMat;

        // Collar & Neck
        GameObject collar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        collar.name = "Collar";
        collar.transform.SetParent(bodyRigRoot, false);
        collar.transform.localPosition = new Vector3(0f, 1.365f, 0f);
        collar.transform.localScale = new Vector3(0.122f, 0.022f, 0.122f);
        collar.GetComponent<Renderer>().material = collarMat;

        GameObject neck = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        neck.name = "Neck";
        neck.transform.SetParent(bodyRigRoot, false);
        neck.transform.localPosition = new Vector3(0f, 1.39f, 0f);
        neck.transform.localScale = new Vector3(0.082f, 0.042f, 0.082f);
        neck.GetComponent<Renderer>().material = skinMat;

        // Head Pivot
        GameObject headPivotGo = new GameObject("HeadPivot");
        headPivotGo.transform.SetParent(bodyRigRoot, false);
        headPivotGo.transform.localPosition = new Vector3(0f, 1.43f, 0f);
        headPivot = headPivotGo.transform;

        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.name = "Head";
        head.transform.SetParent(headPivot, false);
        head.transform.localPosition = new Vector3(0f, 0.125f, 0f);
        head.transform.localScale = new Vector3(0.188f, 0.232f, 0.202f);
        head.GetComponent<Renderer>().material = skinMat;

        // Hair: Crown & back slightly toward -Z, Front fringe/swept hair toward +Z (camera)
        GameObject hairCrown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        hairCrown.name = "HairCrown";
        hairCrown.transform.SetParent(headPivot, false);
        hairCrown.transform.localPosition = new Vector3(0f, 0.165f, -0.015f);
        hairCrown.transform.localScale = new Vector3(0.202f, 0.172f, 0.218f);
        hairCrown.GetComponent<Renderer>().material = hairMat;

        GameObject hairFront = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        hairFront.name = "HairFront";
        hairFront.transform.SetParent(headPivot, false);
        hairFront.transform.localPosition = new Vector3(-0.015f, 0.202f, 0.055f);
        hairFront.transform.localScale = new Vector3(0.172f, 0.078f, 0.108f);
        hairFront.GetComponent<Renderer>().material = hairMat;

        // Ears
        BuildEar(headPivot, "EarL", new Vector3(-0.096f, 0.12f, 0f), skinMat);
        BuildEar(headPivot, "EarR", new Vector3(0.096f, 0.12f, 0f), skinMat);

        // Eyes, Brows, Nose, Mouth all on +Z (front of head facing camera)
        // Note: In local space where +Z faces camera (-Z world), character's left is -X, right is +X
        BuildEye(headPivot, "EyeL", new Vector3(-0.041f, 0.132f, 0.085f), eyeWhiteMat, irisMat, hairMat);
        BuildEye(headPivot, "EyeR", new Vector3(0.041f, 0.132f, 0.085f), eyeWhiteMat, irisMat, hairMat);

        GameObject nose = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        nose.name = "Nose";
        nose.transform.SetParent(headPivot, false);
        nose.transform.localPosition = new Vector3(0f, 0.112f, 0.102f);
        nose.transform.localScale = new Vector3(0.023f, 0.035f, 0.030f);
        nose.GetComponent<Renderer>().material = skinMat;

        GameObject mouth = GameObject.CreatePrimitive(PrimitiveType.Cube);
        mouth.name = "Mouth";
        mouth.transform.SetParent(headPivot, false);
        mouth.transform.localPosition = new Vector3(0f, 0.066f, 0.090f);
        mouth.transform.localScale = new Vector3(0.040f, 0.010f, 0.014f);
        mouth.GetComponent<Renderer>().material = lipMat;

        // Articulated Arms
        GameObject lArmPivotGo = new GameObject("LeftArmPivot");
        lArmPivotGo.transform.SetParent(bodyRigRoot, false);
        lArmPivotGo.transform.localPosition = new Vector3(-0.205f, 1.32f, 0f);
        leftArmPivot = lArmPivotGo.transform;
        leftForearmPivot = BuildArticulatedArm(leftArmPivot, "Left", shirtMat, skinMat);

        GameObject rArmPivotGo = new GameObject("RightArmPivot");
        rArmPivotGo.transform.SetParent(bodyRigRoot, false);
        rArmPivotGo.transform.localPosition = new Vector3(0.205f, 1.32f, 0f);
        rightArmPivot = rArmPivotGo.transform;
        rightForearmPivot = BuildArticulatedArm(rightArmPivot, "Right", shirtMat, skinMat);

        // Articulated Legs
        GameObject lLegPivotGo = new GameObject("LeftLegPivot");
        lLegPivotGo.transform.SetParent(bodyRigRoot, false);
        lLegPivotGo.transform.localPosition = new Vector3(-0.086f, 0.82f, 0f);
        leftLegPivot = lLegPivotGo.transform;
        leftShinPivot = BuildArticulatedLeg(leftLegPivot, "Left", pantsMat, shoeMat, soleMat);

        GameObject rLegPivotGo = new GameObject("RightLegPivot");
        rLegPivotGo.transform.SetParent(bodyRigRoot, false);
        rLegPivotGo.transform.localPosition = new Vector3(0.086f, 0.82f, 0f);
        rightLegPivot = rLegPivotGo.transform;
        rightShinPivot = BuildArticulatedLeg(rightLegPivot, "Right", pantsMat, shoeMat, soleMat);
    }

    void BuildEar(Transform parent, string name, Vector3 localPos, Material skinMat)
    {
        GameObject ear = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ear.name = name;
        ear.transform.SetParent(parent, false);
        ear.transform.localPosition = localPos;
        ear.transform.localScale = new Vector3(0.020f, 0.042f, 0.032f);
        ear.GetComponent<Renderer>().material = skinMat;
    }

    void BuildEye(Transform parent, string name, Vector3 localPos, Material scleraMat, Material irisMat, Material browMat)
    {
        GameObject eye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        eye.name = name;
        eye.transform.SetParent(parent, false);
        eye.transform.localPosition = localPos;
        eye.transform.localScale = new Vector3(0.026f, 0.019f, 0.014f);
        eye.GetComponent<Renderer>().material = scleraMat;

        // Iris on +Z front of eye sphere
        GameObject iris = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        iris.name = name + "_Iris";
        iris.transform.SetParent(eye.transform, false);
        iris.transform.localPosition = new Vector3(0f, 0f, 0.55f);
        iris.transform.localScale = Vector3.one * 0.54f;
        iris.GetComponent<Renderer>().material = irisMat;

        GameObject brow = GameObject.CreatePrimitive(PrimitiveType.Cube);
        brow.name = name + "_Brow";
        brow.transform.SetParent(parent, false);
        brow.transform.localPosition = localPos + new Vector3(0f, 0.021f, 0.004f);
        brow.transform.localScale = new Vector3(0.030f, 0.007f, 0.011f);
        brow.GetComponent<Renderer>().material = browMat;
    }

    Transform BuildArticulatedArm(Transform shoulderPivot, string side, Material sleeveMat, Material skinMat)
    {
        GameObject shoulderCap = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        shoulderCap.name = side + "ShoulderCap";
        shoulderCap.transform.SetParent(shoulderPivot, false);
        shoulderCap.transform.localScale = new Vector3(0.102f, 0.102f, 0.102f);
        shoulderCap.GetComponent<Renderer>().material = sleeveMat;

        CreateMeshPart(shoulderPivot, side + "UpperArm", limbMesh, sleeveMat,
            new Vector3(0f, 0.01f, 0f), Vector3.zero, new Vector3(1.12f, 0.62f, 1.12f));

        GameObject elbowPivotGo = new GameObject(side + "ElbowPivot");
        elbowPivotGo.transform.SetParent(shoulderPivot, false);
        elbowPivotGo.transform.localPosition = new Vector3(0f, -0.20f, 0f);
        Transform elbowPivot = elbowPivotGo.transform;

        GameObject elbowJoint = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        elbowJoint.name = side + "ElbowJoint";
        elbowJoint.transform.SetParent(elbowPivot, false);
        elbowJoint.transform.localScale = new Vector3(0.070f, 0.070f, 0.070f);
        elbowJoint.GetComponent<Renderer>().material = skinMat;

        CreateMeshPart(elbowPivot, side + "Forearm", limbMesh, skinMat,
            new Vector3(0f, 0.01f, 0f), Vector3.zero, new Vector3(0.92f, 0.62f, 0.92f));

        GameObject hand = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        hand.name = side + "Hand";
        hand.transform.SetParent(elbowPivot, false);
        hand.transform.localPosition = new Vector3(0f, -0.22f, 0.01f);
        hand.transform.localScale = new Vector3(0.056f, 0.066f, 0.036f);
        hand.GetComponent<Renderer>().material = skinMat;

        return elbowPivot;
    }

    Transform BuildArticulatedLeg(Transform hipPivot, string side, Material pantsMat, Material shoeMat, Material soleMat)
    {
        GameObject hipJoint = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        hipJoint.name = side + "HipJoint";
        hipJoint.transform.SetParent(hipPivot, false);
        hipJoint.transform.localScale = new Vector3(0.122f, 0.122f, 0.122f);
        hipJoint.GetComponent<Renderer>().material = pantsMat;

        CreateMeshPart(hipPivot, side + "Thigh", limbMesh, pantsMat,
            new Vector3(0f, 0.01f, 0f), Vector3.zero, new Vector3(1.50f, 1.02f, 1.50f));

        GameObject kneePivotGo = new GameObject(side + "KneePivot");
        kneePivotGo.transform.SetParent(hipPivot, false);
        kneePivotGo.transform.localPosition = new Vector3(0f, -0.35f, 0f);
        Transform kneePivot = kneePivotGo.transform;

        GameObject kneeJoint = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        kneeJoint.name = side + "KneeJoint";
        kneeJoint.transform.SetParent(kneePivot, false);
        kneeJoint.transform.localScale = new Vector3(0.102f, 0.102f, 0.102f);
        kneeJoint.GetComponent<Renderer>().material = pantsMat;

        CreateMeshPart(kneePivot, side + "Shin", limbMesh, pantsMat,
            new Vector3(0f, 0.01f, 0f), Vector3.zero, new Vector3(1.22f, 1.02f, 1.22f));

        GameObject shoeGo = CreateMeshPart(kneePivot, side + "Shoe", shoeMesh, shoeMat,
            new Vector3(0f, -0.36f, 0.03f), Vector3.zero, Vector3.one);

        GameObject sole = GameObject.CreatePrimitive(PrimitiveType.Cube);
        sole.name = side + "ShoeSole";
        sole.transform.SetParent(shoeGo.transform, false);
        sole.transform.localPosition = new Vector3(0f, -0.026f, 0f);
        sole.transform.localScale = new Vector3(0.108f, 0.014f, 0.224f);
        sole.GetComponent<Renderer>().material = soleMat;

        return kneePivot;
    }

    void Update()
    {
        HandleDesktopCameraControls();
        AnimateHuman();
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

    void AnimateHuman()
    {
        if (characterRoot == null) return;

        if (optionalHumanAnimator != null && optionalHumanAnimator.runtimeAnimatorController != null)
        {
            optionalHumanAnimator.speed = animSpeed;
        }

        animTime += Time.deltaTime * animSpeed;

        Vector3 baseWorldPos = activeCamera != null
            ? activeCamera.transform.position + activeCamera.transform.forward * rootStartLocalPos.z + Vector3.up * rootStartLocalPos.y
            : rootStartLocalPos;

        float yJumpOffset = 0f;
        if (isJumping)
        {
            jumpPhase += Time.deltaTime * animSpeed * 3.5f;
            if (jumpPhase >= Mathf.PI)
            {
                isJumping = false;
                jumpPhase = 0f;
                currentAnim = HumanAnimState.Idle;
                UpdateExplanationAndUI();
            }
            else
            {
                yJumpOffset = Mathf.Sin(jumpPhase) * 0.35f;
            }
        }

        float swingAngle = 0f;
        float headNod = 0f;
        float rightArmWaveZ = 0f;
        float kneeBend = 0f;
        float elbowBend = 0f;

        float bodyBobY = 0f;
        float bodySwayZ = 0f;
        float bodyTwistY = 0f;
        float bodyLeanX = 0f;

        switch (currentAnim)
        {
            case HumanAnimState.Idle:
                bodyBobY = Mathf.Sin(animTime * 2.2f) * 0.008f;
                bodySwayZ = Mathf.Sin(animTime * 1.4f) * 1.2f;
                headNod = Mathf.Sin(animTime * 2.2f) * 2.2f;
                elbowBend = -12f;
                break;

            case HumanAnimState.Walk:
                swingAngle = Mathf.Sin(animTime * 5.5f) * 26f;
                kneeBend = Mathf.Max(0f, -Mathf.Cos(animTime * 5.5f)) * 28f;
                elbowBend = -24f;
                headNod = Mathf.Sin(animTime * 11f) * 2.0f;

                bodyBobY = Mathf.Abs(Mathf.Sin(animTime * 5.5f)) * 0.022f;
                bodySwayZ = Mathf.Sin(animTime * 5.5f) * 3.5f;
                bodyTwistY = Mathf.Sin(animTime * 5.5f) * 7.5f;
                bodyLeanX = 3.5f;
                break;

            case HumanAnimState.Run:
                swingAngle = Mathf.Sin(animTime * 10.5f) * 46f;
                kneeBend = Mathf.Max(0f, -Mathf.Cos(animTime * 10.5f)) * 55f;
                elbowBend = -48f;
                headNod = Mathf.Sin(animTime * 21f) * 3.5f;

                bodyBobY = Mathf.Abs(Mathf.Sin(animTime * 10.5f)) * 0.048f;
                bodySwayZ = Mathf.Sin(animTime * 10.5f) * 6.0f;
                bodyTwistY = Mathf.Sin(animTime * 10.5f) * 14.0f;
                bodyLeanX = 11.0f;
                break;

            case HumanAnimState.Jump:
                swingAngle = isJumping ? -22f : 0f;
                kneeBend = isJumping ? 34f : 0f;
                rightArmWaveZ = isJumping ? 132f : 0f;
                elbowBend = -28f;
                bodyLeanX = isJumping ? 7.0f : 0f;
                bodySwayZ = isJumping ? -2.5f : 0f;
                break;

            case HumanAnimState.Wave:
                rightArmWaveZ = 122f + Mathf.Sin(animTime * 10f) * 22f;
                elbowBend = -35f;
                headNod = Mathf.Sin(animTime * 4f) * 3.5f;
                bodySwayZ = Mathf.Sin(animTime * 4f) * 3.0f;
                bodyTwistY = -6.0f;
                break;
        }

        characterRoot.transform.position = Vector3.Lerp(
            characterRoot.transform.position,
            baseWorldPos + Vector3.up * yJumpOffset,
            Time.deltaTime * 12f
        );

        float lerpRate = Time.deltaTime * 14f;

        if (bodyRigRoot != null)
        {
            bodyRigRoot.localPosition = Vector3.Lerp(
                bodyRigRoot.localPosition,
                new Vector3(0f, bodyBobY, 0f),
                lerpRate
            );
            bodyRigRoot.localRotation = Quaternion.Lerp(
                bodyRigRoot.localRotation,
                Quaternion.Euler(bodyLeanX, bodyTwistY, bodySwayZ),
                lerpRate
            );
        }

        if (leftLegPivot != null) leftLegPivot.localRotation = Quaternion.Lerp(leftLegPivot.localRotation, Quaternion.Euler(swingAngle, 0f, 0f), lerpRate);
        if (rightLegPivot != null) rightLegPivot.localRotation = Quaternion.Lerp(rightLegPivot.localRotation, Quaternion.Euler(-swingAngle, 0f, 0f), lerpRate);
        if (leftShinPivot != null) leftShinPivot.localRotation = Quaternion.Lerp(leftShinPivot.localRotation, Quaternion.Euler(kneeBend, 0f, 0f), lerpRate);
        if (rightShinPivot != null) rightShinPivot.localRotation = Quaternion.Lerp(rightShinPivot.localRotation, Quaternion.Euler(kneeBend * 0.7f, 0f, 0f), lerpRate);

        if (leftArmPivot != null) leftArmPivot.localRotation = Quaternion.Lerp(leftArmPivot.localRotation, Quaternion.Euler(-swingAngle * 0.75f, 0f, 0f), lerpRate);
        if (leftForearmPivot != null) leftForearmPivot.localRotation = Quaternion.Lerp(leftForearmPivot.localRotation, Quaternion.Euler(elbowBend, 0f, 0f), lerpRate);

        if (rightArmPivot != null)
        {
            Quaternion targetRightArm = (currentAnim == HumanAnimState.Wave || currentAnim == HumanAnimState.Jump)
                ? Quaternion.Euler(0f, 0f, rightArmWaveZ)
                : Quaternion.Euler(swingAngle * 0.75f, 0f, 0f);
            rightArmPivot.localRotation = Quaternion.Lerp(rightArmPivot.localRotation, targetRightArm, lerpRate);
        }
        if (rightForearmPivot != null)
        {
            rightForearmPivot.localRotation = Quaternion.Lerp(rightForearmPivot.localRotation, Quaternion.Euler(elbowBend, 0f, 0f), lerpRate);
        }

        if (headPivot != null)
        {
            headPivot.localRotation = Quaternion.Lerp(
                headPivot.localRotation,
                Quaternion.Euler(headNod - bodyLeanX * 0.5f, -bodyTwistY * 0.5f, -bodySwayZ * 0.4f),
                lerpRate
            );
        }
    }

    public void SetWalk() { isJumping = false; currentAnim = HumanAnimState.Walk; UpdateExplanationAndUI(); }
    public void SetRun() { isJumping = false; currentAnim = HumanAnimState.Run; UpdateExplanationAndUI(); }
    public void SetStop() { isJumping = false; currentAnim = HumanAnimState.Idle; UpdateExplanationAndUI(); }

    public void SetJump()
    {
        currentAnim = HumanAnimState.Jump;
        isJumping = true;
        jumpPhase = 0f;
        UpdateExplanationAndUI();
    }

    public void SetWave() { isJumping = false; currentAnim = HumanAnimState.Wave; UpdateExplanationAndUI(); }

    public void RotateCharacterLeft()
    {
        if (characterRoot != null) characterRoot.transform.Rotate(0f, -25f, 0f, Space.World);
    }

    public void RotateCharacterRight()
    {
        if (characterRoot != null) characterRoot.transform.Rotate(0f, 25f, 0f, Space.World);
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

    // --- QUIZ (5 QUESTIONS) ---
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
            quizQuestionText.text = "QUIZ COMPLETED!\nGreat job exploring Human Animation.";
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

    // --- TOP EXPLANATION & STATUS ---
    void UpdateExplanationAndUI()
    {
        if (speedLabelText != null)
            speedLabelText.text = $"Speed: {animSpeed:0.0}x";

        if (infoText != null)
        {
            string desc = currentAnim switch
            {
                HumanAnimState.Idle => "IDLE (Stop): Character holds a balanced rest stance with subtle breathing motion.",
                HumanAnimState.Walk => "WALK: Alternating leg and arm swing with hip bob, sway, and gentle torso twist.",
                HumanAnimState.Run => "RUN: Faster stride frequency, wider limb swing, forward lean, and stronger body motion.",
                HumanAnimState.Jump => "JUMP: Vertical lift-off and landing arc using timing, knee tuck, and pose transitions.",
                HumanAnimState.Wave => "WAVE: Raises right arm and waves hand with subtle upper-body sway.",
                _ => ""
            };

            infoText.text = $"HUMAN ANIMATION — {currentAnim.ToString().ToUpper()}\n{desc}";
        }

        if (statusText != null)
            statusText.text = $"Current Animation: {currentAnim}  |  Speed: {animSpeed:0.0}x  |  Desktop: WASD/Arrows, Q/E";
    }

    void CreateAutoUI()
    {
        GameObject canvasGo = new GameObject("AutoHumanCanvas");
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

        GameObject topPanel = CreatePanel(canvasGo.transform, "TopExplanationPanel",
            new Vector2(0.04f, 0.80f), new Vector2(0.96f, 0.935f), new Color(0.05f, 0.08f, 0.16f, 0.90f));

        infoText = CreateLabel(topPanel.transform, "InfoText", "",
            builtinFont, 23, TextAnchor.UpperLeft, Color.white);
        SetFullStretch(infoText.rectTransform, 16f);

        statusText = CreateLabel(topPanel.transform, "StatusText", "",
            builtinFont, 19, TextAnchor.LowerLeft, new Color(0.55f, 0.95f, 0.75f));
        SetFullStretch(statusText.rectTransform, 12f);

        GameObject bottomPanel = CreatePanel(canvasGo.transform, "BottomControlsPanel",
            new Vector2(0.04f, 0.03f), new Vector2(0.96f, 0.24f), new Color(0.05f, 0.08f, 0.16f, 0.88f));

        MakeButton(bottomPanel.transform, "WalkBtn", "WALK", new Vector2(0.02f, 0.56f), new Vector2(0.20f, 0.90f),
            new Color(0.18f, 0.55f, 0.85f), builtinFont, SetWalk);
        MakeButton(bottomPanel.transform, "RunBtn", "RUN", new Vector2(0.215f, 0.56f), new Vector2(0.395f, 0.90f),
            new Color(0.15f, 0.70f, 0.45f), builtinFont, SetRun);
        MakeButton(bottomPanel.transform, "StopBtn", "STOP", new Vector2(0.41f, 0.56f), new Vector2(0.59f, 0.90f),
            new Color(0.75f, 0.25f, 0.25f), builtinFont, SetStop);
        MakeButton(bottomPanel.transform, "JumpBtn", "JUMP", new Vector2(0.605f, 0.56f), new Vector2(0.785f, 0.90f),
            new Color(0.80f, 0.55f, 0.15f), builtinFont, SetJump);
        MakeButton(bottomPanel.transform, "WaveBtn", "WAVE", new Vector2(0.80f, 0.56f), new Vector2(0.98f, 0.90f),
            new Color(0.50f, 0.30f, 0.80f), builtinFont, SetWave);

        MakeButton(bottomPanel.transform, "RotLeftBtn", "ROTATE LEFT", new Vector2(0.02f, 0.12f), new Vector2(0.28f, 0.44f),
            new Color(0.24f, 0.28f, 0.38f), builtinFont, RotateCharacterLeft);

        speedLabelText = CreateLabel(bottomPanel.transform, "SpeedLabel", "Speed: 1.0x",
            builtinFont, 20, TextAnchor.UpperCenter, Color.white);
        SetAnchorRect(speedLabelText.rectTransform, new Vector2(0.30f, 0.28f), new Vector2(0.70f, 0.46f));

        CreateSpeedSlider(bottomPanel.transform, new Vector2(0.32f, 0.14f), new Vector2(0.68f, 0.28f));

        MakeButton(bottomPanel.transform, "RotRightBtn", "ROTATE RIGHT", new Vector2(0.72f, 0.12f), new Vector2(0.98f, 0.44f),
            new Color(0.24f, 0.28f, 0.38f), builtinFont, RotateCharacterRight);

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
        handleRt.sizeDelta = new Vector2(28f, 0f);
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
            new Vector2(0.05f, 0.26f), new Vector2(0.95f, 0.78f), new Color(0.07f, 0.10f, 0.20f, 0.97f));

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
            SetAnchorRect(rt, new Vector2(0.04f, yBots[i]), new Vector2(0.96f, yTops[i]));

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

        Text txt = CreateLabel(btnGo.transform, "Label", label, font, 22, TextAnchor.MiddleCenter, Color.white);
        SetFullStretch(txt.rectTransform, 4f);
    }
}