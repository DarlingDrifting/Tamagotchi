using UnityEngine;

public class ButtonsScript : MonoBehaviour
{
    public DecreasingBarScript decreasingBarScript;
    public float fillAmountValue = 0.1f;

    public AmogusScript amogusScript;

    public GameObject _amogusSprite;
    Vector3 position = Vector3.zero; // position du nouveau game object = 0
    private float _timeCounter = 0.0f;
    private GameObject lastObject;
    public float delay = 2.0f;

    private void Update()
    {
        _timeCounter += Time.deltaTime;  // détruire l'image au bout d'un delay
        if (_timeCounter >= delay)
        {
            Destroy(lastObject);
        }
    }

    public void AddFillAmount() // Ajouter de la "vie" quand on appuie sur un bouton
    {
        _timeCounter = 0.0f;
        decreasingBarScript.statsBar.fillAmount += fillAmountValue;
        GameObject newObject = Instantiate(_amogusSprite, position, Quaternion.identity); // instantier image
        lastObject = newObject;
    }
}
