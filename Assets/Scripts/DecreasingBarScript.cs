using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DecreasingBarScript : MonoBehaviour
{

    [SerializeField] private float decreasingSpeed = 0.02f;

    public Image statsBar;
    void FixedUpdate()
    {
        DecreaseBar();
    }

    private void DecreaseBar() // méthode pour diminuer les barres de stats en continu
    {
        statsBar.fillAmount -= decreasingSpeed * Time.fixedDeltaTime;
        if (statsBar.fillAmount <= 0)
        {
            SceneManager.LoadScene("GameOver", LoadSceneMode.Additive); // gérer le game over ici me semble plus simple dans mon cas
            statsBar.fillAmount = 1.0f;
        }
    }
}
