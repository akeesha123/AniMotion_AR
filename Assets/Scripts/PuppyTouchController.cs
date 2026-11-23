
using UnityEngine;

public class PuppyTouchController : MonoBehaviour
{
    [Header("Character Controller")]
    public CharacterExpressionController expressionController;

    [Header("Touch Settings")]
    public float happyDuration = 3f;

    private float lastTouchTime;
    private bool isTouched;

    void Start()
    {
        if (expressionController == null)
        {
            expressionController =
                GetComponent<CharacterExpressionController>();
        }
    }

    void Update()
    {
        // Mouse click for Unity Editor testing
        if (Input.GetMouseButtonDown(0))
        {
            CheckTouch(Input.mousePosition);
        }

        // Mobile touch
        if (Input.touchCount > 0 &&
            Input.GetTouch(0).phase == TouchPhase.Began)
        {
            CheckTouch(Input.GetTouch(0).position);
        }
    }

    void CheckTouch(Vector2 screenPosition)
    {
        Ray ray = Camera.main.ScreenPointToRay(screenPosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (hit.transform.IsChildOf(transform))
            {
                PetPuppy();
            }
        }
    }

    public void PetPuppy()
    {
        if (expressionController == null)
            return;

        expressionController.Happy();

        lastTouchTime = Time.time;
        isTouched = true;

        Debug.Log("Puppy is Happy!");
    }
}
