using UnityEngine;

public class ButtonsScript : MonoBehaviour
{
    public DecreasingBarScript decreasingBarScript;
    public float fillAmountValue = 0.1f;
    public void AddFillAmount() // Ajouter de la "vie" quand on appuie sur un bouton
    {
        decreasingBarScript.statsBar.fillAmount += fillAmountValue;
    }
}
