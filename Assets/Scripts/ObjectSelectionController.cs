using UnityEngine;

public class ObjectSelectionController : MonoBehaviour
{
    public GameObject cube;
    public GameObject sphere;

    public void ShowCube()
    {
        cube.SetActive(true);
        sphere.SetActive(false);
    }

    public void ShowSphere()
    {
        cube.SetActive(false);
        sphere.SetActive(true);
    }
}