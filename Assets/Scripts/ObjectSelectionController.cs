using UnityEngine;

public class ObjectSelectionController : MonoBehaviour
{
    public GameObject cube;
    public GameObject sphere;

    public GameObject cubeControlsGroup;
    public GameObject sphereControlsGroup;

    public void ShowCube()
    {
        cube.SetActive(true);
        sphere.SetActive(false);

        cubeControlsGroup.SetActive(true);
        sphereControlsGroup.SetActive(false);
    }

    public void ShowSphere()
    {
        cube.SetActive(false);
        sphere.SetActive(true);

        cubeControlsGroup.SetActive(false);
        sphereControlsGroup.SetActive(true);
    }
}