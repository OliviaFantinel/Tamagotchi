using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem.HID;
using UnityEngine.UI;

public class SleepScript : MonoBehaviour
{

    private bool _isSleeping = false;

    public float value;
    [SerializeField] private float rate;
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private float sleepingRate;

    [SerializeField] private GameObject[] buttons;
    
    [SerializeField] private GameObject background;
    
    public void GoToSleep()
    {
        _isSleeping = true;
        background.SetActive(true);

        foreach (var button in buttons)
        {
            button.GetComponent<Button>().interactable = false;
        }
    }

    private void WakeUp()
    {
        _isSleeping = false;
        background.SetActive(false);
        foreach (var button in buttons)
        {
            button.GetComponent<Button>().interactable = true;
        }
    }

    void Update()
    {
        if (_isSleeping)
        {
            value += Time.deltaTime * sleepingRate;
            if (value >= 100f)
            {
                WakeUp();
            }
        }
        else 
        {
            value -= Time.deltaTime * rate;
        }
        text.text = value.ToString("00");
        
    }
}
