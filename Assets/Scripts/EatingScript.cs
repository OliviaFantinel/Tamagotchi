using TMPro;
using UnityEngine;

public class EatingScript : MonoBehaviour
{
    
    public float hungryValue;
    [SerializeField] private TextMeshProUGUI hungerText;
    [SerializeField] private float hungerRate;
    [SerializeField] private float eatingValue;

    public void GoEat()
    {
        if (hungryValue < 100f)
        {
            hungryValue += eatingValue;
            if (hungryValue > 100f)
            {
                hungryValue = 100f;
            }
        }
    }
    
    void Update()
    {
        hungryValue -= hungerRate * Time.deltaTime;
        hungerText.text = hungryValue.ToString("00");
    }
}
