using System;
using TMPro;
using UnityEngine;

public class Player : MonoBehaviour
{
    
    private EatingScript _hunger;
    private DopamineScript _dopamine;
    private SleepScript _sleepness;
    
    
    [SerializeField] private Sprite playerDeadSprite;

    private SpriteRenderer _sr;
    
    private bool _isAlive = true;
    
    void Start()
    {
        _sr = GetComponent<SpriteRenderer>();
        _sleepness = GetComponent<SleepScript>();
        _hunger = GetComponent<EatingScript>();
        _dopamine = GetComponent<DopamineScript>();
    }

    public void Feed()
    {
        if (_isAlive)
        { 
            _hunger.GoEat();   
        }
    }

    public void Play()
    {
        if (_isAlive)
        {
            _dopamine.GoPlay();   
        }
    }
    
    public void Sleep()
    {
        if (_isAlive)
        {
            _sleepness.GoToSleep();
        }
    }

    private void Die()
    {
        _isAlive = false;
        _sr.sprite = playerDeadSprite;
        GameManager.GameOver();
    }

    void Update()
    {
        if (_isAlive)
        {
            if (_hunger.hungryValue <= 0 || _dopamine.dopamineValue <= 0f || _sleepness.sleepyValue <= 0f)
            {
                Die();
            }
        }

    }
}
