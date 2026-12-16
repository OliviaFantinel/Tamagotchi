using UnityEngine;

public class MenuController : MonoBehaviour
{
    public void OnRetryButton()
    {
        GameManager.GameStart();
    }

    public void OnQuitButton()
    {
        GameManager.GameQuit();
    }
}
