using UnityEngine;

public class AdvancedAnimationController : MonoBehaviour
{
    public float animationSpeed = 1f;

    private int currentPrinciple = 0;
    private bool isPlaying = true;

    private float timer = 0f;

    private GameObject[] demonstrations = new GameObject[12];

    private Transform animatedObject;

    void Start()
    {
        CreateDemonstrations();
        ShowPrinciple(0);
    }

    void Update()
    {
        if (!isPlaying)
            return;

        timer += Time.deltaTime * animationSpeed;

        AnimateCurrentPrinciple();
    }

    // CREATE ALL DEMONSTRATIONS

    void CreateDemonstrations()
    {
        for (int i = 0; i < 12; i++)
        {
            demonstrations[i] = new GameObject(
                "Principle_" + (i + 1)
            );

            demonstrations[i].transform.SetParent(transform);
            demonstrations[i].transform.localPosition = Vector3.zero;
        }

        CreateBall(demonstrations[0].transform);
        CreateCharacter(demonstrations[1].transform);
        CreateCharacter(demonstrations[2].transform);
        CreateComparison(demonstrations[3].transform);
        CreatePuppy(demonstrations[4].transform);
        CreateBall(demonstrations[5].transform);
        CreateArcObject(demonstrations[6].transform);
        CreateCharacter(demonstrations[7].transform);
        CreateComparison(demonstrations[8].transform);
        CreateCharacter(demonstrations[9].transform);
        CreateSolidShapes(demonstrations[10].transform);
        CreateCharacter(demonstrations[11].transform);
    }

    // BASIC OBJECTS

    GameObject CreateSphere(Transform parent, Vector3 position,
        Vector3 scale, Color color)
    {
        GameObject obj = GameObject.CreatePrimitive(
            PrimitiveType.Sphere
        );

        obj.transform.SetParent(parent);
        obj.transform.localPosition = position;
        obj.transform.localScale = scale;

        Renderer renderer = obj.GetComponent<Renderer>();
        renderer.material.color = color;

        return obj;
    }

    GameObject CreateCube(Transform parent, Vector3 position,
        Vector3 scale, Color color)
    {
        GameObject obj = GameObject.CreatePrimitive(
            PrimitiveType.Cube
        );

        obj.transform.SetParent(parent);
        obj.transform.localPosition = position;
        obj.transform.localScale = scale;

        obj.GetComponent<Renderer>().material.color = color;

        return obj;
    }

    GameObject CreateCapsule(Transform parent, Vector3 position,
        Vector3 scale, Color color)
    {
        GameObject obj = GameObject.CreatePrimitive(
            PrimitiveType.Capsule
        );

        obj.transform.SetParent(parent);
        obj.transform.localPosition = position;
        obj.transform.localScale = scale;

        obj.GetComponent<Renderer>().material.color = color;

        return obj;
    }

    // PRINCIPLE OBJECTS

    void CreateBall(Transform parent)
    {
        CreateSphere(
            parent,
            Vector3.zero,
            Vector3.one * 0.5f,
            Color.yellow
        );
    }

    void CreateCharacter(Transform parent)
    {
        CreateCapsule(
            parent,
            new Vector3(0, 0.7f, 0),
            new Vector3(0.5f, 0.7f, 0.4f),
            Color.cyan
        );

        CreateSphere(
            parent,
            new Vector3(0, 1.5f, 0),
            Vector3.one * 0.5f,
            new Color(1f, 0.7f, 0.4f)
        );

        CreateCube(
            parent,
            new Vector3(-0.4f, 0.7f, 0),
            new Vector3(0.2f, 0.7f, 0.2f),
            Color.blue
        );

        CreateCube(
            parent,
            new Vector3(0.4f, 0.7f, 0),
            new Vector3(0.2f, 0.7f, 0.2f),
            Color.blue
        );
    }

    void CreateComparison(Transform parent)
    {
        CreateSphere(
            parent,
            new Vector3(-0.6f, 0, 0),
            Vector3.one * 0.4f,
            Color.red
        );

        CreateSphere(
            parent,
            new Vector3(0.6f, 0, 0),
            Vector3.one * 0.4f,
            Color.green
        );
    }

    void CreatePuppy(Transform parent)
    {
        CreateSphere(
            parent,
            Vector3.zero,
            new Vector3(0.8f, 0.6f, 0.6f),
            new Color(0.7f, 0.4f, 0.2f)
        );

        CreateSphere(
            parent,
            new Vector3(0, 0.6f, 0),
            Vector3.one * 0.6f,
            new Color(0.8f, 0.55f, 0.3f)
        );

        CreateSphere(
            parent,
            new Vector3(-0.4f, 0.9f, 0),
            new Vector3(0.2f, 0.5f, 0.2f),
            Color.black
        );

        CreateSphere(
            parent,
            new Vector3(0.4f, 0.9f, 0),
            new Vector3(0.2f, 0.5f, 0.2f),
            Color.black
        );
    }

    void CreateArcObject(Transform parent)
    {
        CreateSphere(
            parent,
            Vector3.zero,
            Vector3.one * 0.4f,
            Color.magenta
        );
    }

    void CreateSolidShapes(Transform parent)
    {
        CreateCube(
            parent,
            new Vector3(-0.6f, 0, 0),
            Vector3.one * 0.5f,
            Color.blue
        );

        CreateSphere(
            parent,
            new Vector3(0.6f, 0, 0),
            Vector3.one * 0.5f,
            Color.green
        );
    }

    // SHOW PRINCIPLE

    public void ShowPrinciple(int index)
    {
        if (index < 0 || index >= 12)
            return;

        currentPrinciple = index;
        timer = 0f;

        for (int i = 0; i < 12; i++)
        {
            demonstrations[i].SetActive(i == index);
        }

        animatedObject = demonstrations[index].transform;
    }

    // ANIMATION

    void AnimateCurrentPrinciple()
    {
        float t = timer;

        switch (currentPrinciple)
        {
            case 0:
                // Squash and Stretch

                float bounce = Mathf.Abs(
                    Mathf.Sin(t * 2f)
                );

                animatedObject.GetChild(0).localPosition =
                    new Vector3(0, bounce, 0);

                animatedObject.GetChild(0).localScale =
                    new Vector3(
                        0.5f + (1 - bounce) * 0.3f,
                        0.5f - (1 - bounce) * 0.2f,
                        0.5f + (1 - bounce) * 0.3f
                    );
                break;

            case 1:
                // Anticipation

                animatedObject.localPosition =
                    new Vector3(
                        0,
                        Mathf.Abs(Mathf.Sin(t * 2f)) * 0.8f,
                        0
                    );
                break;

            case 2:
                // Staging

                animatedObject.localRotation =
                    Quaternion.Euler(
                        0,
                        Mathf.Sin(t) * 20f,
                        0
                    );
                break;

            case 3:
                // Straight Ahead and Pose to Pose

                animatedObject.GetChild(0).localPosition =
                    new Vector3(
                        Mathf.Sin(t * 2f) * 0.8f,
                        0,
                        0
                    );

                animatedObject.GetChild(1).localPosition =
                    new Vector3(
                        Mathf.Sin(t) * 0.8f,
                        0,
                        0
                    );
                break;

            case 4:
                // Follow Through

                animatedObject.GetChild(2).localRotation =
                    Quaternion.Euler(
                        0,
                        0,
                        Mathf.Sin(t * 3f) * 35f
                    );

                animatedObject.GetChild(3).localRotation =
                    Quaternion.Euler(
                        0,
                        0,
                        Mathf.Sin(t * 3f + 1f) * 35f
                    );
                break;

            case 5:
                // Slow In and Slow Out

                float smooth = Mathf.SmoothStep(
                    0,
                    1,
                    Mathf.PingPong(t * 0.5f, 1)
                );

                animatedObject.GetChild(0).localPosition =
                    Vector3.Lerp(
                        new Vector3(-1, 0, 0),
                        new Vector3(1, 0, 0),
                        smooth
                    );
                break;

            case 6:
                // Arcs

                animatedObject.GetChild(0).localPosition =
                    new Vector3(
                        Mathf.Sin(t) * 1.2f,
                        Mathf.Abs(Mathf.Cos(t)) * 1.2f,
                        0
                    );
                break;

            case 7:
                // Secondary Action

                animatedObject.GetChild(0).localRotation =
                    Quaternion.Euler(
                        0,
                        0,
                        Mathf.Sin(t * 3f) * 25f
                    );
                break;

            case 8:
                // Timing

                animatedObject.GetChild(0).localPosition =
                    new Vector3(
                        Mathf.Sin(t * 3f),
                        0,
                        0
                    );

                animatedObject.GetChild(1).localPosition =
                    new Vector3(
                        Mathf.Sin(t * 0.7f),
                        0,
                        0
                    );
                break;

            case 9:
                // Exaggeration

                animatedObject.localScale =
                    Vector3.one *
                    (1f + Mathf.Abs(Mathf.Sin(t * 2f)) * 0.5f);

                animatedObject.localPosition =
                    new Vector3(
                        0,
                        Mathf.Abs(Mathf.Sin(t * 2f)) * 1.5f,
                        0
                    );
                break;

            case 10:
                // Solid Drawing

                animatedObject.localRotation =
                    Quaternion.Euler(
                        0,
                        t * 40f,
                        0
                    );
                break;

            case 11:
                // Appeal

                animatedObject.localRotation =
                    Quaternion.Euler(
                        0,
                        Mathf.Sin(t) * 25f,
                        0
                    );
                break;
        }
    }

    // CONTROLS

    public void PlayAnimation()
    {
        isPlaying = true;
    }

    public void PauseAnimation()
    {
        isPlaying = false;
    }

    public void ResetAnimation()
    {
        timer = 0f;

        demonstrations[currentPrinciple].transform.localPosition =
            Vector3.zero;

        demonstrations[currentPrinciple].transform.localRotation =
            Quaternion.identity;

        demonstrations[currentPrinciple].transform.localScale =
            Vector3.one;

        isPlaying = true;
    }

    public void NextPrinciple()
    {
        ShowPrinciple((currentPrinciple + 1) % 12);
    }

    public void PreviousPrinciple()
    {
        ShowPrinciple((currentPrinciple + 11) % 12);
    }

    public void SetAnimationSpeed(float speed)
    {
        animationSpeed = speed;
    }
}