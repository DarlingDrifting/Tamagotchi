using UnityEngine;
using UnityEngine.UI;

public class AmogusScript : MonoBehaviour
{
    public Image hungerStatBar;
    public Image happinessStatBar;
    public Image loveStatBar;

    public float totalFillAmount = 1.0f;
    Vector3 position = Vector3.zero; // position du nouveau game object = 0
    public GameObject fullLifePrefab; // image when >60hp
    public GameObject midLifePrefab; // image when <60hp & >10hp
    public GameObject deadLifePrefab; // image when <10hp

    public GameObject currentObject;

    public bool isFullLife = false;
    public bool isMidLife = false;
    public bool isDeadLife = false;

    public bool animationIsPlaying = false;
    public float buttonAnimationDelay = 2.0f;
    private float buttonAnimationTimer = 0.0f;

    private void Update()
    {
        CalculateTotalFillAmount();

        if (animationIsPlaying == true)
        {
            buttonAnimationTimer += Time.deltaTime;
            if (buttonAnimationTimer >= buttonAnimationDelay)
            {
                animationIsPlaying = false;
                isFullLife = false;
                isMidLife = false;
                isDeadLife = false;
            }
        }
        else
        {
            CheckCurrentStatus();
        }
    }

    public void PlayPrefab(GameObject prefab)
    {
        animationIsPlaying = true;
        buttonAnimationTimer = 0.0f;
        ChangePlayerPrefab(prefab);
    }

    public void ChangePlayerPrefab(GameObject newObject)
    {
        Destroy(currentObject);
        currentObject = Instantiate(newObject, transform.position, Quaternion.identity);
    }

    public void CheckCurrentStatus()
    {
        if(totalFillAmount > 0.6f && isFullLife == false)
        {
            ChangePlayerPrefab(fullLifePrefab);
            isFullLife = true;
            isMidLife = false;
            isDeadLife = false;
        }
        else if(totalFillAmount < 0.6f && totalFillAmount > 0.1f && isMidLife == false)
        {
            ChangePlayerPrefab(midLifePrefab);
            isFullLife = false;
            isMidLife = true;
            isDeadLife = false;
        }
        else if(totalFillAmount < 0.1f && isDeadLife == false)
        {
            ChangePlayerPrefab(deadLifePrefab);
            isFullLife = false;
            isMidLife = false;
            isDeadLife = true;
        }
    }

    private void CalculateTotalFillAmount()
    {
        totalFillAmount = (hungerStatBar.fillAmount + happinessStatBar.fillAmount + loveStatBar.fillAmount)/3; 
        // calcul de la moyenne des 3 "vies"
    }

    public void ShowPrefabAfterButton()
    {
        if (totalFillAmount > 0.6f)
        {
            ChangePlayerPrefab(fullLifePrefab);
        }
        else if (totalFillAmount < 0.6f)
        {
            ChangePlayerPrefab(midLifePrefab);
        }
        else if (totalFillAmount < 0.1f)
        {
            ChangePlayerPrefab(deadLifePrefab);
        }
    }
}
