using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerScript : MonoBehaviour
{
    public DecreasingBarScript _decreasingBarScript;

    void Update()
    {
        if (_decreasingBarScript.isAlive == false)
        {
            OnDeath();
        }
    }

    private void StartNewGame()
    {
        SceneManager.LoadScene("Game");
    }

    private void OnDeath()
    {
        SceneManager.LoadScene("GameOver", LoadSceneMode.Single);
    }
}
