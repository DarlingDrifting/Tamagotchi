using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManagerScript : MonoBehaviour
{
    public Image[] statsBar;
    public float fullFillAmount = 1.0f;

    public void StartNewGame() // remettre la partie à zero et charger la scene game
    {
        for (int i = 0; i < statsBar.Length; i++)
        {
            statsBar[i].fillAmount = fullFillAmount;  
        }
        SceneManager.LoadScene("Game", LoadSceneMode.Single);
    }
    public static void OnGameQuit() // Quitter le jeu
    {
        Application.Quit();
    }

    public static void OnGameMenu() // Ouvrir le menu
    {
        SceneManager.LoadScene("GameMenu", LoadSceneMode.Single);
    }
}
