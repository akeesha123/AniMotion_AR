using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneNavigationManager : MonoBehaviour
{
    // Open Module 1
    public void OpenModule1()
    {
        SceneManager.LoadScene("firstAnimation");
    }

    // Open Module 2
    public void OpenModule2()
    {
        SceneManager.LoadScene("Keyframes");
    }

    // Open Module 3
    public void OpenModule3()
    {
        SceneManager.LoadScene("secondAnimation");
    }

    // Open Module 4
    public void OpenModule4()
    {
        SceneManager.LoadScene("CharacterExpressionStudio");
    }
    // Open Module 5
    public void OpenModule5()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            "AdvancedAnimationStudio"
        );
    }

    // Return to Home
    public void OpenHome()
    {
        SceneManager.LoadScene("Home");
    }

    // Exit Application
    public void ExitApp()
    {
        Application.Quit();
    }
}