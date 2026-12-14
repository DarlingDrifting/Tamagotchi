using UnityEngine;
using UnityEngine.UIElements;

public class AmogusScript : MonoBehaviour
{
    public float actualFillAmount;
    Vector3 position = Vector3.zero; // position du nouveau game object = 0
    public GameObject fullLife; // image when >80hp
    public GameObject midLife; // image when <80hp & >10hp
    public GameObject dead; // image when <10hp

    private void Update()
    {
        if (actualFillAmount >= 0.8f)
        {
            GameObject newObject = Instantiate(fullLife, position, Quaternion.identity);
        }
        if (actualFillAmount < 0.8f && actualFillAmount > 0.1f)
        {
            GameObject newObject = Instantiate(midLife, position, Quaternion.identity);
        }
        if (actualFillAmount <= 0.1f)
        {
            GameObject newObject = Instantiate(dead, position, Quaternion.identity);
        }
    }
}
