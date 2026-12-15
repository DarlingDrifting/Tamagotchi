using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerScript : MonoBehaviour
{

    public void StartNewGame()
    {
        SceneManager.LoadScene("Game");
    }
    public static void OnGameQuit()
    {
        Application.Quit();
    }
}
