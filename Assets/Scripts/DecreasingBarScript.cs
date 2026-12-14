using UnityEngine;
using UnityEngine.UI;

public class DecreasingBarScript : MonoBehaviour
{
    private float maxBar = 0.95f;
    private float minBar = 0.05f;

    public bool isAlive = true;

    [SerializeField] private float decreasingSpeed = 0.1f;

    public Image statsBar;
    void FixedUpdate()
    {
        DecreaseBar();
    }

    private void DecreaseBar() // méthode pour diminuer les barres de stats en continu
    {
        statsBar.fillAmount -= decreasingSpeed * Time.fixedDeltaTime;

        if (statsBar.fillAmount <= minBar)
        {
            isAlive = false;
        }
    }
}
