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

    // Open Module 3
    public void OpenModule3()
    {
        SceneManager.LoadScene("HumanAnimotion");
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