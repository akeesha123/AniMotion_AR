
using UnityEngine;

public class CharacterGenerator : MonoBehaviour
{
    [Header("Character Settings")]
    public string characterName = "CutePuppy";

    [Header("Character Colors")]
    public Color skinColor = new Color(0.72f, 0.43f, 0.22f);
    public Color hairColor = new Color(0.30f, 0.14f, 0.08f);
    public Color shirtColor = new Color(0.95f, 0.65f, 0.20f);
    public Color pantsColor = new Color(0.72f, 0.43f, 0.22f);
    public Color shoeColor = new Color(0.96f, 0.82f, 0.65f);

    [Header("Eye Settings")]
    public Color eyeColor = Color.white;
    public Color pupilColor = new Color(0.04f, 0.025f, 0.015f);

    private GameObject characterRoot;

    private Material CreateMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");

        if (shader == null)
            shader = Shader.Find("Standard");

        Material mat = new Material(shader);
        mat.color = color;

        return mat;
    }

    [ContextMenu("Generate Cartoon Character")]
    public void GenerateCharacter()
    {
        // REUSE EXISTING CHARACTER ROOT
        if (characterRoot == null)
        {
            Transform existing = transform.Find(characterName);

            if (existing != null)
                characterRoot = existing.gameObject;
        }

        if (characterRoot == null)
        {
            characterRoot = new GameObject(characterName);
            characterRoot.transform.SetParent(transform, false);
        }

        // REMOVE OLD CHARACTER PARTS
        // Keep CharacterExpressionController component intact.

        for (int i = characterRoot.transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(
                characterRoot.transform.GetChild(i).gameObject
            );
        }

        Material fur = CreateMaterial(skinColor);
        Material darkFur = CreateMaterial(hairColor);
        Material cream = CreateMaterial(shoeColor);
        Material collar = CreateMaterial(shirtColor);

        Material eyes = CreateMaterial(eyeColor);
        Material pupils = CreateMaterial(pupilColor);

        Material noseMat = CreateMaterial(
            new Color(0.12f, 0.07f, 0.06f)
        );

        Material mouthMat = CreateMaterial(
            new Color(0.16f, 0.07f, 0.06f)
        );

        Material cheeks = CreateMaterial(
            new Color(1f, 0.48f, 0.42f)
        );

        Material innerEar = CreateMaterial(
            new Color(0.75f, 0.30f, 0.28f)
        );

        // =================================
        // BODY
        // =================================

        GameObject body = CreatePart(
            "Body",
            PrimitiveType.Capsule,
            characterRoot.transform,
            new Vector3(0, 0.72f, 0.25f),
            new Vector3(0.58f, 0.48f, 0.88f),
            fur
        );

        body.transform.localRotation =
            Quaternion.Euler(90, 0, 0);

        // =================================
        // HEAD - BIGGER FACE
        // =================================

        GameObject head = CreatePart(
            "Head",
            PrimitiveType.Sphere,
            characterRoot.transform,
            new Vector3(0, 1.50f, -0.65f),
            new Vector3(0.98f, 0.92f, 0.82f),
            fur
        );

        // FACE PATCH
        CreatePart(
            "FacePatch",
            PrimitiveType.Sphere,
            head.transform,
            new Vector3(0, -0.19f, -0.64f),
            new Vector3(0.80f, 0.50f, 0.23f),
            cream
        );

        // =================================
        // EARS
        // =================================

        GameObject leftEar = CreatePart(
            "LeftEar",
            PrimitiveType.Sphere,
            head.transform,
            new Vector3(-0.78f, 0.02f, 0.02f),
            new Vector3(0.38f, 0.70f, 0.25f),
            darkFur
        );

        leftEar.transform.localRotation =
            Quaternion.Euler(0, 0, 25);

        GameObject rightEar = CreatePart(
            "RightEar",
            PrimitiveType.Sphere,
            head.transform,
            new Vector3(0.78f, 0.02f, 0.02f),
            new Vector3(0.38f, 0.70f, 0.25f),
            darkFur
        );

        rightEar.transform.localRotation =
            Quaternion.Euler(0, 0, -25);

        // INNER EARS
        CreatePart(
            "LeftInnerEar",
            PrimitiveType.Sphere,
            leftEar.transform,
            new Vector3(0, 0, -0.48f),
            new Vector3(0.55f, 0.75f, 0.15f),
            innerEar
        );

        CreatePart(
            "RightInnerEar",
            PrimitiveType.Sphere,
            rightEar.transform,
            new Vector3(0, 0, -0.48f),
            new Vector3(0.55f, 0.75f, 0.15f),
            innerEar
        );

        // =================================
        // EYES
        // =================================

        GameObject leftEye = CreatePart(
            "LeftEye",
            PrimitiveType.Sphere,
            head.transform,
            new Vector3(-0.29f, 0.17f, -0.65f),
            new Vector3(0.25f, 0.30f, 0.13f),
            eyes
        );

        GameObject rightEye = CreatePart(
            "RightEye",
            PrimitiveType.Sphere,
            head.transform,
            new Vector3(0.29f, 0.17f, -0.65f),
            new Vector3(0.25f, 0.30f, 0.13f),
            eyes
        );

        // PUPILS
        CreatePart(
            "LeftPupil",
            PrimitiveType.Sphere,
            leftEye.transform,
            new Vector3(0, 0, -0.65f),
            new Vector3(0.60f, 0.70f, 0.5f),
            pupils
        );

        CreatePart(
            "RightPupil",
            PrimitiveType.Sphere,
            rightEye.transform,
            new Vector3(0, 0, -0.65f),
            new Vector3(0.60f, 0.70f, 0.5f),
            pupils
        );

        // EYE HIGHLIGHTS
        CreatePart(
            "LeftEyeHighlight",
            PrimitiveType.Sphere,
            leftEye.transform,
            new Vector3(-0.15f, 0.25f, -0.55f),
            new Vector3(0.18f, 0.18f, 0.12f),
            eyes
        );

        CreatePart(
            "RightEyeHighlight",
            PrimitiveType.Sphere,
            rightEye.transform,
            new Vector3(-0.15f, 0.25f, -0.55f),
            new Vector3(0.18f, 0.18f, 0.12f),
            eyes
        );

        // =================================
        // NOSE
        // =================================

        CreatePart(
            "Nose",
            PrimitiveType.Sphere,
            head.transform,
            new Vector3(0, -0.12f, -0.88f),
            new Vector3(0.24f, 0.17f, 0.13f),
            noseMat
        );

        // NOSE HIGHLIGHT
        CreatePart(
            "NoseHighlight",
            PrimitiveType.Sphere,
            head.transform,
            new Vector3(-0.055f, -0.075f, -0.985f),
            new Vector3(0.07f, 0.035f, 0.025f),
            eyes
        );

        // =================================
        // MUZZLE
        // =================================

        CreatePart(
            "LeftMuzzle",
            PrimitiveType.Sphere,
            head.transform,
            new Vector3(-0.15f, -0.29f, -0.72f),
            new Vector3(0.25f, 0.19f, 0.13f),
            cream
        );

        CreatePart(
            "RightMuzzle",
            PrimitiveType.Sphere,
            head.transform,
            new Vector3(0.15f, -0.29f, -0.72f),
            new Vector3(0.25f, 0.19f, 0.13f),
            cream
        );

        // =================================
        // MOUTH
        // =================================

        CreatePart(
            "Mouth",
            PrimitiveType.Sphere,
            head.transform,
            new Vector3(0, -0.39f, -0.76f),
            new Vector3(0.28f, 0.08f, 0.045f),
            mouthMat
        );

        // =================================
        // EYEBROWS
        // =================================

        CreatePart(
            "LeftEyebrow",
            PrimitiveType.Sphere,
            head.transform,
            new Vector3(-0.29f, 0.43f, -0.62f),
            new Vector3(0.23f, 0.075f, 0.05f),
            darkFur
        );

        CreatePart(
            "RightEyebrow",
            PrimitiveType.Sphere,
            head.transform,
            new Vector3(0.29f, 0.43f, -0.62f),
            new Vector3(0.23f, 0.075f, 0.05f),
            darkFur
        );

        // =================================
        // CHEEKS
        // =================================

        CreatePart(
            "LeftCheek",
            PrimitiveType.Sphere,
            head.transform,
            new Vector3(-0.48f, -0.25f, -0.57f),
            new Vector3(0.14f, 0.10f, 0.04f),
            cheeks
        );

        CreatePart(
            "RightCheek",
            PrimitiveType.Sphere,
            head.transform,
            new Vector3(0.48f, -0.25f, -0.57f),
            new Vector3(0.14f, 0.10f, 0.04f),
            cheeks
        );

        // =================================
        // COLLAR
        // =================================

        CreatePart(
            "Collar",
            PrimitiveType.Cylinder,
            characterRoot.transform,
            new Vector3(0, 1.13f, -0.40f),
            new Vector3(0.34f, 0.055f, 0.34f),
            collar
        );

        // COLLAR TAG
        CreatePart(
            "CollarTag",
            PrimitiveType.Sphere,
            characterRoot.transform,
            new Vector3(0, 1.06f, -0.73f),
            new Vector3(0.12f, 0.14f, 0.06f),
            shirtColor == Color.white ? cream : collar
        );

        // =================================
        // FOUR LEGS
        // =================================

        CreateLeg(
            "LeftFrontLeg",
            new Vector3(-0.34f, 0.38f, -0.40f),
            fur,
            cream
        );

        CreateLeg(
            "RightFrontLeg",
            new Vector3(0.34f, 0.38f, -0.40f),
            fur,
            cream
        );

        CreateLeg(
            "LeftBackLeg",
            new Vector3(-0.34f, 0.38f, 0.88f),
            fur,
            cream
        );

        CreateLeg(
            "RightBackLeg",
            new Vector3(0.34f, 0.38f, 0.88f),
            fur,
            cream
        );

        // =================================
        // TAIL
        // =================================

        GameObject tail = CreatePart(
            "Tail",
            PrimitiveType.Capsule,
            characterRoot.transform,
            new Vector3(0, 1.05f, 1.18f),
            new Vector3(0.15f, 0.32f, 0.15f),
            darkFur
        );

        tail.transform.localRotation =
            Quaternion.Euler(-45, 0, 0);

        Debug.Log("Cute Puppy Generated Successfully!");
    }

    // =================================
    // LEG GENERATOR
    // =================================

    private void CreateLeg(
        string legName,
        Vector3 position,
        Material fur,
        Material pawMaterial)
    {
        GameObject leg = CreatePart(
            legName,
            PrimitiveType.Capsule,
            characterRoot.transform,
            position,
            new Vector3(0.22f, 0.43f, 0.22f),
            fur
        );

        CreatePart(
            legName + "Paw",
            PrimitiveType.Sphere,
            leg.transform,
            new Vector3(0, -0.85f, -0.12f),
            new Vector3(1.25f, 0.48f, 1.45f),
            pawMaterial
        );
    }

    // =================================
    // GENERAL PART CREATOR
    // =================================

    private GameObject CreatePart(
        string partName,
        PrimitiveType type,
        Transform parent,
        Vector3 position,
        Vector3 scale,
        Material material)
    {
        GameObject part = GameObject.CreatePrimitive(type);

        part.name = partName;

        part.transform.SetParent(parent, false);

        part.transform.localPosition = position;

        part.transform.localScale = scale;

        Renderer renderer = part.GetComponent<Renderer>();

        if (renderer != null)
            renderer.sharedMaterial = material;

        Collider col = part.GetComponent<Collider>();

        if (col != null)
            DestroyImmediate(col);

        return part;
    }
}
