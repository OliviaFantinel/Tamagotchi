using System;
using TMPro;
using UnityEngine;

public class Player : MonoBehaviour
{
    
    [SerializeField] private float hunger;
    [SerializeField] private float dopamine;
    
    [SerializeField] private TextMeshProUGUI hungerText;
    [SerializeField] private TextMeshProUGUI dopamineText;
    
    [SerializeField] private float hungerRate;
    [SerializeField] private float dopamineRate;

    private SleepScript _sleepness;
    
    [SerializeField] private Sprite playerDeadSprite;

    private SpriteRenderer _sr;
    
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
        _sleepness.GoToSleep();
    }

    private void Die()
    {
        _isAlive = false;
        _sr.sprite = playerDeadSprite;
        GameManager.GameOver();
    }

    private void Start()
    {
        _sr = GetComponent<SpriteRenderer>();
        _sleepness = GetComponent<SleepScript>();
    }

    void Update()
    {
        if (_isAlive)
        {
            hunger -= Time.deltaTime * hungerRate;
            hungerText.text = hunger.ToString("00");
        
            dopamine -= Time.deltaTime * dopamineRate;
            dopamineText.text = dopamine.ToString("00");
            
            if (hunger <= 0f || dopamine <= 0f || _sleepness.value <= 0f)
            {
                Die();
            }
        }

    }
}
