using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SleepScript : MonoBehaviour
{

    private bool _isSleeping = false;

    public float sleepyValue;
    [SerializeField] private float rate;
    [SerializeField] private TextMeshProUGUI sleepyText;
    [SerializeField] private float sleepingRate;

    [SerializeField] private GameObject[] buttons;
    
    [SerializeField] private GameObject background;
    
    public void GoToSleep()
    {
        _isSleeping = true;
        background.SetActive(true);
        
        //TODO Apparently, this is not an efficient way to do this. I should store button.GetComponent into another table.
        foreach (var button in buttons)
        {
            button.GetComponent<Button>().interactable = false;
            //TODO Sounds aren't disabled...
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
            sleepyValue += Time.deltaTime * sleepingRate;
            if (sleepyValue >= 100f)
            {
                WakeUp();
            }
        }
        else 
        {
            sleepyValue -= Time.deltaTime * rate;
        }
        sleepyText.text = sleepyValue.ToString("00");
        
    }
}
