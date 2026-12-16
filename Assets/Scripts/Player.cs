using TMPro;
using UnityEngine;

public class Player : MonoBehaviour
{
    
    [SerializeField] private float hunger = 100f;
    [SerializeField] private float dopamine = 100f;
    [SerializeField] private float sleep = 100f;
    
    [SerializeField] private TextMeshProUGUI hungerText;
    [SerializeField] private TextMeshProUGUI dopamineText;
    [SerializeField] private TextMeshProUGUI sleepText;
    
    
    [SerializeField] private float hungerRate = 3f;
    [SerializeField] private float dopamineRate = 2f;
    [SerializeField] private float sleepRate = 1f;

    public void Feed()
    {
        hunger = 100f;
    }

    public void Smoke()
    {
        dopamine = 100f;
    }

    public void Sleep()
    {
        sleep = 100f;
    }
    
    void Update()
    {
        hunger -= Time.deltaTime * hungerRate;
        hungerText.text = hunger.ToString("00");
        
        dopamine -= Time.deltaTime * dopamineRate;
        dopamineText.text = dopamine.ToString("00");
        
        sleep -= Time.deltaTime * sleepRate;
        sleepText.text = sleep.ToString("00");
    }
}
