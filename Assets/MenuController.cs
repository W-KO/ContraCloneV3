using UnityEngine;

public class MenuController : MonoBehaviour
{
    public void StartGame()
    {
        Debug.Log("Starting!");

        UnityEngine.SceneManagement.SceneManager.LoadScene("Main");
    }
    public void QuitGame()
    {
        Debug.Log("Quiting!");

        Application.Quit();
    }
}
