using TMPro;
using UnityEngine;

public class DopamineScript : MonoBehaviour
{
    
    public float dopamineValue;
    [SerializeField] private float dopamineMax;
    [SerializeField] private float boredRate;
    [SerializeField] private TextMeshProUGUI dopamineText;

    public void GoPlay()
    {
        dopamineValue = dopamineMax;
    }

    private void Update()
    {
        dopamineValue -= boredRate * Time.deltaTime;
        dopamineText.text = dopamineValue.ToString("00");
    }
}
