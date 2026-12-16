using UnityEngine;
using UnityEngine.UI;

public class AmogusScript : MonoBehaviour
{

    public Image[] statsBar; // récupérer les 3 images de barres de vie

    Vector3 position = Vector3.zero; // position du nouveau game object = 0
    public GameObject fullLifePrefab; // image when >60hp
    public GameObject midLifePrefab; // image when <60hp & >20hp
    public GameObject deadLifePrefab; // image when <20hp

    public GameObject currentObject; // prefab affiché à l'ecran

    public bool isFullLife = false; // permet de lancer la méthode CheckCurrentStatus()
    public bool isMidLife = false;
    public bool isDeadLife = false;

    public bool animationIsPlaying = false; //savoir si un bouton est appuyé pour bloquer animations des boutons
    public float buttonAnimationDelay = 2.0f;
    private float buttonAnimationTimer = 0.0f;

    private void Update()
    {
        CalculateLowestFillAmount();

        if (animationIsPlaying == true) // true quand on appuie sur un bouton
        {
            buttonAnimationTimer += Time.deltaTime;
            if (buttonAnimationTimer >= buttonAnimationDelay) // une fois passé le délais, on peut relancer une animation
            {
                animationIsPlaying = false;
                isFullLife = false; // afin que current status se relance
                isMidLife = false;
                isDeadLife = false;
            }
        }
        else
        {
            CheckCurrentStatus();
        }
    }

    public void PlayPrefab(GameObject prefab) //pour jouer les animations des boutons
    {
        animationIsPlaying = true;
        buttonAnimationTimer = 0.0f;
        ChangePlayerPrefab(prefab);
    }

    public void ChangePlayerPrefab(GameObject newObject) // pour n'avoir qu'une animation à la fois
    {
        Destroy(currentObject);
        currentObject = Instantiate(newObject, transform.position, Quaternion.identity);
    }

    public void CheckCurrentStatus() // choisir l'animation selon les pv
    {
        float life = CalculateLowestFillAmount();

        if(life > 0.6f && isFullLife == false)
        {
            ChangePlayerPrefab(fullLifePrefab);
            isFullLife = true;
            isMidLife = false;
            isDeadLife = false;
        }
        else if(life < 0.6f && life > 0.2f && isMidLife == false)
        {
            ChangePlayerPrefab(midLifePrefab);
            isFullLife = false;
            isMidLife = true;
            isDeadLife = false;
        }
        else if(life < 0.2f && isDeadLife == false)
        {
            ChangePlayerPrefab(deadLifePrefab);
            isFullLife = false;
            isMidLife = false;
            isDeadLife = true;
        }
    }

    private float CalculateLowestFillAmount() // trouver quelle barre à la vie la plus basse pour choisir l'animation
    {
        float LowestFillAmountValue = 1.0f;

        for (int i = 0; i < statsBar.Length; i++)
        {
            if (statsBar[i].fillAmount < LowestFillAmountValue)
            {
                LowestFillAmountValue = statsBar[i].fillAmount;
            }
        }

        return LowestFillAmountValue;
    }

}
