using UnityEngine;

public class ButtonsScript : MonoBehaviour
{
    public DecreasingBarScript decreasingBarScript;
    public float fillAmountValue = 0.1f;
    public void AddFillAmount()
    {
        decreasingBarScript.statsBar.fillAmount += fillAmountValue;
    }
}
