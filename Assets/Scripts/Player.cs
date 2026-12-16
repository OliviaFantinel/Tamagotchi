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

    private bool _isAlive = true;

    public void Feed()
    {
        hunger = 100f;
    }

    public void Play()
    {
        dopamine = 100f;
    }

    public void Sleep()
    {
        sleep = 100f;
    }
    
    void Update()
    {
        if (_isAlive)
        {
            hunger -= Time.deltaTime * hungerRate;
            hungerText.text = hunger.ToString("00");
        
            dopamine -= Time.deltaTime * dopamineRate;
            dopamineText.text = dopamine.ToString("00");
        
            sleep -= Time.deltaTime * sleepRate;
            sleepText.text = sleep.ToString("00");
            if (hunger <= 0f || dopamine <= 0f || sleep <= 0f)
            {
                _isAlive = false;
                GameManager.GameOver();
            }
        }

    }
}
