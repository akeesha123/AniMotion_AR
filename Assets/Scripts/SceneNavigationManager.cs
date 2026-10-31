using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneNavigationManager : MonoBehaviour
{
    // Open Module 1
    public void OpenModule1()
    {
        SceneManager.LoadScene("ARPlayground");
    }

    // Open Module 2
    public void OpenModule2()
    {
        SceneManager.LoadScene("Keyframes");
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