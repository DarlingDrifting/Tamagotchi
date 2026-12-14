using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerScript : MonoBehaviour
{

    void Start()
    {
        
    }

    private void Update()
    {
        
    }

    private void StartNewGame()
    {
        SceneManager.LoadScene("Game");
    }

    private void OnDeath()
    {
        SceneManager.LoadScene("GameOver");
    }
}
