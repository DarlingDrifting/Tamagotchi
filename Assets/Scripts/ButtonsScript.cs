using UnityEngine;

public class ButtonsScript : MonoBehaviour
{
    public DecreasingBarScript decreasingBarScript;
    public float fillAmountValue = 0.1f;

    public GameObject _amogusSprite;

    public bool isLocked = false;

    public AmogusScript amogusScript;

    public void AddFillAmount() // Ajouter de la "vie" quand on appuie sur un bouton
    {
        if (amogusScript.animationIsPlaying == false)
        {
            amogusScript.PlayPrefab(_amogusSprite); // si aucune "animation" en cours, alors le bouton fonctionne -> instance
            decreasingBarScript.statsBar.fillAmount += fillAmountValue;
        }
    }
}
