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

    private GameObject _currentObject;

    private bool _isFullLife = false;
    private bool _isMidLife = false;
    private bool _isDeadLife = false;

    private void Update()
    {
        CalculateTotalFillAmount();
        CheckCurrentStatus();
    }
    private void ChangePlayerPrefab(GameObject newObject)
    {
        Destroy(_currentObject);
        _currentObject = Instantiate(newObject, transform.position, Quaternion.identity);
    }

    private void CheckCurrentStatus()
    {
        if(totalFillAmount > 0.6f && _isFullLife == false)
        {
            ChangePlayerPrefab(fullLifePrefab);
            _isFullLife = true;
            _isMidLife = false;
            _isDeadLife = false;
        }
        else if(totalFillAmount < 0.6f && totalFillAmount > 0.1f && _isMidLife == false)
        {
            ChangePlayerPrefab(midLifePrefab);
            _isFullLife = false;
            _isMidLife = true;
            _isDeadLife = false;
        }
        else if(totalFillAmount < 0.1f && _isDeadLife == false)
        {
            ChangePlayerPrefab(deadLifePrefab);
            _isFullLife = false;
            _isMidLife = false;
            _isDeadLife = true;
        }
    }

    private void CalculateTotalFillAmount()
    {
        totalFillAmount = (hungerStatBar.fillAmount + happinessStatBar.fillAmount + loveStatBar.fillAmount)/3; 
        // calcul de la moyenne des 3 "vies"
    }
}
